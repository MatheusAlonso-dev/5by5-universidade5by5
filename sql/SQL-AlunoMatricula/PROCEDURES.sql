use Matheus_Alonso_Universidade5by5;
go

--procedure para cadastrar aluno
CREATE or alter PROCEDURE SP_CadastrarAluno
	@pRA INT,
	@pNOME VARCHAR(50),
	@pCPF VARCHAR(11)

AS
BEGIN
	INSERT INTO Aluno VALUES(
		@pRA,
		@pNOME,
		@pCPF
	)	
END;
go

--procedure para alterar nome aluno
create or alter procedure SP_atualizar_aluno
	@pRA int,
	@pNovoNome varchar(50) = null,
	@pNovoCPF varchar(11) = null
as
begin
	if @pNovoNome is not null
	begin
		update Aluno
		set NOME = @pNovoNome
		where RA = @pRA
	end;

	if @pNovoCPF is not null
	begin
		update Aluno
		set CPF = @pNovoCPF
		where RA = @pRA
	end;
end;
go

--procedure para deletar aluno
create or alter procedure SP_deletar_aluno
	@pRA int
as
begin
	delete aluno
	where RA = @pRA
end;
go

--procedure para cadastrar telefone
create or alter procedure SP_CadastrarTelefone
	@pTelefone varchar(13),
	@pTipo varchar(20),
	@pRA int
as
begin
	INSERT INTO Telefone VALUES (
			@pTelefone,
			@pTipo,
			@pRA
		)
end;
go

--procedure para atualizar telefone
create or alter procedure SP_atualizar_Telefone
	@pFKAluno int,
	@pTipo varchar(20),
	@pNumero varchar(13),

	@pNovoTipo varchar(20),
	@pNovoNumero varchar(13)
as
begin
	
	if @pNovoNumero is not null and @pNovoTipo is not null
	begin
		update Telefone
		set NUMERO = @pNovoNumero, TIPO = @pNovoTipo
		where NUMERO = @pNumero and TIPO = @PTipo and FK_Aluno = @pFKAluno
	end;
	else
	if @pNovoNumero is not null
	begin
		update Telefone
		set NUMERO = @pNovoNumero
		where NUMERO = @pNumero and TIPO = @PTipo and FK_Aluno = @pFKAluno
	end;
	else
	if @pNovoTipo is not null
	begin
		update Telefone
		set TIPO = @pNovoTipo
		where NUMERO = @pNumero and TIPO = @PTipo and FK_Aluno = @pFKAluno
	end;
	
end;
go

--procedure para deletar telefone
create or alter procedure SP_deletar_telefone
	@pFKAluno int,
	@pTipo varchar(20),
	@pNumero varchar(13)
as
begin
	delete Telefone
	where NUMERO = @pNumero and TIPO = @PTipo and FK_Aluno = @pFKAluno
end;