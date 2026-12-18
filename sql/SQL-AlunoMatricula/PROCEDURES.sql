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
go

--procedure para inserir disciplina
create or alter procedure SP_cadastrar_disciplina
	@pSigla char(2),
	@pNome varchar(20),
	@pEmenta varchar(20),
	@pCargaHoraria int
as
begin
	insert into Disciplina(SIGLA, NOME, EMENTA, CARGA_HORARIA)
	values(@pSigla, @pNome, @pEmenta, @pCargaHoraria)
end;
go

--procedure para alterar disciplina
create or alter procedure SP_atualizar_disciplina
	@pSigla char(2),

	@pNovaSigla char(2) = null,
	@pNovoNome varchar(20) = null,
	@pNovaEmenta varchar(20) = null,
	@pNovaCargaHoraria int = null
as
begin
	if @pNovaSigla is not null
	begin
		update Disciplina
		set SIGLA = @pNovaSigla
		where SIGLA = @pSigla
	end;

	if @pNovoNome is not null
	begin
		update Disciplina
		set NOME = @pNovoNome
		where SIGLA = @pSigla
	end;

	if @pNovaEmenta is not null
	begin
		update Disciplina
		set EMENTA = @pNovaEmenta
		where SIGLA = @pSigla
	end;

	if @pNovaCargaHoraria != -1
	begin
		update Disciplina
		set CARGA_HORARIA = @pNovaCargaHoraria
		where SIGLA = @pSigla
	end;
	
end;
go

--procedure para deletar disciplina
create or alter procedure SP_deletar_disciplina
	@pSigla char(2)
as
begin
	delete Disciplina
	where SIGLA = @pSigla
end;
go

--procedure para criar matricula
create or alter procedure SP_cadastrar_matricula
	@pAno int,
	@pSemestre int,
	@pFK_Aluno int
as
begin
	insert into Matricula(ANO,SEMESTRE,[STATUS],FK_Aluno)
	values(@pAno, @pSemestre,'A',@pFK_Aluno)
end;
go

--procedure para atualizar matricula
create or alter procedure SP_update_matricula
	@pID int = null,
	@pNovoAno int = null,
	@pNovoSemestre int = null,
	@pNovoStatus char(1) = null
as
begin
	if @pNovoAno != -1
	begin
		update Matricula
		set ANO = @pNovoAno
		where ID = @pID
	end;

	if @pNovoSemestre != -1
	begin
		update Matricula
		set SEMESTRE = @pNovoSemestre
		where ID = @pID
	end;

	if @pNovoStatus != char(0)
	begin
		update Matricula
		set [STATUS] = @pNovoStatus
		where ID = @pID
	end;	
end;
go

--procedure cadastrar disciplina matricula
create or alter procedure SP_cadastrar_disciplina_matricula
	@pSiglaDisciplina char(2),
	@pIdMatricula int
as
begin
	insert into DisciplinaMatricula(FK_Disciplina,FK_Matricula)
	values(@pSiglaDisciplina,@pIdMatricula)
end;
go

--trigger para inserir notas

create or alter trigger tr_atualiza_disciplina_matricula
on DisciplinaMatricula
after update
as
begin

    if update(faltas)
    begin
        exec SP_verifica_reprovacao_faltas;
    end;


    if update(nota1) or update(nota2) or update(sub)
    begin

        update DisciplinaMatricula
        set media_final =
            case
                when inserted.sub is null
                     and (inserted.nota1 is null or inserted.nota2 is null)
                    then null

                when inserted.sub is null
                    then round((inserted.nota1 + inserted.nota2) / 2.0, 1)

                when inserted.nota1 is null
                    then round((inserted.sub + inserted.nota2) / 2.0, 1)

                when inserted.nota2 is null
                    then round((inserted.nota1 + inserted.sub) / 2.0, 1)

                when inserted.nota1 <= inserted.nota2
                    then round((inserted.sub + inserted.nota2) / 2.0, 1)

                else
                    round((inserted.nota1 + inserted.sub) / 2.0, 1)

            end

        from dbo.DisciplinaMatricula
        inner join inserted
            on DisciplinaMatricula.id = inserted.id;

        exec SP_atualiza_situacao_aluno;

    end;
end;
go


--procedure verificar faltas

create or alter procedure SP_verifica_reprovacao_faltas
as
begin
    update disciplinamatricula
    set situacao = 'reprovado'
    from disciplinamatricula
    inner join disciplina
        on disciplinamatricula.fk_disciplina = disciplina.sigla
    where disciplinamatricula.faltas > (disciplina.carga_horaria * 0.25);
end;
go

--procedure para atualizar situação

create or alter procedure SP_atualiza_situacao_aluno
as
begin
    update DisciplinaMatricula
    set situacao =
        case
            when DisciplinaMatricula.faltas > (Disciplina.carga_horaria * 0.25)
                then 'reprovado'

            when DisciplinaMatricula.media_final is null
                then DisciplinaMatricula.situacao

            when DisciplinaMatricula.media_final >= 6.0
                then 'aprovado'

			when DisciplinaMatricula.media_final >= 5.0
                then 'recuperacao'

            else 'reprovado'
        end

    from DisciplinaMatricula
    inner join Disciplina
        on DisciplinaMatricula.fk_disciplina = Disciplina.sigla
    where DisciplinaMatricula.media_final is not null
       or DisciplinaMatricula.faltas > (Disciplina.carga_horaria * 0.25);
end;



