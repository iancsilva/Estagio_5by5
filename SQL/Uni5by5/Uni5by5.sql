CREATE DATABASE Uni5by5_Ian;

USE Uni5by5_Ian;

CREATE TABLE Livro(

	ISBN CHAR(7) NOT NULL,
	Titulo VARCHAR(50) NOT NULL,
	Editora VARCHAR(50),
	Ano_Publicacao INT,
	Qntd_Disponivel INT NOT NULL DEFAULT 0,


	CONSTRAINT Pk_Livro PRIMARY KEY(ISBN)
);

CREATE TABLE Usuario(

	ID_Usuario INT IDENTITY(1,1) NOT NULL,
	Nome VARCHAR(50) NOT NULL,
	Email VARCHAR(50) NOT NULL,
	Telefone CHAR(11),
	Data_Cadastro DATE NOT NULL DEFAULT GETDATE(),


	CONSTRAINT Pk_Usuario PRIMARY KEY(ID_Usuario),
	CONSTRAINT UQ_Usuario UNIQUE(Email)
);

CREATE TABLE Autor(

	ID_Autor INT IDENTITY(1,1) NOT NULL,
	Nome VARCHAR(100) NOT NULL,
	Nacionalidade VARCHAR(50),

	
	CONSTRAINT Pk_Autor PRIMARY KEY(ID_Autor)
);

CREATE TABLE Autoria(

    ID_Autor INT NOT NULL,
    ISBN CHAR(7) NOT NULL,

    CONSTRAINT Pk_Autoria PRIMARY KEY (ID_Autor, ISBN),
    CONSTRAINT Fk_Autoria_Autor FOREIGN KEY (ID_Autor) REFERENCES Autor(ID_Autor),
	CONSTRAINT Fk_Autoria_Livro FOREIGN KEY (ISBN) REFERENCES Livro(ISBN)
);

CREATE TABLE Emprestimo(

	ID_Emprestimo INT IDENTITY(1,1) NOT NULL,
	ID_Usuario INT NOT NULL,
	ISBN CHAR(7) NOT NULL,
	Data_Emprestimo DATE NOT NULL DEFAULT GETDATE(),
	Data_Prevista_Devolucao DATE NOT NULL DEFAULT DATEADD(DAY, 7, GETDATE()),
	Data_Real_Devolucao DATE,
	Status_Emprestimo VARCHAR(9) DEFAULT 'Ativo',


	CONSTRAINT Pk_Emprestimo PRIMARY KEY(ID_Emprestimo),
	CONSTRAINT Fk_Usuario FOREIGN KEY(ID_Usuario) REFERENCES Usuario(ID_Usuario),
	CONSTRAINT Fk_Livro FOREIGN KEY(ISBN) REFERENCES Livro(ISBN)
);