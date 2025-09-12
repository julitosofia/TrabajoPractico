USE TrabajoPractico
GO
CREATE PROCEDURE sp_Profesion_ConMenosPersonas
AS
BEGIN
	SELECT TOP 1 PR.Profesion
	FROM Profesion PR
	INNER JOIN Persona P ON PR.IdProfesion = P.IdProfesion
	GROUP BY PR.Profesion
	ORDER BY COUNT(P.NroDePersona) ASC
END
GO
