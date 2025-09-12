USE TrabajoPractico
GO
CREATE PROCEDURE sp_Persona_Eliminar
	@NroDePersona INT
AS
BEGIN
	DELETE FROM Persona
	WHERE NroDePersona = @NroDePersona
END
GO
