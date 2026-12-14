USE Uni5by5_Ian;
GO

CREATE PROC Cadastrar_Autor
    @Nome VARCHAR(100),
    @Nacionalidade VARCHAR(50) = NULL
AS
BEGIN

    BEGIN TRY

        DECLARE @Erro VARCHAR(100);

        SET @Erro = CASE
            WHEN @Nome IS NULL OR @Nome = '' THEN 'Informe o nome do autor'
            ELSE '0'
        END;

        IF @Erro != '0'
            THROW 50003, @Erro, 1;

        INSERT INTO Autor VALUES (@Nome, @Nacionalidade);

    END TRY
    BEGIN CATCH
        PRINT ERROR_MESSAGE();
    END CATCH

END;