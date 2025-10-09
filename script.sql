-- CRIANDO O BANCO DE DADOS
CREATE DATABASE dbloja;

-- USANDO O BANCO DE DADOS
USE dbloja;

-- CRIANDO AS TABELAS DO BANCO DE DADDOS
CREATE TABLE Usuario(
id int primary key auto_increment,
email varchar(40) not null,
senha varchar(40) not null
);

CREATE TABLE Cliente (
codCli int primary key auto_increment,
nomeCli varchar(40) not null,
telCli varchar(40) not null,
emailCli varchar(40) not null
);

-- CONSULTANDO AS TABELAS DO BANC0

SELECT * FROM Usuario;
SELECT * FROM Cliente;

insert into usuario (email,senha) values ('admin@gmail.com','123456');