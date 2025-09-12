USE TrabajoPractico
GO
CREATE PROCEDURE sp_Persona_Modificar
	@NroDePersona INT,
	@Nombre NVARCHAR(100),
	@Apellido NVARCHAR(100),
	@Edad INT,
	@Sexo NVARCHAR(10),
	@IdNacionalidad INT,
	@IdProfesion INT
AS
BEGIN
	UPDATE Persona
	SET Nombre = @Nombre,
		Apellido = @Apellido, 
		Edad = @Edad, 
		Sexo = @Sexo, 
		IdNacionalidad = @IdNacionalidad, 
		IdProfesion = @IdProfesion
	WHERE NroDePersona = @NroDePersona
END
GO
