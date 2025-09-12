USE TrabajoPractico
GO
CREATE PROCEDURE sp_Profesion_ProximoId
AS
BEGIN
	SELECT ISNULL(MAX(IdProfesion), 0) + 1 AS ProximoId
	FROM Profesion
END
GO
