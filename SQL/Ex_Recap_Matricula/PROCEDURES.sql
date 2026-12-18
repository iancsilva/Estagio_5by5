USE Ex_Recap_Matricula;
GO

CREATE OR ALTER PROCEDURE SP_CadastrarAluno
	@pRA INT,
	@pNOME VARCHAR(50),
	@pCPF VARCHAR(11),
	@pTelefone CHAR(11) = NULL,
	@pTipoTelefone VARCHAR(20) = NULL
AS /* COMO */
BEGIN

		IF NOT EXISTS(SELECT 1 FROM Aluno WHERE RA = @pRA AND CPF = @pCPF)
		BEGIN
		INSERT INTO Aluno (RA, NOME, CPF)VALUES(
			@pRA,
			@pNOME,
			@pCPF
		)
		END

		IF (@pTelefone IS NOT NULL AND @pTipoTelefone IS NOT NULL AND NOT EXISTS(SELECT 1 FROM Telefone WHERE NUMERO = @pTelefone) AND EXISTS(SELECT 1 FROM Aluno WHERE RA = @pRA))
		BEGIN
			INSERT INTO Telefone VALUES (
				@pTelefone,
				@pTipoTelefone,
				@pRA
			)
		END

END;
GO

CREATE OR ALTER PROCEDURE SP_CadastrarDisciplina
	@pSIGLA CHAR(2),
	@pNOME VARCHAR(20),
	@pEMENTA VARCHAR(20),
	@pCARGA_HORARIA INT
AS
BEGIN

	INSERT INTO Disciplina (SIGLA, NOME, EMENTA, CARGA_HORARIA) VALUES(@pSIGLA, @pNOME, @pEMENTA, @pCARGA_HORARIA)

END;
GO

CREATE OR ALTER PROCEDURE SP_CadastrarMatricula
	@pANO INT,
	@pSEMESTRE INT,
	@FK_Aluno INT
AS
BEGIN

	INSERT INTO Matricula (ANO, SEMESTRE, FK_Aluno) VALUES (@pANO, @pSEMESTRE, @FK_Aluno)

END;
GO

CREATE OR ALTER PROCEDURE SP_CadastrarDisciplinaMatricula
    @pFK_Disciplina CHAR(2),
    @pFK_Matricula INT
AS
BEGIN

    INSERT INTO DisciplinaMatricula (FK_Disciplina, FK_Matricula)
    VALUES (@pFK_Disciplina, @pFK_Matricula);

END;
GO
