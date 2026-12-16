use matricula

CREATE PROCEDURE SP_CadastrarAluno
	@pRA INT,
	@pNOME VARCHAR(50),
	@pCPF VARCHAR(11),
	@pTelefone INT = NULL,
	@pTipoTelefone VARCHAR(20) = NULL
AS /* COMO */
BEGIN
	INSERT INTO Aluno VALUES(
		@pRA,
		@pNOME,
		@pCPF
	)
	IF (@pTelefone IS NOT NULL AND @pTipoTelefone IS NOT NULL)
	BEGIN
		INSERT INTO Telefone VALUES (
			@pTelefone,
			@pTipoTelefone,
			@pRA
		)
	END
END;
