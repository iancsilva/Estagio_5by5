CREATE DATABASE Matricula_Aluno;

ALTER DATABASE Matricula_Aluno
SET RECURSIVE_TRIGGERS ON;

USE Matricula_Aluno;

CREATE TABLE Aluno(
	RA CHAR(14) NOT NULL,
	Nome VARCHAR(50) NOT NULL,
	CPF CHAR(14) NOT NULL,

	CONSTRAINT PK_Aluno PRIMARY KEY (RA),
	CONSTRAINT UQ_Aluno UNIQUE (CPF)
);

CREATE TABLE Telefone_Aluno(
	RA CHAR(14) NOT NULL,
	Numero CHAR(14) NOT NULL,
	Tipo VARCHAR(50) NOT NULL,

	CONSTRAINT FK_Aluno FOREIGN KEY (RA) REFERENCES Aluno(RA),
	CONSTRAINT PK_Telefone PRIMARY KEY (Numero)
);

CREATE TABLE Disciplina(
	Sigla CHAR(10) NOT NULL,
	Nome VARCHAR(50) NOT NULL,
	Ementa VARCHAR(50) NOT NULL,
	Qntd_Aulas INT NOT NULL,
	Carga_Horaria CHAR(5) NOT NULL,

	CONSTRAINT PK_Disciplina PRIMARY KEY (Sigla)
);


CREATE TABLE Matricula(
	RA CHAR(14) NOT NULL,
	Sigla CHAR(10) NOT NULL,
	Ano INT NOT NULL,
	semestre INT NOT NULL,
	Situacao VARCHAR(9) DEFAULT 'Aprovado',
	Faltas INT,
	Nota1 NUMERIC(4,2),
	Nota2 NUMERIC(4,2),
	Sub NUMERIC(4,2),
	Media_Final NUMERIC(4,2),

	CONSTRAINT FK_Matricula_Aluno FOREIGN KEY (RA) REFERENCES Aluno(RA),
	CONSTRAINT FK_Matricula_Disciplina FOREIGN KEY (Sigla) REFERENCES Disciplina(Sigla)
);

INSERT INTO Aluno VALUES 
('123456789.11-0', 'Jão', '123.456.789-00'),
('112233445.11-0', 'Tão', '111.222.333-00'),
('556677889.11-0', 'Papito', '444.555.656-00'),
('111222333.11-0', 'Aninha', '777.888.999-00'),
('444555656.11-0', 'Mariazita', '000.112.233-00'),
('777888999.11-0', 'Sapo Boy', '445.566.778-00'),
('321654987.11-0', 'Alice', '321.654.987-00');

SELECT * FROM Aluno;

DELETE FROM Telefone_Aluno;

INSERT INTO Telefone_Aluno VALUES 
('123456789.11-0', '(16)99712-3456', 'Celular'),
('112233445.11-0', '(16)99611-2233', 'Celular'),
('556677889.11-0', '(16)99744-5566', 'Celular'),
('111222333.11-0', '(16)99677-8899', 'Celular'),
('444555656.11-0', '(16)99711-1222', 'Celular'),
('777888999.11-0', '(16)99633-3444', 'Celular'),
('321654987.11-0', '(16)99755-5777', 'Celular');

SELECT * FROM Telefone_Aluno;


DELETE FROM Disciplina;

INSERT INTO Disciplina VALUES 
('DB1432', 'Banco de Dados', 'Sei lá qq é isso', 96, '80:00'),
('MT35346', 'Matriz', 'Sei lá qq é isso', 72, '60:00'),
('CS87353', 'C#', 'Sei lá qq é isso', 48, '40:00'),
('ED7835', 'Estrutura de Dados', 'Sei lá qq é isso', 72, '60:00'),
('POO5234', 'Programação Orientada a Objetos', 'Sei lá qq é isso', 96, '80:00'),
('AL7464', 'Algorítmos', 'Sei lá qq é isso', 48, '40:00'),
('RD3325', 'Redes', 'Sei lá qq é isso', 72, '60:00');


SELECT * FROM Disciplina;


DELETE FROM Matricula;

INSERT INTO Matricula (RA, Sigla, Ano, semestre) VALUES 
('123456789.11-0', 'DB1432', 2024, 1),
('123456789.11-0', 'AL7464', 2024, 1),
('123456789.11-0', 'CS87353', 2024, 1),
('112233445.11-0', 'MT35346', 2024, 2),
('112233445.11-0', 'RD3325', 2024, 2),
('556677889.11-0', 'CS87353', 2024, 1),
('556677889.11-0', 'AL7464', 2024, 1),
('111222333.11-0', 'ED7835', 2024, 2),
('111222333.11-0', 'DB1432', 2024, 1),
('111222333.11-0', 'AL7464', 2024, 1),
('444555656.11-0', 'POO5234', 2024, 2),
('777888999.11-0', 'DB1432', 2024, 1),
('777888999.11-0', 'AL7464', 2024, 1),
('777888999.11-0', 'MT35346', 2024, 2),
('321654987.11-0', 'CS87353', 2024, 1),
('321654987.11-0', 'RD3325', 2024, 2);


SELECT * FROM Matricula
ORDER BY RA, semestre;

UPDATE Matricula
SET Faltas = 10, Nota1 = 5, Nota2 = 10
WHERE RA = '123456789.11-0' AND Sigla = 'DB1432'

SELECT Matricula.RA, Aluno.Nome, Aluno.CPF, Matricula.Ano, Matricula.semestre, Matricula.Situacao as Situacao_Matricula, Disciplina.Sigla, Disciplina.Nome, Disciplina.Carga_Horaria, Matricula.Faltas, Matricula.Nota1, Matricula.Nota2, Matricula.Sub, Matricula.Media_Final
FROM Matricula JOIN Aluno ON Matricula.RA=Aluno.RA JOIN Disciplina ON Matricula.Sigla=Disciplina.Sigla
ORDER BY RA, semestre;
