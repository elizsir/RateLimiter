using System.Collections.Concurrent;
using Microsoft.Extensions.Caching.Memory;
using UserService.Application.Abstractions;
using UserService.Domain.Abstractions;

namespace UserService.Application.Caching;

public class UserMemoryCache : IUserCache
{
    private readonly IMemoryCache _cache;
    private readonly ConcurrentDictionary<NameCacheKey, SemaphoreSlim> _nameGates = new();

    public UserMemoryCache(IMemoryCache cache)
    {
        _cache = cache;
    }

    public IUser? GetById(int id)
    {
        return _cache.TryGetValue(new UserIdCacheKey(id), out IUser? user) ? user : null;
    }

    public void SetById(IUser user)
    {
        _cache.Set(new UserIdCacheKey(user.Id), user);
    }

    public async Task<IUser[]> GetOrLoadByNameAsync(
        string name,
        string surname,
        Func<CancellationToken, Task<IUser[]>> load,
        CancellationToken cancellationToken)
    {
        var key = new NameCacheKey(name, surname);
        if (_cache.TryGetValue(key, out UserNameList? cached) && cached is not null)
        {
            return cached.Snapshot();
        }

        var gate = Gate(key);
        await gate.WaitAsync(cancellationToken);
        try
        {
            if (_cache.TryGetValue(key, out cached) && cached is not null)
            {
                return cached.Snapshot();
            }

            var users = await load(cancellationToken);
            var list = new UserNameList(users);
            _cache.Set(key, list);

            foreach (var user in users)
            {
                SetById(user);
            }

            return list.Snapshot();
        }
        finally
        {
            gate.Release();
        }
    }

    public async Task AddAsync(IUser user, CancellationToken cancellationToken)
    {
        SetById(user);
        await UpdateNameListIfExistsAsync(
            user.Name,
            user.Surname,
            list => list.Upsert(user),
            cancellationToken);
    }

    public async Task UpdateAsync(IUser previous, IUser current, CancellationToken cancellationToken)
    {
        SetById(current);

        var sameName = previous.Name == current.Name && previous.Surname == current.Surname;
        if (sameName)
        {
            await UpdateNameListIfExistsAsync(
                current.Name,
                current.Surname,
                list => list.Upsert(current),
                cancellationToken);
            return;
        }

        await UpdateNameListsIfExistAsync(
            previous.Name,
            previous.Surname,
            list => list.Remove(previous.Id),
            current.Name,
            current.Surname,
            list => list.Upsert(current),
            cancellationToken);
    }

    public async Task RemoveAsync(IUser user, CancellationToken cancellationToken)
    {
        _cache.Remove(new UserIdCacheKey(user.Id));
        await UpdateNameListIfExistsAsync(
            user.Name,
            user.Surname,
            list => list.Remove(user.Id),
            cancellationToken);
    }

    private async Task UpdateNameListIfExistsAsync(
        string name,
        string surname,
        Action<UserNameList> update,
        CancellationToken cancellationToken)
    {
        var key = new NameCacheKey(name, surname);
        var gate = Gate(key);
        await gate.WaitAsync(cancellationToken);
        try
        {
            if (_cache.TryGetValue(key, out UserNameList? list) && list is not null)
            {
                update(list);
            }
        }
        finally
        {
            gate.Release();
        }
    }

    private async Task UpdateNameListsIfExistAsync(
        string oldName,
        string oldSurname,
        Action<UserNameList> updateOld,
        string newName,
        string newSurname,
        Action<UserNameList> updateNew,
        CancellationToken cancellationToken)
    {
        var oldKey = new NameCacheKey(oldName, oldSurname);
        var newKey = new NameCacheKey(newName, newSurname);
        var firstIsOld = oldKey.CompareTo(newKey) <= 0;
        var first = firstIsOld ? oldKey : newKey;
        var second = firstIsOld ? newKey : oldKey;
        var updateFirst = firstIsOld ? updateOld : updateNew;
        var updateSecond = firstIsOld ? updateNew : updateOld;

        var firstGate = Gate(first);
        await firstGate.WaitAsync(cancellationToken);
        try
        {
            var secondGate = Gate(second);
            await secondGate.WaitAsync(cancellationToken);
            try
            {
                if (_cache.TryGetValue(first, out UserNameList? firstList) && firstList is not null)
                {
                    updateFirst(firstList);
                }

                if (_cache.TryGetValue(second, out UserNameList? secondList) && secondList is not null)
                {
                    updateSecond(secondList);
                }
            }
            finally
            {
                secondGate.Release();
            }
        }
        finally
        {
            firstGate.Release();
        }
    }

    private SemaphoreSlim Gate(NameCacheKey key) =>
        _nameGates.GetOrAdd(key, _ => new SemaphoreSlim(1, 1));

    private readonly record struct UserIdCacheKey(int Id);

    private readonly record struct NameCacheKey(string Name, string Surname) : IComparable<NameCacheKey>
    {
        public int CompareTo(NameCacheKey other)
        {
            var byName = string.Compare(Name, other.Name, StringComparison.Ordinal);
            return byName != 0
                ? byName
                : string.Compare(Surname, other.Surname, StringComparison.Ordinal);
        }
    }

    private sealed class UserNameList
    {
        private readonly object _lock = new();
        private readonly List<IUser> _users;

        public UserNameList(IUser[] users)
        {
            _users = users.ToList();
        }

        public IUser[] Snapshot()
        {
            lock (_lock)
            {
                return _users.ToArray();
            }
        }

        public void Upsert(IUser user)
        {
            lock (_lock)
            {
                var index = _users.FindIndex(x => x.Id == user.Id);
                if (index >= 0)
                {
                    _users[index] = user;
                }
                else
                {
                    _users.Add(user);
                }
            }
        }

        public void Remove(int id)
        {
            lock (_lock)
            {
                _users.RemoveAll(x => x.Id == id);
            }
        }
    }
}
