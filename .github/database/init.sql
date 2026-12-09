create table movies
(
    id           int auto_increment
        primary key,
    title        varchar(200) not null,
    director     varchar(150) not null,
    release_year int          not null,
    constraint chk_release_year
        check (`release_year` >= 1888)
);

create table users
(
    id            int auto_increment
        primary key,
    username      varchar(50)                         not null,
    password_hash varchar(512)                        not null,
    created_at    timestamp default CURRENT_TIMESTAMP not null,
    constraint username
        unique (username)
);

INSERT INTO movies (title, director, release_year) VALUES ('Interstellar', 'Christopher Nolan', 2014);
INSERT INTO movies (title, director, release_year) VALUES ('The Matrix', 'The Wachowskis', 1999);
INSERT INTO movies (title, director, release_year) VALUES ('Inception', 'Christopher Nolan', 2010);
INSERT INTO movies (title, director, release_year) VALUES ('The last samurai', 'Edward Zwick', 2003);