USE TrabajoPractico
GO
CREATE PROCEDURE sp_Persona_PromedioEdad
AS
BEGIN
	SELECT AVG(CAST(Edad AS FLOAT)) AS PromedioEdad
	FROM Persona
END
GO
