USE Uni5by5_Ian;
GO

CREATE PROCEDURE Atualizar_Status_Emprestimo
	@ID_Usuario INT,
	@ISBN CHAR(7)
AS
BEGIN

    UPDATE Emprestimo
	SET Status_Emprestimo = 'Atrasado'
	WHERE Data_Prevista_Devolucao < GETDATE() AND Status_Emprestimo = 'Ativo'

END;
