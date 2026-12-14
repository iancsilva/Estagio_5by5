
USE Uni5by5_Ian;
GO

CREATE PROC Fazer_Emprestimo
	@ID_Usuario INT,
	@ISBN CHAR(7)
AS
BEGIN

	BEGIN TRY

		EXEC Atualizar_Status_Emprestimo @ID_Usuario, @ISBN;

		DECLARE @Erro VARCHAR(100);

		SET @Erro = CASE
            WHEN @ID_Usuario IS NULL OR @ID_Usuario = '' THEN 'Informe o ID do usuario'
            WHEN @ISBN IS NULL OR @ISBN = '' THEN 'Informe o ISBN do livro'
			WHEN (SELECT Qntd_Disponivel FROM Livro WHERE ISBN = @ISBN) = 0 THEN 'Esse livro não está disponível'
			WHEN EXISTS(SELECT 1 FROM Emprestimo WHERE ID_Usuario = @ID_Usuario AND Status_Emprestimo = 'Atrasado') THEN 'O usuário está com um livro atrasado'
			WHEN EXISTS(SELECT 1 FROM Emprestimo WHERE ID_Usuario = @ID_Usuario AND ISBN = @ISBN AND Status_Emprestimo = 'Ativo') THEN 'O usuário já pegou esse livro emprestado'
			ELSE '0'
		END;

		IF @Erro != '0' 
			THROW 50000, @Erro, 1;

		INSERT INTO Emprestimo (ID_Usuario, ISBN) VALUES (@ID_Usuario, @ISBN);
		
		UPDATE Livro
		SET Qntd_Disponivel -= 1
		WHERE ISBN = @ISBN

	END TRY
	BEGIN CATCH
		PRINT ERROR_MESSAGE();
	END CATCH;
	
END;
