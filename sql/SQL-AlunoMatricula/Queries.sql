use Matheus_Alonso_Universidade5by5

EXEC SP_CadastrarAluno @pRA = 12345678,
						@pNOME = 'Kauet',
						@pCPF = '09876543211'

EXEC SP_CadastrarAluno @pRA = 9876543,
						@pNOME = 'Higor',
						@pCPF = '09876543212',
						@pTelefone = 1699998877,
						@pTipoTelefone = 'Celular'


SELECT * FROM Aluno
WHERE CPF = '09876543211'

UPDATE Aluno
SET CPF = '3455678869'
WHERE Nome = 'Higor'

SELECT * FROM Aluno 
FULL JOIN Telefone ON Aluno.RA = Telefone.FK_Aluno

SELECT * FROM Aluno 
FULL JOIN Matricula ON Aluno.RA = Matricula.FK_Aluno
full join DisciplinaMatricula on Matricula.ID = DisciplinaMatricula.FK_Matricula
full join Disciplina on DisciplinaMatricula.FK_Disciplina = Disciplina.SIGLA

select * from Disciplina

select * from DisciplinaMatricula

select * from Matricula

select * from Telefone