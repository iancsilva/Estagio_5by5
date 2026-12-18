USE Ex_Recap_Matricula;
GO

CREATE OR ALTER TRIGGER TR_MatriculaStatus
ON Matricula
AFTER INSERT
AS BEGIN
	DECLARE @LastId INT;
	
	SELECT @LastId = ID FROM inserted
	
	UPDATE Matricula
		SET [STATUS] = 'A'
	WHERE ID = @LastId
END
GO

CREATE OR ALTER TRIGGER TR_InativarAluno
ON Aluno
INSTEAD OF DELETE
AS
BEGIN

    UPDATE A
    SET SITUACAO = 'I'
    FROM Aluno A
    INNER JOIN deleted D
    ON D.RA = A.RA;


    UPDATE M
    SET [STATUS] = 'I'
    FROM Matricula M
    INNER JOIN deleted D
    ON D.RA = M.FK_Aluno;

END;
GO

CREATE OR ALTER TRIGGER TR_InativarDisciplina
ON Disciplina
INSTEAD OF DELETE
AS
BEGIN

    UPDATE D
    SET SITUACAO = 'I'
    FROM Disciplina D
    INNER JOIN deleted DEL
        ON DEL.SIGLA = D.SIGLA;

    UPDATE DM
    SET SITUACAO_REGISTRO = 'I'
    FROM DisciplinaMatricula DM
    INNER JOIN deleted DEL
    ON DEL.SIGLA = DM.FK_Disciplina;

END;
GO

CREATE OR ALTER TRIGGER TR_InativarMatricula
ON Matricula
INSTEAD OF DELETE
AS
BEGIN

    UPDATE M
    SET [STATUS] = 'I'
    FROM Matricula M
    INNER JOIN deleted D
    ON D.ID = M.ID;
END;
GO

CREATE OR ALTER TRIGGER TR_InativarDisciplinaMatriculaAoDeletar
ON DisciplinaMatricula
INSTEAD OF DELETE
AS
BEGIN

    UPDATE DM
    SET SITUACAO_REGISTRO = 'I'
    FROM DisciplinaMatricula DM
    INNER JOIN deleted D
    ON D.ID = DM.ID;
END;
GO

CREATE OR ALTER TRIGGER TR_InativarDisciplinaMatricula
ON Matricula
AFTER UPDATE
AS
BEGIN

    IF NOT UPDATE([STATUS])
        RETURN;

    UPDATE DM
    SET SITUACAO_REGISTRO = 'I'
    FROM DisciplinaMatricula DM
    INNER JOIN inserted I
    ON I.ID = DM.FK_Matricula
    WHERE I.[STATUS] = 'I';
END;
GO

CREATE OR ALTER TRIGGER Verificar_Aprovacao
ON DisciplinaMatricula
AFTER UPDATE
AS
BEGIN

    DECLARE 
        @ID INT,
        @Sigla CHAR(2),
        @Situacao VARCHAR(15),
        @Faltas INT,
        @Carga_Horaria INT,
        @Nota1 NUMERIC(3,1),
        @Nota2 NUMERIC(3,1),
        @Sub NUMERIC(3,1),
        @Media_Final NUMERIC(3,1)

    SELECT
        @ID = ID,
        @Sigla = FK_Disciplina,
        @Situacao = Situacao,
        @Faltas = Faltas,
        @Nota1 = Nota1,
        @Nota2 = Nota2,
        @Sub = Sub,
        @Media_Final = Media_Final
    FROM INSERTED

    SELECT @Carga_Horaria = CARGA_HORARIA
    FROM Disciplina
    WHERE SIGLA = @Sigla

    IF UPDATE(Nota2)
    BEGIN

        SET @Media_Final = (@Nota1 + @Nota2) / 2

        UPDATE DisciplinaMatricula
        SET MEDIA_FINAL = @Media_Final
        WHERE ID = @ID

    END

    IF UPDATE(Sub)
    BEGIN

        IF @Nota1 <= @Nota2
        BEGIN

            SET @Media_Final = (@Sub + @Nota2) / 2

            UPDATE DisciplinaMatricula
            SET MEDIA_FINAL = @Media_Final
            WHERE ID = @ID

        END
        ELSE
        BEGIN

            SET @Media_Final = (@Nota1 + @Sub) / 2

            UPDATE DisciplinaMatricula
            SET MEDIA_FINAL = @Media_Final
            WHERE ID = @ID

        END

    END

    IF UPDATE(Media_Final) OR UPDATE(Nota2) OR UPDATE(Sub) OR UPDATE(Faltas)
    BEGIN

        IF @Faltas > (@Carga_Horaria * 0.25)
            OR (@Media_Final IS NOT NULL AND @Media_Final < 7)
        BEGIN

            UPDATE DisciplinaMatricula
            SET Situacao = 'Reprovado'
            WHERE ID = @ID

            PRINT('Aluno reprovado!')

        END
        ELSE IF @Media_Final >= 7
        BEGIN

            UPDATE DisciplinaMatricula
            SET Situacao = 'Aprovado'
            WHERE ID = @ID

            PRINT('Aluno aprovado!')

        END
        ELSE
        BEGIN

            UPDATE DisciplinaMatricula
            SET Situacao = NULL
            WHERE ID = @ID

        END

    END

END;
GO
