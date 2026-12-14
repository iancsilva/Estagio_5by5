USE Uni5by5_Ian;
GO

CREATE PROC Cadastrar_Livro
    @ISBN CHAR(7),
    @Titulo VARCHAR(50),
    @Editora VARCHAR(50) = NULL,
    @Ano_Publicacao INT = NULL,
    @Qntd_Disponivel INT = 0
AS
BEGIN

    BEGIN TRY

        DECLARE @Erro VARCHAR(100);

        SET @Erro = CASE
            WHEN @ISBN IS NULL THEN 'Informe o ISBN do livro'
            WHEN EXISTS(SELECT 1 FROM Livro WHERE ISBN = @ISBN) THEN 'Ja existe um livro cadastrado com esse ISBN'
            WHEN @Titulo IS NULL OR @Titulo = '' THEN 'Informe o titulo do livro'
            WHEN @Qntd_Disponivel IS NULL OR @Qntd_Disponivel < 0 THEN 'A quantidade disponivel nao pode ser negativa ou nula'
            ELSE '0'
        END;

        IF @Erro != '0'
            THROW 50002, @Erro, 1;

        INSERT INTO Livro VALUES (@ISBN, @Titulo, @Editora, @Ano_Publicacao, @Qntd_Disponivel);

    END TRY
    BEGIN CATCH
        PRINT ERROR_MESSAGE();
    END CATCH

END;
