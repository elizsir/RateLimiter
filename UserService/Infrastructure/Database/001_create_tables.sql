create table if not exists users (
    id        serial primary key,
    login     text not null,
    password  text not null,
    name      text not null,
    surname   text not null,
    age       int not null
);