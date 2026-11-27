namespace UserService.Infrastructure.Postgres.Repositories;

internal static class SqlQueries
{
    public const string CreateUser =
        "select * from fn_create_user(@p_login, @p_password, @p_name, @p_surname, @p_age)";

    public const string GetUserById =
        "select * from fn_get_user_by_id(@p_id)";

    public const string GetUserByName =
        "select * from fn_get_user_by_name(@p_name, @p_surname)";

    public const string GetUserByLogin =
        "select * from fn_get_user_by_login(@p_login)";

    public const string UpdateUser =
        "select * from fn_update_user(@p_id, @p_password, @p_name, @p_surname, @p_age)";

    public const string DeleteUser =
        "select fn_delete_user(@p_id)";
}