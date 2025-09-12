USE TrabajoPractico
GO
CREATE PROCEDURE sp_Profesion_ObtenerTodas
AS
BEGIN
	SELECT IdProfesion, Profesion
	FROM Profesion
END
GO
