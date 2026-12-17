

Create database PruebaTecnica;
Use PruebaTecnica;

Create Table Pacientes(
IdPaciente INT PRIMARY KEY IDENTITY(1,1),
TipoDocumento NVARCHAR(2),
Documento NVARCHAR(50),
NombrePaciente NVARCHAR(100),
FechaNacimiento Date,
Correo NVARCHAR(70),
Genero NVARCHAR(2),
Direccion NVARCHAR(100),
Telefono INT,
Activo BIT
);


--Index
Create Index IX_PACIENTES_DOCUMENTO
ON PACIENTES(TipoDocumento,Documento);


-- Procedimiento almacenado para consultar todos los pacientes
CREATE PROCEDURE sp_ListarPacientes 
as Begin
	SELECT * FROM PACIENTES;
End;



-- Procedimiento almacenado para crear Paciente
ALTER PROCEDURE sp_CrearPaciente(
@TipoDocumento NVARCHAR(2),
@Documento NVARCHAR(50),
@NombrePaciente NVARCHAR(100),
@FechaNacimiento Date,
@Correo NVARCHAR(70),
@Genero NVARCHAR(2),
@Direccion NVARCHAR(100),
@Telefono NVARCHAR(10),
@Activo BIT
)
AS 
BEGIN
	
	INSERT INTO PACIENTES(TipoDocumento, Documento, NombrePaciente, FechaNacimiento,
	Correo, Genero, Direccion, Telefono, Activo) 
	VALUES(@TipoDocumento, @Documento, @NombrePaciente, @FechaNacimiento,
	@Correo, @Genero, @Direccion, @Telefono, @Activo);

END;



-- prueba insert
INSERT INTO PACIENTES(TipoDocumento, Documento, NombrePaciente, FechaNacimiento,
	Correo, Genero, Direccion, Telefono, Activo) 
	VALUES('CC', '1102', 'Pablo', 
	'1993-05-16 10:48:20.1234567',
	'mtorres@gmail.com', 'M', 'CAlle 123', '3173381261', 1);