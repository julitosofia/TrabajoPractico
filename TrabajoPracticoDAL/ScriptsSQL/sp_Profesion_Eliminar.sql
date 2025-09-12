USE TrabajoPractico
GO
CREATE PROCEDURE sp_Profesion_Eliminar
	@IdProfesion INT
AS
BEGIN
	DELETE FROM Profesion
	WHERE IdProfesion = @IdProfesion
END
GO

