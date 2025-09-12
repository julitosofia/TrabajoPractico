USE TrabajoPractico
GO
CREATE PROCEDURE sp_Nacionalidad_Insertar
	@Nacionalidad NVARCHAR(100)
AS
BEGIN
	INSERT INTO Nacionalidad (Nacionalidad)
	VALUES (@Nacionalidad)
END
GO