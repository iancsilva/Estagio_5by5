USE Uni5by5_Ian;
GO

CREATE PROC Devolucao
	@ID_Usuario INT,
	@ISBN CHAR(7)
AS
BEGIN

	UPDATE Emprestimo
	SET Status_Emprestimo = 'Devolvido', Data_Real_Devolucao = GETDATE()
	WHERE ID_Usuario = @ID_Usuario AND ISBN = @ISBN;

	UPDATE Livro
	SET Qntd_Disponivel += 1
	WHERE ISBN = @ISBN;
	
END;