USE TrabajoPractico
GO
CREATE PROCEDURE sp_Profesion_Modificar
	@IdProfesion INT,
	@Profesion NVARCHAR(100)
AS
BEGIN
	UPDATE Profesion
	SET Profesion = @Profesion
	WHERE IdProfesion = @IdProfesion
END
GO
