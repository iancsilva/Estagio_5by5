USE Uni5by5_Ian;
GO

CREATE PROC Cadastrar_Usuario
    @Nome VARCHAR(50),
    @Email VARCHAR(50),
    @Telefone CHAR(11) = NULL
AS
BEGIN

    BEGIN TRY

        DECLARE @Erro VARCHAR(100);

        SET @Erro = CASE
            WHEN @Nome IS NULL OR @Nome = '' THEN 'Informe o nome do usuario'
            WHEN @Email IS NULL OR @Email = '' THEN 'Informe o email do usuario'
            WHEN EXISTS(SELECT 1 FROM Usuario WHERE Email = @Email) THEN 'Ja existe um usuario cadastrado com esse email'
            ELSE '0'
        END;

        IF @Erro != '0'
            THROW 50001, @Erro, 1;

        INSERT INTO Usuario (Nome, Email, Telefone) VALUES (@Nome, @Email, @Telefone);

    END TRY
    BEGIN CATCH
        PRINT ERROR_MESSAGE();
    END CATCH

END;

