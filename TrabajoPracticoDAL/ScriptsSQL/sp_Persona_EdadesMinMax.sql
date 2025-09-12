USE TrabajoPractico
GO
CREATE PROCEDURE sp_Persona_EdadesMinMax
AS
BEGIN
	SELECT MIN(Edad) AS EdadMinima, MAX(Edad) AS EdadMaxima
	FROM Persona
END
GO