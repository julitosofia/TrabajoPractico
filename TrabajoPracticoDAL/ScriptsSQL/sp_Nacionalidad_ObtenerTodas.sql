USE TrabajoPractico
GO
CREATE PROCEDURE sp_Nacionalidad_ObtenerTodas
AS
BEGIN
	SELECT IdNacionalidad, Nacionalidad FROM Nacionalidad
END
GO