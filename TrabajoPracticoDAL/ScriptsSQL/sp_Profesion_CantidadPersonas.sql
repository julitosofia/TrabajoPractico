USE TrabajoPractico
GO
CREATE PROCEDURE sp_Profesion_CantidadPersonas
AS
BEGIN
	SELECT PR.Profesion, COUNT(P.NroDePersona) AS Cantidad
	FROM Profesion PR
	INNER JOIN Persona P ON PR.IdProfesion = p.IdProfesion
	GROUP BY PR.Profesion
	ORDER BY Cantidad DESC
END
GO
