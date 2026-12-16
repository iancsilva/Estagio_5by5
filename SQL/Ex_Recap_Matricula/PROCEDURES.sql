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
		INSERT INTO Aluno VALUES(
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

CREATE PROCEDURE SP_CadastrarDisciplina
	@pSIGLA CHAR(2),
	@pNOME VARCHAR(20),
	@pEMENTA VARCHAR(20),
	@pCARGA_HORARIA INT
AS
BEGIN

	INSERT INTO Disciplina VALUES(@pSIGLA, @pNOME, @pEMENTA, @pCARGA_HORARIA)

END;
GO

CREATE PROCEDURE SP_CadastrarMatricula
	@pANO INT,
	@pSEMESTRE INT,
	@FK_Aluno INT,
	@pSTATUS CHAR(1) = 'A'
AS
BEGIN

	INSERT INTO Matricula (ANO, SEMESTRE, FK_Aluno, [STATUS]) VALUES (@pANO, @pSEMESTRE, @FK_Aluno, @pSTATUS)

END;