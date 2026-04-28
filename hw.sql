create table movies
(
	id serial primary key,
	title varchar(100) not null,
	director varchar(100) not null,
	year int
);

INSERT INTO movies (title, director, year) VALUES
('Inception', 'Christopher Nolan', 2010),
('The Godfather', 'Francis Ford Coppola', 1972),
('Pulp Fiction', 'Quentin Tarantino', 1994),
('The Shawshank Redemption', 'Frank Darabont', 1994),
('Interstellar', 'Christopher Nolan', 2014),
('Fight Club', 'David Fincher', 1999),
('The Matrix', 'Lana Wachowski & Lilly Wachowski', 1999),
('Forrest Gump', 'Robert Zemeckis', 1994),
('The Dark Knight', 'Christopher Nolan', 2008),
('Parasite', 'Bong Joon-ho', 2019);

select * from movies