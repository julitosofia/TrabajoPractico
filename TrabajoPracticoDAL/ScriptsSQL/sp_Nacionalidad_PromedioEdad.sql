USE TrabajoPractico
GO
CREATE PROCEDURE sp_Nacionaldiad_PromedioEdad
AS
BEGIN
	SELECT N.Nacionalidad, AVG(CAST(P.Edad AS FLOAT)) AS PromedioEdad
	FROM Nacionalidad N
	INNER JOIN Persona P ON N.IdNacionalidad = P.IdNacionalidad
	GROUP BY N.Nacionalidad
END
GO
