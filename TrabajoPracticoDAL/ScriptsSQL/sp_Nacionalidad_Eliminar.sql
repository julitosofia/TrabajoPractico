USE TrabajoPractico
GO
CREATE PROCEDURE sp_Nacionalidad_Eliminar
	@IdNacionalidad INT
AS
BEGIN
	DELETE FROM Nacionalidad
	WHERE IdNacionalidad = @IdNacionalidad
END
GO