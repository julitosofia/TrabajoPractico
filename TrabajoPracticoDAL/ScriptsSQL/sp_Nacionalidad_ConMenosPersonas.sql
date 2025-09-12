USE TrabajoPractico
GO
CREATE PROCEDURE sp_Nacionalidad_ConMenosPersonas
AS
BEGIN
	SELECT TOP 1 N.Nacionalidad
	FROM Nacionalidad N
	INNER JOIN Persona P ON N.IdNacionalidad = P.IdNacionalidad
	GROUP BY N.Nacionalidad
	ORDER BY COUNT(P.NroDePersona) ASC
END
GO
