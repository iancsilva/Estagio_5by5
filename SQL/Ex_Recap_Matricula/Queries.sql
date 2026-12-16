USE Ex_Recap_Matricula;
GO

EXEC SP_CadastrarAluno @pRA = 12345678,
						@pNOME = 'Kauet',
						@pCPF = '09876543211'

EXEC SP_CadastrarAluno @pRA = 1276543,
						@pNOME = 'Higor',
						@pCPF = '1255678869',
						@pTelefone = '1699998877',
						@pTipoTelefone = 'Celular'

SELECT * FROM Telefone

EXEC SP_CadastrarDisciplina 'DB', 'Banco de Dados', 'sla', 80;

EXEC SP_CadastrarDisciplina 'ED', 'Estrutura de Dados', 'sla', 60;

EXEC SP_CadastrarMatricula 2026, 1, 9876543;

EXEC SP_CadastrarMatricula 2026, 2, 12345678;

SELECT * FROM Aluno

SELECT * FROM Disciplina

SELECT * FROM Matricula

SELECT * FROM Aluno 
FULL JOIN Telefone ON Aluno.RA = Telefone.FK_Aluno