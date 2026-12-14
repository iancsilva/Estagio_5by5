EXEC Cadastrar_Usuario 'Ana Souza', 'ana@email.com', '16991234567';
EXEC Cadastrar_Usuario 'Bruno Lima', 'bruno@email.com', '16991234568';
EXEC Cadastrar_Usuario 'Carlos Mendes', 'carlos@email.com', '16991234569';
EXEC Cadastrar_Usuario 'Daniel Oliveira', 'daniel@email.com', '16991234570';
EXEC Cadastrar_Usuario 'Eduarda Santos', 'eduarda@email.com', '16991234571';
EXEC Cadastrar_Usuario 'Felipe Costa', 'felipe@email.com', '16991234572';
EXEC Cadastrar_Usuario 'Gabriela Alves', 'gabriela@email.com', '16991234573';
EXEC Cadastrar_Usuario 'Henrique Rocha', 'henrique@email.com', '16991234574';
EXEC Cadastrar_Usuario 'Isabela Martins', 'isabela@email.com', '16991234575';
EXEC Cadastrar_Usuario 'Joao Pereira', 'joao@email.com', '16991234576';

EXEC Cadastrar_Livro '1000001', 'Dom Casmurro', 'Atica', 1899, 3;
EXEC Cadastrar_Livro '1000002', 'Memorias Postumas', 'Martin Claret', 1881, 3;
EXEC Cadastrar_Livro '1000003', 'O Alienista', 'Penguin', 1882, 3;
EXEC Cadastrar_Livro '1000004', 'A Hora da Estrela', 'Rocco', 1977, 3;
EXEC Cadastrar_Livro '1000005', 'A Paixao Segundo G.H.', 'Rocco', 1964, 3;
EXEC Cadastrar_Livro '1000006', 'O Guarani', 'Principis', 1857, 3;
EXEC Cadastrar_Livro '1000007', 'Iracema', 'Martin Claret', 1865, 3;
EXEC Cadastrar_Livro '1000008', 'Senhora', 'Atica', 1875, 3;
EXEC Cadastrar_Livro '1000009', 'O Cortico', 'Atica', 1890, 3;
EXEC Cadastrar_Livro '1000010', 'O Mulato', 'Martin Claret', 1881, 3;
EXEC Cadastrar_Livro '1000011', 'Vidas Secas', 'Record', 1938, 3;
EXEC Cadastrar_Livro '1000012', 'Sao Bernardo', 'Record', 1934, 3;
EXEC Cadastrar_Livro '1000013', 'Capitaes da Areia', 'Companhia das Letras', 1937, 3;
EXEC Cadastrar_Livro '1000014', 'Gabriela', 'Companhia das Letras', 1958, 3;
EXEC Cadastrar_Livro '1000015', 'O Quinze', 'Jose Olympio', 1930, 3;
EXEC Cadastrar_Livro '1000016', 'Memorial de Maria Moura', 'Jose Olympio', 1992, 3;
EXEC Cadastrar_Livro '1000017', 'Grande Sertao: Veredas', 'Companhia das Letras', 1956, 3;
EXEC Cadastrar_Livro '1000018', 'Sagarana', 'Global', 1946, 3;
EXEC Cadastrar_Livro '1000019', 'A Moreninha', 'Atica', 1844, 3;
EXEC Cadastrar_Livro '1000020', 'Inocencia', 'Atica', 1872, 3;

EXEC Cadastrar_Autor 'Machado de Assis', 'Brasileira';
EXEC Cadastrar_Autor 'Clarice Lispector', 'Ucraniana';
EXEC Cadastrar_Autor 'Jose de Alencar', 'Brasileira';
EXEC Cadastrar_Autor 'Aluisio Azevedo', 'Brasileira';
EXEC Cadastrar_Autor 'Graciliano Ramos', 'Brasileira';
EXEC Cadastrar_Autor 'Jorge Amado', 'Brasileira';
EXEC Cadastrar_Autor 'Rachel de Queiroz', 'Brasileira';
EXEC Cadastrar_Autor 'Guimaraes Rosa', 'Brasileira';
EXEC Cadastrar_Autor 'Joaquim Manuel de Macedo', 'Brasileira';
EXEC Cadastrar_Autor 'Visconde de Taunay', 'Brasileira';

EXEC Cadastrar_Autoria 1, '1000001';
EXEC Cadastrar_Autoria 1, '1000002';
EXEC Cadastrar_Autoria 1, '1000003';

EXEC Cadastrar_Autoria 2, '1000004';
EXEC Cadastrar_Autoria 2, '1000005';

EXEC Cadastrar_Autoria 3, '1000006';
EXEC Cadastrar_Autoria 3, '1000007';
EXEC Cadastrar_Autoria 3, '1000008';

EXEC Cadastrar_Autoria 4, '1000009';
EXEC Cadastrar_Autoria 4, '1000010';

EXEC Cadastrar_Autoria 5, '1000011';
EXEC Cadastrar_Autoria 5, '1000012';

EXEC Cadastrar_Autoria 6, '1000013';
EXEC Cadastrar_Autoria 6, '1000014';

EXEC Cadastrar_Autoria 7, '1000015';
EXEC Cadastrar_Autoria 7, '1000016';

EXEC Cadastrar_Autoria 8, '1000017';
EXEC Cadastrar_Autoria 8, '1000018';

EXEC Cadastrar_Autoria 9, '1000019';

EXEC Cadastrar_Autoria 10, '1000020';

-- Usuario 1
EXEC Fazer_Emprestimo 1, '1000001';
EXEC Fazer_Emprestimo 1, '1000002';
EXEC Fazer_Emprestimo 1, '1000003';

-- Usuario 2
EXEC Fazer_Emprestimo 2, '1000004';
EXEC Fazer_Emprestimo 2, '1000005';
EXEC Fazer_Emprestimo 2, '1000006';

-- Usuario 3
EXEC Fazer_Emprestimo 3, '1000007';
EXEC Fazer_Emprestimo 3, '1000008';
EXEC Fazer_Emprestimo 3, '1000009';

-- Usuario 4
EXEC Fazer_Emprestimo 4, '1000010';
EXEC Fazer_Emprestimo 4, '1000011';
EXEC Fazer_Emprestimo 4, '1000012';

-- Usuario 5
EXEC Fazer_Emprestimo 5, '1000013';
EXEC Fazer_Emprestimo 5, '1000014';
EXEC Fazer_Emprestimo 5, '1000015';

-- Usuario 6
EXEC Fazer_Emprestimo 6, '1000016';
EXEC Fazer_Emprestimo 6, '1000017';
EXEC Fazer_Emprestimo 6, '1000018';

-- Usuario 7
EXEC Fazer_Emprestimo 7, '1000019';
EXEC Fazer_Emprestimo 7, '1000020';
EXEC Fazer_Emprestimo 7, '1000001';

-- Usuario 8
EXEC Fazer_Emprestimo 8, '1000002';
EXEC Fazer_Emprestimo 8, '1000003';
EXEC Fazer_Emprestimo 8, '1000004';

-- Usuario 9
EXEC Fazer_Emprestimo 9, '1000005';
EXEC Fazer_Emprestimo 9, '1000006';
EXEC Fazer_Emprestimo 9, '1000007';

-- Usuario 10
EXEC Fazer_Emprestimo 10, '1000008';
EXEC Fazer_Emprestimo 10, '1000009';
EXEC Fazer_Emprestimo 10, '1000010';


SELECT * FROM Usuario;

SELECT * FROM Livro;

SELECT * FROM Autor;

SELECT * FROM Autoria;

SELECT * FROM Emprestimo;