create unique index if not exists ux_users_login
    on users (login);

create index if not exists ix_users_name_surname
    on users (name, surname);