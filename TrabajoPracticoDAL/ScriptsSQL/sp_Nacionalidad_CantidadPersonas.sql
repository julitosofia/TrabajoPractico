USE TrabajoPractico
Go
CREATE PROCEDURE sp_Nacionalidad_CantidadPersonas
AS
BEGIN
	SELECT N.Nacionalidad, COUNT(P.NroDePersona) AS Cantidad
	FROM Nacionalidad N
	INNER JOIN Persona P ON N.IdNacionalidad = P.IdNacionalidad
	GROUP BY N.Nacionalidad
	ORDER BY Cantidad DESC
END
GO
