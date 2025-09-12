USE TrabajoPractico
GO
CREATE PROCEDURE sp_Persona_ObtenerTodas
AS
BEGIN
	SELECT NroDePersona, Nombre, Apellido, Edad, Sexo, IdNacionalidad, IdProfesion
	FROM Persona
END
GO