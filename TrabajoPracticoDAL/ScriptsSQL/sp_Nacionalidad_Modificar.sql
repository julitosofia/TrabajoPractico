USE TrabajoPractico
GO
CREATE PROCEDURE sp_Nacionalidad_Modificar
	@IdNacionalidad INT,
	@Nacionalidad NVARCHAR(100)
AS
BEGIN
	UPDATE Nacionalidad
	SET Nacionalidad = @Nacionalidad
	WHERE IdNacionalidad = @IdNacionalidad
END
GO