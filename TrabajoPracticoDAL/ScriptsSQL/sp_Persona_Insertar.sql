USE TrabajoPractico
GO
CREATE PROCEDURE sp_Persona_Insertar
	@NroDePersona INT,
	@Nombre NVARCHAR(100),
	@Apellido NVARCHAR(100),
	@Edad INT,
	@Sexo NVARCHAR(100),
	@IdNacionalidad INT,
	@IdProfesion INT
AS
BEGIN
	INSERT INTO Persona (NroDePersona, Nombre,Apellido,Edad,Sexo,IdNacionalidad,IdProfesion)
	VALUES(@NroDePersona,@Nombre,@Apellido,@Edad,@Sexo,@IdNacionalidad,@IdProfesion)
END
GO