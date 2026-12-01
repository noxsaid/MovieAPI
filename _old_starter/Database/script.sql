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

INSERT INTO movies (id, title, director, release_year) VALUES (1, 'Interstellar', 'Christopher Nolan', 2014);
INSERT INTO movies (id, title, director, release_year) VALUES (2, 'The Matrix', 'The Wachowskis', 1999);
INSERT INTO movies (id, title, director, release_year) VALUES (3, 'Inception', 'Christopher Nolan', 2010);
INSERT INTO movies (id, title, director, release_year) VALUES (4, 'The Last Samurai', 'Edward Zwick', 2004);
