USE Uni5by5_Ian;
GO

CREATE PROC Cadastrar_Autoria
    @ID_Autor INT,
    @ISBN CHAR(7)
AS
BEGIN

    BEGIN TRY

        DECLARE @Erro VARCHAR(100);

        SET @Erro = CASE
            WHEN @ID_Autor IS NULL THEN 'Informe o ID do autor'
            WHEN NOT EXISTS(SELECT 1 FROM Autor WHERE ID_Autor = @ID_Autor) THEN 'Esse autor nao esta cadastrado'
            WHEN @ISBN IS NULL OR @ISBN = '' THEN 'Informe o ISBN do livro'
            WHEN NOT EXISTS(SELECT 1 FROM Livro WHERE ISBN = @ISBN) THEN 'Esse livro nao esta cadastrado'
            WHEN EXISTS( SELECT 1 FROM Autoria WHERE ID_Autor = @ID_Autor AND ISBN = @ISBN) THEN 'Essa relacao de autoria ja existe'
            ELSE '0'
        END;

        IF @Erro != '0'
            THROW 50004, @Erro, 1;

        INSERT INTO Autoria VALUES (@ID_Autor, @ISBN);

    END TRY
    BEGIN CATCH
        PRINT ERROR_MESSAGE();
    END CATCH

END;