create or replace function fn_create_user(
    p_login    text,
    p_password text,
    p_name     text,
    p_surname  text,
    p_age      int
)
returns setof users
language sql
as $$
    insert into users (login, password, name, surname, age)
    values (p_login, p_password, p_name, p_surname, p_age)
    returning *;
$$;

create or replace function fn_get_user_by_id(p_id int)
returns setof users
language sql
as $$
select * from users where id = p_id;
$$;

create or replace function fn_get_user_by_name(p_name text, p_surname text)
returns setof users
language sql
as $$
select * from users where name = p_name and surname = p_surname;
$$;

create or replace function fn_get_user_by_login(p_login text)
returns setof users
language sql
as $$
select * from users where login = p_login;
$$;

create or replace function fn_update_user(
    p_id       int,
    p_password text,
    p_name     text,
    p_surname  text,
    p_age      int
)
returns setof users
language sql
as $$
update users
set password = p_password,
    name     = p_name,
    surname  = p_surname,
    age      = p_age
where id = p_id
    returning *;
$$;

create or replace function fn_delete_user(p_id int)
returns void
language sql
as $$
delete from users where id = p_id;
$$;