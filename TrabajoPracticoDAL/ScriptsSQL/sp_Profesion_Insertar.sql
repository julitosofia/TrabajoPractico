USE TrabajoPractico
GO
CREATE PROCEDURE sp_Profesion_Insertar
	@Profesion NVARCHAR(100)
AS
BEGIN
	INSERT INTO Profesion (Profesion)
	VALUES (@Profesion)
END
GO