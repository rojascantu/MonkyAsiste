/* =====================================================================
   MonkyAsiste - Base de datos completa (SQL Server)
   Como usarlo: abrir en SQL Server Management Studio y presionar F5 UNA vez.
   En Azure SQL: crear la base desde el portal y ejecutar desde "Hora de Peru".

   Cuentas (clave: Monky2026*)
     admin@monkyasiste.pe       Administrador
     asesor@monkyasiste.pe      Asesor
     bohorquez@monkyasiste.pe   Conductor (Andy Bohorquez)
     rojas@monkyasiste.pe       Conductor (Diego Rojas)
   ===================================================================== */

-- ATENCION: si la base ya existe, se borra (con sus datos) y se crea de nuevo
USE master;
GO
IF DB_ID('MonkyAsisteBD') IS NOT NULL
BEGIN
    ALTER DATABASE MonkyAsisteBD SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE MonkyAsisteBD;
END
GO
CREATE DATABASE MonkyAsisteBD;
GO
USE MonkyAsisteBD;
GO

/* Hora de Peru (Azure trabaja con otra zona horaria) */
-- 1) FUNCION: HORA ACTUAL DE LIMA
CREATE OR ALTER FUNCTION dbo.FN_HoraLima()
RETURNS DATETIME2(0)
AS
BEGIN
    RETURN CAST(SYSDATETIMEOFFSET() AT TIME ZONE 'SA Pacific Standard Time' AS DATETIME2(0));
END;
GO

/* ============================ 1. TABLAS ============================ */

CREATE TABLE Rol (
    RolID        INT IDENTITY(1,1) CONSTRAINT PK_Rol PRIMARY KEY,
    Nombre       NVARCHAR(30)  NOT NULL CONSTRAINT UQ_Rol_Nombre UNIQUE,
    Descripcion  NVARCHAR(150) NOT NULL
);
GO

CREATE TABLE Empleado (
    EmpleadoID    INT IDENTITY(1,1) CONSTRAINT PK_Empleado PRIMARY KEY,
    Nombres       NVARCHAR(80)  NOT NULL,
    Apellidos     NVARCHAR(80)  NOT NULL,
    DNI           CHAR(8)       NOT NULL CONSTRAINT UQ_Empleado_DNI UNIQUE
                  CONSTRAINT CK_Empleado_DNI CHECK (DNI NOT LIKE '%[^0-9]%'),
    Correo        NVARCHAR(120) NOT NULL CONSTRAINT UQ_Empleado_Correo UNIQUE,
    Telefono      VARCHAR(15)   NOT NULL,
    Foto          NVARCHAR(200) NULL,
    RolID         INT           NOT NULL CONSTRAINT FK_Empleado_Rol REFERENCES Rol(RolID),
    Licencia      VARCHAR(20)   NULL,          -- solo conductores
    Estado        VARCHAR(10)   NOT NULL CONSTRAINT DF_Empleado_Estado DEFAULT 'Activo'
                  CONSTRAINT CK_Empleado_Estado CHECK (Estado IN ('Activo','Inactivo')),
    FechaRegistro DATETIME2(0)  NOT NULL CONSTRAINT DF_Empleado_Fecha DEFAULT dbo.FN_HoraLima()
);
GO

CREATE TABLE Usuario (
    UsuarioID  INT IDENTITY(1,1) CONSTRAINT PK_Usuario PRIMARY KEY,
    EmpleadoID INT           NOT NULL CONSTRAINT UQ_Usuario_Empleado UNIQUE
               CONSTRAINT FK_Usuario_Empleado REFERENCES Empleado(EmpleadoID),
    Correo     NVARCHAR(120) NOT NULL CONSTRAINT UQ_Usuario_Correo UNIQUE,
    Clave      VARCHAR(100)  NOT NULL,         -- hash BCrypt (60 caracteres)
    Estado     VARCHAR(10)   NOT NULL CONSTRAINT DF_Usuario_Estado DEFAULT 'Activo'
               CONSTRAINT CK_Usuario_Estado CHECK (Estado IN ('Activo','Inactivo'))
);
GO

CREATE TABLE Vehiculo (
    VehiculoID          INT IDENTITY(1,1) CONSTRAINT PK_Vehiculo PRIMARY KEY,
    Placa               VARCHAR(10)  NOT NULL CONSTRAINT UQ_Vehiculo_Placa UNIQUE,
    Marca               NVARCHAR(40) NOT NULL,
    Modelo              NVARCHAR(40) NOT NULL,
    Anio                SMALLINT     NOT NULL CONSTRAINT CK_Vehiculo_Anio CHECK (Anio BETWEEN 1990 AND 2100),
    Capacidad           TINYINT      NOT NULL CONSTRAINT CK_Vehiculo_Capacidad CHECK (Capacidad > 0),
    AdaptadoSillaRuedas BIT          NOT NULL CONSTRAINT DF_Vehiculo_Silla DEFAULT 0,
    TieneRampa          BIT          NOT NULL CONSTRAINT DF_Vehiculo_Rampa DEFAULT 0,
    TieneAnclajes       BIT          NOT NULL CONSTRAINT DF_Vehiculo_Anclajes DEFAULT 0,
    Estado              VARCHAR(20)  NOT NULL CONSTRAINT DF_Vehiculo_Estado DEFAULT 'Disponible'
                        CONSTRAINT CK_Vehiculo_Estado CHECK (Estado IN ('Disponible','En servicio','En mantenimiento','Inactivo'))
);
GO

CREATE TABLE Reserva (
    ReservaID             INT IDENTITY(1,1) CONSTRAINT PK_Reserva PRIMARY KEY,
    -- Pasajero (guardado en la reserva durante el MVP)
    PasajeroNombre        NVARCHAR(120) NOT NULL,
    PasajeroTelefono      VARCHAR(15)   NOT NULL,
    -- Solicitud
    CanalSolicitud        VARCHAR(20)   NOT NULL
                          CONSTRAINT CK_Reserva_Canal CHECK (CanalSolicitud IN ('WhatsApp','Chat con asesor','Web')),
    TipoServicio          NVARCHAR(40)  NOT NULL,
    FechaServicio         DATE          NOT NULL,
    HoraServicio          TIME(0)       NOT NULL,
    DuracionEstimadaMin   SMALLINT      NOT NULL CONSTRAINT DF_Reserva_Duracion DEFAULT 120
                          CONSTRAINT CK_Reserva_Duracion CHECK (DuracionEstimadaMin BETWEEN 15 AND 720),
    Origen                NVARCHAR(200) NOT NULL,
    Destino               NVARCHAR(200) NOT NULL,
    -- Asistencia
    TipoApoyo             NVARCHAR(60)  NULL,
    UsaSillaRuedas        BIT NOT NULL CONSTRAINT DF_Reserva_Silla   DEFAULT 0,
    UsaMuletas            BIT NOT NULL CONSTRAINT DF_Reserva_Muletas DEFAULT 0,
    UsaAndador            BIT NOT NULL CONSTRAINT DF_Reserva_Andador DEFAULT 0,
    RequiereRampa         BIT NOT NULL CONSTRAINT DF_Reserva_Rampa   DEFAULT 0,
    RequiereAyudaAbordaje BIT NOT NULL CONSTRAINT DF_Reserva_Ayuda   DEFAULT 0,
    CantAcompanantes      TINYINT NOT NULL CONSTRAINT DF_Reserva_Acomp DEFAULT 0,
    Observaciones         NVARCHAR(300) NULL,
    -- Operacion
    AsesorID              INT NOT NULL CONSTRAINT FK_Reserva_Asesor    REFERENCES Empleado(EmpleadoID),
    ConductorID           INT NULL     CONSTRAINT FK_Reserva_Conductor REFERENCES Empleado(EmpleadoID),
    VehiculoID            INT NULL     CONSTRAINT FK_Reserva_Vehiculo  REFERENCES Vehiculo(VehiculoID),
    Estado                VARCHAR(20)  NOT NULL CONSTRAINT DF_Reserva_Estado DEFAULT 'Pendiente'
                          CONSTRAINT CK_Reserva_Estado CHECK (Estado IN ('Pendiente','Confirmada','Asignada','En curso','Finalizada','Cancelada')),
    FechaRegistro         DATETIME2(0) NOT NULL CONSTRAINT DF_Reserva_FechaReg DEFAULT dbo.FN_HoraLima(),
    -- Columnas calculadas para validar choques de horario
    FechaHoraInicio AS (CAST(FechaServicio AS DATETIME) + CAST(HoraServicio AS DATETIME)),
    FechaHoraFin    AS (DATEADD(MINUTE, DuracionEstimadaMin, CAST(FechaServicio AS DATETIME) + CAST(HoraServicio AS DATETIME))),
    -- Una reserva asignada/en curso/finalizada siempre tiene conductor y vehiculo
    CONSTRAINT CK_Reserva_Recursos CHECK (
        Estado IN ('Pendiente','Confirmada','Cancelada')
        OR (ConductorID IS NOT NULL AND VehiculoID IS NOT NULL))
);
GO

CREATE TABLE HistorialReserva (
    HistorialID    INT IDENTITY(1,1) CONSTRAINT PK_Historial PRIMARY KEY,
    ReservaID      INT          NOT NULL CONSTRAINT FK_Historial_Reserva REFERENCES Reserva(ReservaID),
    EstadoAnterior VARCHAR(20)  NULL,
    EstadoNuevo    VARCHAR(20)  NOT NULL,
    UsuarioID      INT          NOT NULL CONSTRAINT FK_Historial_Usuario REFERENCES Usuario(UsuarioID),
    FechaCambio    DATETIME2(0) NOT NULL CONSTRAINT DF_Historial_Fecha DEFAULT dbo.FN_HoraLima(),
    Observacion    NVARCHAR(250) NULL
);
GO

/* ============================ 2. INDICES ============================ */
CREATE INDEX IX_Reserva_Estado_Fecha ON Reserva (Estado, FechaServicio);
CREATE INDEX IX_Reserva_Conductor    ON Reserva (ConductorID, FechaServicio);
CREATE INDEX IX_Reserva_Vehiculo     ON Reserva (VehiculoID, FechaServicio);
CREATE INDEX IX_Historial_Reserva    ON HistorialReserva (ReservaID);
GO

-- Chat de la web y perfil del conductor
CREATE TABLE ChatWeb (
    ChatID      CHAR(32)     NOT NULL CONSTRAINT PK_ChatWeb PRIMARY KEY,
    Nombre      NVARCHAR(60) NOT NULL,
    FechaInicio DATETIME2(0) NOT NULL CONSTRAINT DF_ChatWeb_Inicio DEFAULT dbo.FN_HoraLima(),
    FechaCierre DATETIME2(0) NULL,
    Cerrado     BIT          NOT NULL CONSTRAINT DF_ChatWeb_Cerrado DEFAULT 0
);
GO

CREATE TABLE ChatWebMensaje (
    MensajeID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ChatWebMensaje PRIMARY KEY,
    ChatID    CHAR(32)      NOT NULL,
    Autor     NVARCHAR(100) NOT NULL,
    EsAsesor  BIT           NOT NULL,
    Texto     NVARCHAR(300) NOT NULL,
    Fecha     DATETIME2(0)  NOT NULL CONSTRAINT DF_ChatWebMensaje_Fecha DEFAULT dbo.FN_HoraLima()
);
GO

CREATE INDEX IX_ChatWebMensaje_Chat ON ChatWebMensaje (ChatID, MensajeID);
GO

CREATE TABLE PerfilConductor (
    EmpleadoID         INT           NOT NULL CONSTRAINT PK_PerfilConductor PRIMARY KEY
                                     CONSTRAINT FK_Perfil_Empleado REFERENCES Empleado(EmpleadoID),
    Idiomas            NVARCHAR(200) NOT NULL CONSTRAINT DF_Perfil_Idiomas DEFAULT N'',
    Preferencias       NVARCHAR(300) NOT NULL CONSTRAINT DF_Perfil_Preferencias DEFAULT N'',
    EmergenciaNombre   NVARCHAR(100) NOT NULL CONSTRAINT DF_Perfil_EmNombre DEFAULT N'',
    EmergenciaTelefono VARCHAR(15)   NOT NULL CONSTRAINT DF_Perfil_EmTelefono DEFAULT '',
    LicenciaVence      DATE          NULL,
    Foto               VARBINARY(MAX) NULL,
    FotoTipo           VARCHAR(30)   NULL,
    Actualizado        DATETIME2(0)  NOT NULL CONSTRAINT DF_Perfil_Actualizado DEFAULT dbo.FN_HoraLima(),
    Completo AS (CASE WHEN FotoTipo IS NOT NULL AND LEN(Idiomas) > 0 AND LEN(Preferencias) > 0
                       AND LEN(EmergenciaNombre) > 0 AND LEN(EmergenciaTelefono) > 0 AND LicenciaVence IS NOT NULL
                      THEN CONVERT(BIT, 1) ELSE CONVERT(BIT, 0) END)
);
GO

/* ============================ 3. VISTAS Y PROCEDIMIENTOS ============================ */
-- CONDUCTORES HABILITADOS: PERFIL COMPLETO Y LICENCIA VIGENTE (HORA DE LIMA)
CREATE OR ALTER VIEW V_ConductorHabilitado
AS
    SELECT EmpleadoID FROM PerfilConductor
    WHERE Completo = 1 AND LicenciaVence >= CAST(dbo.FN_HoraLima() AS DATE);
GO

CREATE OR ALTER PROCEDURE SP_Rol_Listar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT RolID, Nombre, Descripcion FROM Rol ORDER BY RolID;
END
GO

-- Orden de columnas (para el repositorio):
-- 0 EmpleadoID, 1 Nombres, 2 Apellidos, 3 DNI, 4 Correo, 5 Telefono, 6 Foto,
-- 7 RolID, 8 RolNombre, 9 Licencia, 10 Estado
CREATE OR ALTER PROCEDURE SP_Empleado_Listar
    @Buscar        NVARCHAR(100) = NULL,
    @RolID         INT = NULL,
    @Pagina        INT = 1,
    @TamanoPagina  INT = 10
AS
BEGIN
    SET NOCOUNT ON;
    SELECT e.EmpleadoID, e.Nombres, e.Apellidos, e.DNI, e.Correo, e.Telefono,
           ISNULL(e.Foto, N'') AS Foto, e.RolID, r.Nombre AS RolNombre,
           ISNULL(e.Licencia, '') AS Licencia, e.Estado,
           COUNT(*) OVER() AS TotalRegistros
    FROM Empleado e
    INNER JOIN Rol r ON r.RolID = e.RolID
    WHERE (@RolID IS NULL OR e.RolID = @RolID)
      AND (@Buscar IS NULL OR e.Nombres LIKE N'%' + @Buscar + N'%'
                           OR e.Apellidos LIKE N'%' + @Buscar + N'%'
                           OR e.DNI LIKE @Buscar + N'%')
    ORDER BY e.Apellidos, e.Nombres
    OFFSET (@Pagina - 1) * @TamanoPagina ROWS FETCH NEXT @TamanoPagina ROWS ONLY;
END
GO

CREATE OR ALTER PROCEDURE SP_Empleado_ObtenerPorID
    @EmpleadoID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT e.EmpleadoID, e.Nombres, e.Apellidos, e.DNI, e.Correo, e.Telefono,
           ISNULL(e.Foto, N'') AS Foto, e.RolID, r.Nombre AS RolNombre,
           ISNULL(e.Licencia, '') AS Licencia, e.Estado
    FROM Empleado e INNER JOIN Rol r ON r.RolID = e.RolID
    WHERE e.EmpleadoID = @EmpleadoID;
END
GO

CREATE OR ALTER PROCEDURE SP_Empleado_ObtenerPorDNI
    @DNI CHAR(8)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT e.EmpleadoID, e.Nombres, e.Apellidos, e.DNI, e.Correo, e.Telefono,
           ISNULL(e.Foto, N'') AS Foto, e.RolID, r.Nombre AS RolNombre,
           ISNULL(e.Licencia, '') AS Licencia, e.Estado
    FROM Empleado e INNER JOIN Rol r ON r.RolID = e.RolID
    WHERE e.DNI = @DNI;
END
GO

-- Conductores activos (para combos de asignacion)
CREATE OR ALTER PROCEDURE SP_Empleado_ListarConductores
AS
BEGIN
    SET NOCOUNT ON;
    SELECT e.EmpleadoID, e.Nombres, e.Apellidos, e.DNI, e.Correo, e.Telefono,
           ISNULL(e.Foto, N'') AS Foto, e.RolID, r.Nombre AS RolNombre,
           ISNULL(e.Licencia, '') AS Licencia, e.Estado
    FROM Empleado e INNER JOIN Rol r ON r.RolID = e.RolID
    WHERE r.Nombre = N'Conductor' AND e.Estado = 'Activo'
    ORDER BY e.Apellidos, e.Nombres;
END
GO

-- @EmpleadoID = 0 indica DNI o correo repetido
CREATE OR ALTER PROCEDURE SP_Empleado_Insertar
    @Nombres   NVARCHAR(80),
    @Apellidos NVARCHAR(80),
    @DNI       CHAR(8),
    @Correo    NVARCHAR(120),
    @Telefono  VARCHAR(15),
    @Foto      NVARCHAR(200) = NULL,
    @RolID     INT,
    @Licencia  VARCHAR(20) = NULL,
    @EmpleadoID INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @EmpleadoID = 0;

    IF EXISTS (SELECT 1 FROM Empleado WHERE DNI = @DNI OR Correo = @Correo)
        RETURN;

    IF EXISTS (SELECT 1 FROM Rol WHERE RolID = @RolID AND Nombre = N'Conductor')
       AND (@Licencia IS NULL OR LTRIM(RTRIM(@Licencia)) = '')
        THROW 50010, 'El conductor debe tener numero de licencia.', 1;

    INSERT INTO Empleado (Nombres, Apellidos, DNI, Correo, Telefono, Foto, RolID, Licencia)
    VALUES (@Nombres, @Apellidos, @DNI, @Correo, @Telefono, @Foto, @RolID, @Licencia);

    SET @EmpleadoID = SCOPE_IDENTITY();
END
GO

-- Si @Foto es NULL se conserva la foto actual (la actualizacion no exige foto)
CREATE OR ALTER PROCEDURE SP_Empleado_Actualizar
    @EmpleadoID INT,
    @Nombres    NVARCHAR(80),
    @Apellidos  NVARCHAR(80),
    @DNI        CHAR(8),
    @Correo     NVARCHAR(120),
    @Telefono   VARCHAR(15),
    @Foto       NVARCHAR(200) = NULL,
    @RolID      INT,
    @Licencia   VARCHAR(20) = NULL,
    @Actualizado BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Actualizado = 0;

    IF NOT EXISTS (SELECT 1 FROM Empleado WHERE EmpleadoID = @EmpleadoID) RETURN;
    IF EXISTS (SELECT 1 FROM Empleado WHERE (DNI = @DNI OR Correo = @Correo) AND EmpleadoID <> @EmpleadoID)
        THROW 50011, 'El DNI o el correo ya pertenecen a otro empleado.', 1;

    IF EXISTS (SELECT 1 FROM Rol WHERE RolID = @RolID AND Nombre = N'Conductor')
       AND (@Licencia IS NULL OR LTRIM(RTRIM(@Licencia)) = '')
        THROW 50010, 'El conductor debe tener numero de licencia.', 1;

    UPDATE Empleado
    SET Nombres = @Nombres, Apellidos = @Apellidos, DNI = @DNI, Correo = @Correo,
        Telefono = @Telefono, Foto = ISNULL(@Foto, Foto), RolID = @RolID, Licencia = @Licencia
    WHERE EmpleadoID = @EmpleadoID;

    SET @Actualizado = 1;
END
GO

-- Desactivar / activar (no se borra: hay historial que lo referencia)
CREATE OR ALTER PROCEDURE SP_Empleado_CambiarEstado
    @EmpleadoID INT,
    @Estado     VARCHAR(10),
    @Cambiado   BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    SET @Cambiado = 0;

    IF @Estado NOT IN ('Activo','Inactivo') THROW 50012, 'Estado de empleado no valido.', 1;
    IF NOT EXISTS (SELECT 1 FROM Empleado WHERE EmpleadoID = @EmpleadoID) RETURN;

    BEGIN TRANSACTION;
        UPDATE Empleado SET Estado = @Estado WHERE EmpleadoID = @EmpleadoID;
        UPDATE Usuario  SET Estado = @Estado WHERE EmpleadoID = @EmpleadoID;
    COMMIT TRANSACTION;

    SET @Cambiado = 1;
END
GO

-- @UsuarioID = 0 indica que el correo o el empleado ya tienen cuenta
CREATE OR ALTER PROCEDURE SP_Usuario_Insertar
    @EmpleadoID INT,
    @Correo     NVARCHAR(120),
    @Clave      VARCHAR(100),
    @UsuarioID  INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @UsuarioID = 0;

    IF EXISTS (SELECT 1 FROM Usuario WHERE Correo = @Correo OR EmpleadoID = @EmpleadoID) RETURN;

    INSERT INTO Usuario (EmpleadoID, Correo, Clave) VALUES (@EmpleadoID, @Correo, @Clave);
    SET @UsuarioID = SCOPE_IDENTITY();
END
GO

-- Solo devuelve cuentas activas (usuario y empleado)
-- 0 UsuarioID, 1 Correo, 2 Clave, 3 EmpleadoID, 4 RolNombre, 5 NombreCompleto
CREATE OR ALTER PROCEDURE SP_Usuario_ObtenerPorCorreo
    @Correo NVARCHAR(120)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.UsuarioID, u.Correo, u.Clave, u.EmpleadoID, r.Nombre AS RolNombre,
           e.Nombres + N' ' + e.Apellidos AS NombreCompleto
    FROM Usuario u
    INNER JOIN Empleado e ON e.EmpleadoID = u.EmpleadoID
    INNER JOIN Rol r      ON r.RolID = e.RolID
    WHERE u.Correo = @Correo AND u.Estado = 'Activo' AND e.Estado = 'Activo';
END
GO

CREATE OR ALTER PROCEDURE SP_Usuario_ActualizarClave
    @UsuarioID INT,
    @Clave     VARCHAR(100),
    @Actualizado BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Usuario SET Clave = @Clave WHERE UsuarioID = @UsuarioID;
    SET @Actualizado = CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END;
END
GO

-- 0 VehiculoID, 1 Placa, 2 Marca, 3 Modelo, 4 Anio, 5 Capacidad,
-- 6 AdaptadoSillaRuedas, 7 TieneRampa, 8 TieneAnclajes, 9 Estado
CREATE OR ALTER PROCEDURE SP_Vehiculo_Listar
    @Estado       VARCHAR(20) = NULL,
    @Buscar       NVARCHAR(50) = NULL,
    @Pagina       INT = 1,
    @TamanoPagina INT = 10
AS
BEGIN
    SET NOCOUNT ON;
    SELECT VehiculoID, Placa, Marca, Modelo, Anio, Capacidad,
           AdaptadoSillaRuedas, TieneRampa, TieneAnclajes, Estado,
           COUNT(*) OVER() AS TotalRegistros
    FROM Vehiculo
    WHERE (@Estado IS NULL OR Estado = @Estado)
      AND (@Buscar IS NULL OR Placa LIKE @Buscar + N'%' OR Marca LIKE N'%' + @Buscar + N'%'
                           OR Modelo LIKE N'%' + @Buscar + N'%')
    ORDER BY Placa
    OFFSET (@Pagina - 1) * @TamanoPagina ROWS FETCH NEXT @TamanoPagina ROWS ONLY;
END
GO

CREATE OR ALTER PROCEDURE SP_Vehiculo_ObtenerPorID
    @VehiculoID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT VehiculoID, Placa, Marca, Modelo, Anio, Capacidad,
           AdaptadoSillaRuedas, TieneRampa, TieneAnclajes, Estado
    FROM Vehiculo WHERE VehiculoID = @VehiculoID;
END
GO

-- @VehiculoID = 0 indica placa repetida
CREATE OR ALTER PROCEDURE SP_Vehiculo_Insertar
    @Placa VARCHAR(10), @Marca NVARCHAR(40), @Modelo NVARCHAR(40),
    @Anio SMALLINT, @Capacidad TINYINT,
    @AdaptadoSillaRuedas BIT, @TieneRampa BIT, @TieneAnclajes BIT,
    @VehiculoID INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @VehiculoID = 0;
    IF EXISTS (SELECT 1 FROM Vehiculo WHERE Placa = @Placa) RETURN;

    INSERT INTO Vehiculo (Placa, Marca, Modelo, Anio, Capacidad, AdaptadoSillaRuedas, TieneRampa, TieneAnclajes)
    VALUES (@Placa, @Marca, @Modelo, @Anio, @Capacidad, @AdaptadoSillaRuedas, @TieneRampa, @TieneAnclajes);
    SET @VehiculoID = SCOPE_IDENTITY();
END
GO

CREATE OR ALTER PROCEDURE SP_Vehiculo_Actualizar
    @VehiculoID INT, @Placa VARCHAR(10), @Marca NVARCHAR(40), @Modelo NVARCHAR(40),
    @Anio SMALLINT, @Capacidad TINYINT,
    @AdaptadoSillaRuedas BIT, @TieneRampa BIT, @TieneAnclajes BIT,
    @Actualizado BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Actualizado = 0;
    IF NOT EXISTS (SELECT 1 FROM Vehiculo WHERE VehiculoID = @VehiculoID) RETURN;
    IF EXISTS (SELECT 1 FROM Vehiculo WHERE Placa = @Placa AND VehiculoID <> @VehiculoID)
        THROW 50020, 'La placa ya pertenece a otro vehiculo.', 1;

    UPDATE Vehiculo
    SET Placa = @Placa, Marca = @Marca, Modelo = @Modelo, Anio = @Anio, Capacidad = @Capacidad,
        AdaptadoSillaRuedas = @AdaptadoSillaRuedas, TieneRampa = @TieneRampa, TieneAnclajes = @TieneAnclajes
    WHERE VehiculoID = @VehiculoID;
    SET @Actualizado = 1;
END
GO

CREATE OR ALTER PROCEDURE SP_Vehiculo_CambiarEstado
    @VehiculoID INT,
    @Estado     VARCHAR(20),
    @Cambiado   BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Cambiado = 0;
    IF @Estado NOT IN ('Disponible','En servicio','En mantenimiento','Inactivo')
        THROW 50021, 'Estado de vehiculo no valido.', 1;

    UPDATE Vehiculo SET Estado = @Estado WHERE VehiculoID = @VehiculoID;
    SET @Cambiado = CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END;
END
GO

-- BLOQUEO DE ASIGNACIONES: SOLO CONDUCTORES HABILITADOS
CREATE OR ALTER PROCEDURE SP_Conductor_Disponibles
    @Fecha       DATE,
    @Hora        TIME(0),
    @DuracionMin SMALLINT = 120,
    @ExcluirReservaID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Inicio DATETIME = CAST(@Fecha AS DATETIME) + CAST(@Hora AS DATETIME);
    DECLARE @Fin    DATETIME = DATEADD(MINUTE, @DuracionMin, @Inicio);

    SELECT e.EmpleadoID, e.Nombres, e.Apellidos, e.DNI, e.Correo, e.Telefono,
           ISNULL(e.Foto, N'') AS Foto, e.RolID, r.Nombre AS RolNombre,
           ISNULL(e.Licencia, '') AS Licencia, e.Estado
    FROM Empleado e
    INNER JOIN Rol r ON r.RolID = e.RolID
    WHERE r.Nombre = N'Conductor' AND e.Estado = 'Activo'
      AND EXISTS (SELECT 1 FROM V_ConductorHabilitado h WHERE h.EmpleadoID = e.EmpleadoID)   -- PERFIL COMPLETO Y LICENCIA VIGENTE
      AND NOT EXISTS (
          SELECT 1 FROM Reserva x
          WHERE x.ConductorID = e.EmpleadoID
            AND x.Estado IN ('Asignada','En curso')
            AND (@ExcluirReservaID IS NULL OR x.ReservaID <> @ExcluirReservaID)
            AND x.FechaHoraInicio < @Fin AND @Inicio < x.FechaHoraFin)
    ORDER BY e.Apellidos, e.Nombres;
END
GO

CREATE OR ALTER PROCEDURE SP_Vehiculo_Disponibles
    @Fecha          DATE,
    @Hora           TIME(0),
    @DuracionMin    SMALLINT = 120,
    @RequiereSilla  BIT = 0,     -- adaptado + anclajes
    @RequiereRampa  BIT = 0,
    @Pasajeros      TINYINT = 1, -- pasajero + acompanantes
    @ExcluirReservaID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Inicio DATETIME = CAST(@Fecha AS DATETIME) + CAST(@Hora AS DATETIME);
    DECLARE @Fin    DATETIME = DATEADD(MINUTE, @DuracionMin, @Inicio);

    SELECT v.VehiculoID, v.Placa, v.Marca, v.Modelo, v.Anio, v.Capacidad,
           v.AdaptadoSillaRuedas, v.TieneRampa, v.TieneAnclajes, v.Estado
    FROM Vehiculo v
    WHERE v.Estado IN ('Disponible','En servicio')
      AND v.Capacidad >= @Pasajeros
      AND (@RequiereSilla = 0 OR (v.AdaptadoSillaRuedas = 1 AND v.TieneAnclajes = 1))
      AND (@RequiereRampa = 0 OR v.TieneRampa = 1)
      AND NOT EXISTS (
          SELECT 1 FROM Reserva x
          WHERE x.VehiculoID = v.VehiculoID
            AND x.Estado IN ('Asignada','En curso')
            AND (@ExcluirReservaID IS NULL OR x.ReservaID <> @ExcluirReservaID)
            AND x.FechaHoraInicio < @Fin AND @Inicio < x.FechaHoraFin)
    ORDER BY v.Placa;
END
GO

-- Se crea primero vacio y luego se completa
IF OBJECT_ID('dbo.SP_Reserva_Insertar','P') IS NULL
    EXEC('CREATE PROCEDURE dbo.SP_Reserva_Insertar AS RETURN');
GO

-- 3) PROCEDIMIENTOS: "FECHA NO ANTERIOR A HOY" SEGUN LIMA (antes usaban GETDATE() = UTC)
ALTER PROCEDURE dbo.SP_Reserva_Insertar
    @PasajeroNombre        NVARCHAR(120),
    @PasajeroTelefono      VARCHAR(15),
    @CanalSolicitud        VARCHAR(20),
    @TipoServicio          NVARCHAR(40),
    @FechaServicio         DATE,
    @HoraServicio          TIME(0),
    @DuracionEstimadaMin   SMALLINT = 120,
    @Origen                NVARCHAR(200),
    @Destino               NVARCHAR(200),
    @TipoApoyo             NVARCHAR(60) = NULL,
    @UsaSillaRuedas        BIT = 0,
    @UsaMuletas            BIT = 0,
    @UsaAndador            BIT = 0,
    @RequiereRampa         BIT = 0,
    @RequiereAyudaAbordaje BIT = 0,
    @CantAcompanantes      TINYINT = 0,
    @Observaciones         NVARCHAR(300) = NULL,
    @UsuarioID             INT,
    @ReservaID             INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    SET @ReservaID = 0;

    DECLARE @AsesorID INT = (SELECT EmpleadoID FROM Usuario WHERE UsuarioID = @UsuarioID AND Estado = 'Activo');
    IF @AsesorID IS NULL THROW 50030, 'El usuario que registra la reserva no existe o esta inactivo.', 1;
    IF @FechaServicio < CAST(CAST(SYSDATETIMEOFFSET() AT TIME ZONE 'SA Pacific Standard Time' AS DATETIME2(0)) AS DATE)
        THROW 50031, 'La fecha del servicio no puede ser anterior a hoy.', 1;

    BEGIN TRANSACTION;
        INSERT INTO Reserva (PasajeroNombre, PasajeroTelefono, CanalSolicitud, TipoServicio,
            FechaServicio, HoraServicio, DuracionEstimadaMin, Origen, Destino, TipoApoyo,
            UsaSillaRuedas, UsaMuletas, UsaAndador, RequiereRampa, RequiereAyudaAbordaje,
            CantAcompanantes, Observaciones, AsesorID)
        VALUES (@PasajeroNombre, @PasajeroTelefono, @CanalSolicitud, @TipoServicio,
            @FechaServicio, @HoraServicio, @DuracionEstimadaMin, @Origen, @Destino, @TipoApoyo,
            @UsaSillaRuedas, @UsaMuletas, @UsaAndador, @RequiereRampa, @RequiereAyudaAbordaje,
            @CantAcompanantes, @Observaciones, @AsesorID);

        SET @ReservaID = SCOPE_IDENTITY();

        INSERT INTO HistorialReserva (ReservaID, EstadoAnterior, EstadoNuevo, UsuarioID, Observacion)
        VALUES (@ReservaID, NULL, 'Pendiente', @UsuarioID, N'Reserva registrada');
    COMMIT TRANSACTION;
END
GO

-- Columnas de listado (para el repositorio):
-- 0 ReservaID, 1 PasajeroNombre, 2 PasajeroTelefono, 3 CanalSolicitud, 4 TipoServicio,
-- 5 FechaServicio, 6 HoraServicio, 7 Origen, 8 Destino, 9 Estado,
-- 10 ConductorID, 11 ConductorNombre, 12 VehiculoID, 13 VehiculoPlaca,
-- 14 AsesorNombre, 15 TotalRegistros
CREATE OR ALTER PROCEDURE SP_Reserva_Listar
    @Estado       VARCHAR(20) = NULL,
    @Fecha        DATE = NULL,
    @Buscar       NVARCHAR(100) = NULL,
    @ConductorID  INT = NULL,
    @Pagina       INT = 1,
    @TamanoPagina INT = 10
AS
BEGIN
    SET NOCOUNT ON;
    SELECT r.ReservaID, r.PasajeroNombre, r.PasajeroTelefono, r.CanalSolicitud, r.TipoServicio,
           r.FechaServicio, r.HoraServicio, r.Origen, r.Destino, r.Estado,
           ISNULL(r.ConductorID, 0) AS ConductorID,
           ISNULL(c.Nombres + N' ' + c.Apellidos, N'') AS ConductorNombre,
           ISNULL(r.VehiculoID, 0) AS VehiculoID,
           ISNULL(v.Placa, '') AS VehiculoPlaca,
           a.Nombres + N' ' + a.Apellidos AS AsesorNombre,
           COUNT(*) OVER() AS TotalRegistros
    FROM Reserva r
    INNER JOIN Empleado a ON a.EmpleadoID = r.AsesorID
    LEFT JOIN  Empleado c ON c.EmpleadoID = r.ConductorID
    LEFT JOIN  Vehiculo v ON v.VehiculoID = r.VehiculoID
    WHERE (@Estado IS NULL OR r.Estado = @Estado)
      AND (@Fecha IS NULL OR r.FechaServicio = @Fecha)
      AND (@ConductorID IS NULL OR r.ConductorID = @ConductorID)
      AND (@Buscar IS NULL OR r.PasajeroNombre LIKE N'%' + @Buscar + N'%'
                           OR r.PasajeroTelefono LIKE @Buscar + N'%')
    ORDER BY r.FechaServicio DESC, r.HoraServicio DESC
    OFFSET (@Pagina - 1) * @TamanoPagina ROWS FETCH NEXT @TamanoPagina ROWS ONLY;
END
GO

CREATE OR ALTER PROCEDURE SP_Reserva_ObtenerPorID
    @ReservaID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT r.ReservaID, r.PasajeroNombre, r.PasajeroTelefono, r.CanalSolicitud, r.TipoServicio,
           r.FechaServicio, r.HoraServicio, r.DuracionEstimadaMin, r.Origen, r.Destino,
           ISNULL(r.TipoApoyo, N'') AS TipoApoyo,
           r.UsaSillaRuedas, r.UsaMuletas, r.UsaAndador, r.RequiereRampa, r.RequiereAyudaAbordaje,
           r.CantAcompanantes, ISNULL(r.Observaciones, N'') AS Observaciones,
           r.AsesorID, a.Nombres + N' ' + a.Apellidos AS AsesorNombre,
           ISNULL(r.ConductorID, 0) AS ConductorID,
           ISNULL(c.Nombres + N' ' + c.Apellidos, N'') AS ConductorNombre,
           ISNULL(r.VehiculoID, 0) AS VehiculoID,
           ISNULL(v.Placa, '') AS VehiculoPlaca,
           r.Estado, r.FechaRegistro
    FROM Reserva r
    INNER JOIN Empleado a ON a.EmpleadoID = r.AsesorID
    LEFT JOIN  Empleado c ON c.EmpleadoID = r.ConductorID
    LEFT JOIN  Vehiculo v ON v.VehiculoID = r.VehiculoID
    WHERE r.ReservaID = @ReservaID;
END
GO

-- Se crea primero vacio y luego se completa
IF OBJECT_ID('dbo.SP_Reserva_Actualizar','P') IS NULL
    EXEC('CREATE PROCEDURE dbo.SP_Reserva_Actualizar AS RETURN');
GO

-- Solo se pueden modificar reservas Pendientes
ALTER PROCEDURE dbo.SP_Reserva_Actualizar
    @ReservaID             INT,
    @PasajeroNombre        NVARCHAR(120),
    @PasajeroTelefono      VARCHAR(15),
    @CanalSolicitud        VARCHAR(20),
    @TipoServicio          NVARCHAR(40),
    @FechaServicio         DATE,
    @HoraServicio          TIME(0),
    @DuracionEstimadaMin   SMALLINT = 120,
    @Origen                NVARCHAR(200),
    @Destino               NVARCHAR(200),
    @TipoApoyo             NVARCHAR(60) = NULL,
    @UsaSillaRuedas        BIT = 0,
    @UsaMuletas            BIT = 0,
    @UsaAndador            BIT = 0,
    @RequiereRampa         BIT = 0,
    @RequiereAyudaAbordaje BIT = 0,
    @CantAcompanantes      TINYINT = 0,
    @Observaciones         NVARCHAR(300) = NULL,
    @Actualizado           BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Actualizado = 0;

    IF NOT EXISTS (SELECT 1 FROM Reserva WHERE ReservaID = @ReservaID) RETURN;
    IF NOT EXISTS (SELECT 1 FROM Reserva WHERE ReservaID = @ReservaID AND Estado = 'Pendiente')
        THROW 50032, 'Solo se pueden modificar reservas en estado Pendiente.', 1;
    IF @FechaServicio < CAST(CAST(SYSDATETIMEOFFSET() AT TIME ZONE 'SA Pacific Standard Time' AS DATETIME2(0)) AS DATE)
        THROW 50031, 'La fecha del servicio no puede ser anterior a hoy.', 1;

    UPDATE Reserva
    SET PasajeroNombre = @PasajeroNombre, PasajeroTelefono = @PasajeroTelefono,
        CanalSolicitud = @CanalSolicitud, TipoServicio = @TipoServicio,
        FechaServicio = @FechaServicio, HoraServicio = @HoraServicio,
        DuracionEstimadaMin = @DuracionEstimadaMin, Origen = @Origen, Destino = @Destino,
        TipoApoyo = @TipoApoyo, UsaSillaRuedas = @UsaSillaRuedas, UsaMuletas = @UsaMuletas,
        UsaAndador = @UsaAndador, RequiereRampa = @RequiereRampa,
        RequiereAyudaAbordaje = @RequiereAyudaAbordaje, CantAcompanantes = @CantAcompanantes,
        Observaciones = @Observaciones
    WHERE ReservaID = @ReservaID;

    SET @Actualizado = 1;
END
GO

-- Asigna conductor y vehiculo (Confirmada -> Asignada). Tambien permite reasignar
-- una reserva ya Asignada. Valida accesibilidad, capacidad y choques de horario.
CREATE OR ALTER PROCEDURE SP_Reserva_Asignar
    @ReservaID   INT,
    @ConductorID INT,
    @VehiculoID  INT,
    @UsuarioID   INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @EstadoActual VARCHAR(20), @Inicio DATETIME, @Fin DATETIME,
            @Silla BIT, @Rampa BIT, @Pasajeros INT;

    BEGIN TRANSACTION;

    SELECT @EstadoActual = Estado, @Inicio = FechaHoraInicio, @Fin = FechaHoraFin,
           @Silla = UsaSillaRuedas, @Rampa = RequiereRampa, @Pasajeros = 1 + CantAcompanantes
    FROM Reserva WITH (UPDLOCK, HOLDLOCK)
    WHERE ReservaID = @ReservaID;

    IF @EstadoActual IS NULL THROW 50040, 'La reserva no existe.', 1;
    IF @EstadoActual NOT IN ('Confirmada','Asignada')
        THROW 50041, 'Solo se puede asignar una reserva Confirmada o Asignada.', 1;

    IF NOT EXISTS (SELECT 1 FROM Empleado e INNER JOIN Rol r ON r.RolID = e.RolID
                   WHERE e.EmpleadoID = @ConductorID AND e.Estado = 'Activo' AND r.Nombre = N'Conductor')
        THROW 50042, 'El conductor no existe, esta inactivo o no tiene rol Conductor.', 1;

    IF NOT EXISTS (SELECT 1 FROM V_ConductorHabilitado WHERE EmpleadoID = @ConductorID)
        THROW 50049, 'El conductor debe completar su perfil (foto, idiomas, preferencias, contacto de emergencia) y tener la licencia vigente antes de recibir servicios.', 1;

    IF NOT EXISTS (SELECT 1 FROM Vehiculo WHERE VehiculoID = @VehiculoID AND Estado IN ('Disponible','En servicio'))
        THROW 50043, 'El vehiculo no existe o esta en mantenimiento/inactivo.', 1;

    IF EXISTS (SELECT 1 FROM Vehiculo WHERE VehiculoID = @VehiculoID AND Capacidad < @Pasajeros)
        THROW 50044, 'El vehiculo no tiene capacidad para el pasajero y sus acompanantes.', 1;

    IF @Silla = 1 AND EXISTS (SELECT 1 FROM Vehiculo WHERE VehiculoID = @VehiculoID
                              AND (AdaptadoSillaRuedas = 0 OR TieneAnclajes = 0))
        THROW 50045, 'El pasajero usa silla de ruedas: el vehiculo debe estar adaptado y tener anclajes.', 1;

    IF @Rampa = 1 AND EXISTS (SELECT 1 FROM Vehiculo WHERE VehiculoID = @VehiculoID AND TieneRampa = 0)
        THROW 50046, 'La reserva requiere rampa y el vehiculo no la tiene.', 1;

    IF EXISTS (SELECT 1 FROM Reserva WITH (UPDLOCK, HOLDLOCK)
               WHERE ConductorID = @ConductorID AND ReservaID <> @ReservaID
                 AND Estado IN ('Asignada','En curso')
                 AND FechaHoraInicio < @Fin AND @Inicio < FechaHoraFin)
        THROW 50047, 'El conductor ya tiene otro servicio que se cruza con este horario.', 1;

    IF EXISTS (SELECT 1 FROM Reserva WITH (UPDLOCK, HOLDLOCK)
               WHERE VehiculoID = @VehiculoID AND ReservaID <> @ReservaID
                 AND Estado IN ('Asignada','En curso')
                 AND FechaHoraInicio < @Fin AND @Inicio < FechaHoraFin)
        THROW 50048, 'El vehiculo ya tiene otro servicio que se cruza con este horario.', 1;

    UPDATE Reserva
    SET ConductorID = @ConductorID, VehiculoID = @VehiculoID, Estado = 'Asignada'
    WHERE ReservaID = @ReservaID;

    INSERT INTO HistorialReserva (ReservaID, EstadoAnterior, EstadoNuevo, UsuarioID, Observacion)
    VALUES (@ReservaID, @EstadoActual, 'Asignada', @UsuarioID,
            N'Conductor ID ' + CAST(@ConductorID AS NVARCHAR(10)) + N' y vehiculo ID '
            + CAST(@VehiculoID AS NVARCHAR(10)));

    COMMIT TRANSACTION;
END
GO

-- Cambios de estado permitidos:
--   Pendiente -> Confirmada | Cancelada
--   Confirmada -> Cancelada            (Confirmada -> Asignada se hace con SP_Reserva_Asignar)
--   Asignada  -> En curso | Cancelada
--   En curso  -> Finalizada
-- Efectos: En curso => vehiculo "En servicio"; Finalizada => vehiculo "Disponible"
CREATE OR ALTER PROCEDURE SP_Reserva_CambiarEstado
    @ReservaID   INT,
    @NuevoEstado VARCHAR(20),
    @UsuarioID   INT,
    @Observacion NVARCHAR(250) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @EstadoActual VARCHAR(20), @VehiculoID INT;

    BEGIN TRANSACTION;

    SELECT @EstadoActual = Estado, @VehiculoID = VehiculoID
    FROM Reserva WITH (UPDLOCK) WHERE ReservaID = @ReservaID;

    IF @EstadoActual IS NULL THROW 50050, 'La reserva no existe.', 1;

    IF NOT ( (@EstadoActual = 'Pendiente'  AND @NuevoEstado IN ('Confirmada','Cancelada'))
          OR (@EstadoActual = 'Confirmada' AND @NuevoEstado = 'Cancelada')
          OR (@EstadoActual = 'Asignada'   AND @NuevoEstado IN ('En curso','Cancelada'))
          OR (@EstadoActual = 'En curso'   AND @NuevoEstado = 'Finalizada') )
        THROW 50051, 'Cambio de estado no permitido para la reserva.', 1;

    UPDATE Reserva SET Estado = @NuevoEstado WHERE ReservaID = @ReservaID;

    IF @NuevoEstado = 'En curso'
        UPDATE Vehiculo SET Estado = 'En servicio' WHERE VehiculoID = @VehiculoID;
    ELSE IF @NuevoEstado = 'Finalizada'
        UPDATE Vehiculo SET Estado = 'Disponible'
        WHERE VehiculoID = @VehiculoID AND Estado = 'En servicio';

    INSERT INTO HistorialReserva (ReservaID, EstadoAnterior, EstadoNuevo, UsuarioID, Observacion)
    VALUES (@ReservaID, @EstadoActual, @NuevoEstado, @UsuarioID, @Observacion);

    COMMIT TRANSACTION;
END
GO

-- 0 HistorialID, 1 ReservaID, 2 EstadoAnterior, 3 EstadoNuevo, 4 UsuarioNombre, 5 FechaCambio, 6 Observacion
CREATE OR ALTER PROCEDURE SP_Historial_ListarPorReserva
    @ReservaID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT h.HistorialID, h.ReservaID, ISNULL(h.EstadoAnterior, '') AS EstadoAnterior, h.EstadoNuevo,
           e.Nombres + N' ' + e.Apellidos AS UsuarioNombre, h.FechaCambio,
           ISNULL(h.Observacion, N'') AS Observacion
    FROM HistorialReserva h
    INNER JOIN Usuario u  ON u.UsuarioID = h.UsuarioID
    INNER JOIN Empleado e ON e.EmpleadoID = u.EmpleadoID
    WHERE h.ReservaID = @ReservaID
    ORDER BY h.FechaCambio, h.HistorialID;
END
GO

-- Contadores para los paneles (si @ConductorID tiene valor, solo sus servicios)
CREATE OR ALTER PROCEDURE SP_Panel_Resumen
    @ConductorID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Estado, COUNT(*) AS Total
    FROM Reserva
    WHERE @ConductorID IS NULL OR ConductorID = @ConductorID
    GROUP BY Estado;
END
GO

CREATE OR ALTER PROCEDURE SP_ChatWeb_Crear @ChatID CHAR(32), @Nombre NVARCHAR(60)
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM ChatWeb WHERE ChatID = @ChatID)
        INSERT INTO ChatWeb (ChatID, Nombre) VALUES (@ChatID, @Nombre);
END;
GO

CREATE OR ALTER PROCEDURE SP_ChatWeb_Mensaje @ChatID CHAR(32), @Autor NVARCHAR(100), @EsAsesor BIT, @Texto NVARCHAR(300)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO ChatWebMensaje (ChatID, Autor, EsAsesor, Texto) VALUES (@ChatID, @Autor, @EsAsesor, @Texto);
END;
GO

CREATE OR ALTER PROCEDURE SP_ChatWeb_Cerrar @ChatID CHAR(32)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE ChatWeb SET Cerrado = 1, FechaCierre = dbo.FN_HoraLima() WHERE ChatID = @ChatID AND Cerrado = 0;
END;
GO

CREATE OR ALTER PROCEDURE SP_ChatWeb_Listar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP 200 c.ChatID, c.Nombre, c.FechaInicio, c.FechaCierre, c.Cerrado,
           (SELECT COUNT(*) FROM ChatWebMensaje m WHERE m.ChatID = c.ChatID) AS Mensajes
    FROM ChatWeb c
    ORDER BY c.FechaInicio DESC;
END;
GO

CREATE OR ALTER PROCEDURE SP_ChatWeb_Mensajes @ChatID CHAR(32)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Autor, EsAsesor, Texto, Fecha FROM ChatWebMensaje WHERE ChatID = @ChatID ORDER BY MensajeID;
END;
GO

CREATE OR ALTER PROCEDURE SP_Perfil_Obtener @EmpleadoID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT p.EmpleadoID, p.Idiomas, p.Preferencias, p.EmergenciaNombre, p.EmergenciaTelefono, p.LicenciaVence,
           CAST(CASE WHEN p.FotoTipo IS NULL THEN 0 ELSE 1 END AS BIT) AS TieneFoto,
           p.Completo,
           CAST(CASE WHEN EXISTS (SELECT 1 FROM V_ConductorHabilitado h WHERE h.EmpleadoID = p.EmpleadoID) THEN 1 ELSE 0 END AS BIT) AS Habilitado
    FROM PerfilConductor p
    WHERE p.EmpleadoID = @EmpleadoID;
END
GO

CREATE OR ALTER PROCEDURE SP_Perfil_Guardar
    @EmpleadoID INT, @Idiomas NVARCHAR(200), @Preferencias NVARCHAR(300),
    @EmergenciaNombre NVARCHAR(100), @EmergenciaTelefono VARCHAR(15), @LicenciaVence DATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM PerfilConductor WHERE EmpleadoID = @EmpleadoID)
        UPDATE PerfilConductor
        SET Idiomas = @Idiomas, Preferencias = @Preferencias, EmergenciaNombre = @EmergenciaNombre,
            EmergenciaTelefono = @EmergenciaTelefono, LicenciaVence = @LicenciaVence, Actualizado = dbo.FN_HoraLima()
        WHERE EmpleadoID = @EmpleadoID;
    ELSE
        INSERT INTO PerfilConductor (EmpleadoID, Idiomas, Preferencias, EmergenciaNombre, EmergenciaTelefono, LicenciaVence)
        VALUES (@EmpleadoID, @Idiomas, @Preferencias, @EmergenciaNombre, @EmergenciaTelefono, @LicenciaVence);
END
GO

CREATE OR ALTER PROCEDURE SP_Perfil_GuardarFoto @EmpleadoID INT, @Foto VARBINARY(MAX), @FotoTipo VARCHAR(30)
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM PerfilConductor WHERE EmpleadoID = @EmpleadoID)
        UPDATE PerfilConductor SET Foto = @Foto, FotoTipo = @FotoTipo, Actualizado = dbo.FN_HoraLima() WHERE EmpleadoID = @EmpleadoID;
    ELSE
        INSERT INTO PerfilConductor (EmpleadoID, Foto, FotoTipo) VALUES (@EmpleadoID, @Foto, @FotoTipo);
END
GO

CREATE OR ALTER PROCEDURE SP_Perfil_Foto @EmpleadoID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Foto, FotoTipo FROM PerfilConductor WHERE EmpleadoID = @EmpleadoID AND Foto IS NOT NULL;
END
GO

-- Se crea primero vacio y luego se completa
IF OBJECT_ID('dbo.SP_Reserva_ConfirmarPasajero','P') IS NULL
    EXEC('CREATE PROCEDURE dbo.SP_Reserva_ConfirmarPasajero AS RETURN');
GO

-- Requiere Fase2_ReservaWeb.sql y Fase7_HoraLima.sql
ALTER PROCEDURE dbo.SP_Reserva_ConfirmarPasajero
    @ReservaID INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    DECLARE @Nota NVARCHAR(250) = N'Confirmado por el pasajero';
    DECLARE @Estado VARCHAR(20), @Inicio DATETIME2(0), @Filas INT = 0;
    DECLARE @UsuarioID INT = (SELECT UsuarioID FROM Usuario WHERE Correo = N'web@monkyasiste.pe');

    BEGIN TRANSACTION;
    SELECT @Estado = Estado, @Inicio = FechaHoraInicio
    FROM Reserva WITH (UPDLOCK, HOLDLOCK) WHERE ReservaID = @ReservaID;

    -- SOLO UNA VEZ POR CADA CAMBIO: SI SE REASIGNA DESPUES, PUEDE VOLVER A CONFIRMAR
    IF @Estado IN ('Confirmada','Asignada') AND @Inicio > CAST(SYSDATETIMEOFFSET() AT TIME ZONE 'SA Pacific Standard Time' AS DATETIME2(0)) AND @UsuarioID IS NOT NULL
       AND ISNULL((SELECT TOP 1 Observacion FROM HistorialReserva
                   WHERE ReservaID = @ReservaID ORDER BY HistorialID DESC), N'') <> @Nota
    BEGIN
        INSERT INTO HistorialReserva (ReservaID, EstadoAnterior, EstadoNuevo, UsuarioID, Observacion)
        VALUES (@ReservaID, @Estado, @Estado, @UsuarioID, @Nota);
        SET @Filas = 1;
    END
    COMMIT TRANSACTION;
    SELECT @Filas;
END
GO

/* ======================= 4. DATOS INICIALES ======================= */
INSERT INTO Rol (Nombre, Descripcion) VALUES
 (N'Administrador', N'Administra el personal y los vehiculos, y revisa toda la operacion'),
 (N'Asesor',        N'Registra las reservas y asigna conductor y vehiculo'),
 (N'Conductor',     N'Realiza los servicios que le asignan');
GO

-- Personal (datos inventados). Licencia del conductor = Q + su DNI
INSERT INTO Empleado (Nombres, Apellidos, DNI, Correo, Telefono, RolID, Licencia) VALUES
 (N'Carla', N'Mendoza Torres', '45871236', N'admin@monkyasiste.pe',     '987214536', 1, NULL),
 (N'Luis',  N'Paredes Salas',  '43298715', N'asesor@monkyasiste.pe',    '956381742', 2, NULL),
 (N'Andy',  N'Bohorquez',      '72615384', N'bohorquez@monkyasiste.pe', '964527183', 3, 'Q72615384'),
 (N'Diego', N'Rojas',          '74830291', N'rojas@monkyasiste.pe',     '991835264', 3, 'Q74830291'),
 -- Cuenta interna del sistema: figura como asesor de las reservas hechas desde la web
 (N'Reserva', N'Web',          '00000000', N'web@monkyasiste.pe',       '900000000', 2, NULL);
GO

-- Clave de las cuentas del personal: Monky2026*  (se guarda encriptada con BCrypt)
INSERT INTO Usuario (EmpleadoID, Correo, Clave)
SELECT EmpleadoID, Correo,
       CASE WHEN Correo = N'web@monkyasiste.pe'
            THEN '$2a$11$l0TjWFhwuCdF3Pw7dFpJ2ebMJdMBUjg.9NFmBAuW5xPhLKRcHnCyi'
            ELSE '$2b$11$xdECwRK5UMoVxE6mpyiCM.RybXAE1o0oQl.2vWzLVsPXwhH4Tploe' END
FROM Empleado ORDER BY EmpleadoID;
GO

-- Perfil de los conductores (con una foto generica que cada uno puede cambiar)
INSERT INTO PerfilConductor (EmpleadoID, Idiomas, Preferencias, EmergenciaNombre, EmergenciaTelefono, LicenciaVence, Foto, FotoTipo)
SELECT EmpleadoID, N'Español', N'Traslados con silla de ruedas', N'Familiar de contacto', '987654321',
       DATEADD(YEAR, 3, CAST(dbo.FN_HoraLima() AS DATE)),
       0x89504E470D0A1A0A0000000D49484452000000400000004008000000008F022E020000008B4944415478DAEDD5490E80300C4351DFFF785CE8B34242944A495D4441C9DE6FD1C1D1668E0A28E01B000EC0316300E7190020242898EF0A8AE67B82C2F98EF0100061E1AF00C4853AC4759FB2FF1BFD3EF01BC9EF44BF9527EC85DA8DE6359A2FF1E5BD008956552A7F2328976F0525F38D301D80A4A074FE224C06202DCC05202FAC05C08050C00AC00EA42C01D3FA980CA50000000049454E44AE426082, 'image/png'
FROM Empleado WHERE RolID = 3;
GO

INSERT INTO Vehiculo (Placa, Marca, Modelo, Anio, Capacidad, AdaptadoSillaRuedas, TieneRampa, TieneAnclajes, Estado) VALUES
 ('ABC-123', N'Hyundai', N'H1 Adaptada',  2022, 5, 1, 1, 1, 'Disponible'),
 ('DEF-456', N'Toyota',  N'Hiace Rampa',  2021, 8, 1, 1, 1, 'Disponible'),
 ('GHI-789', N'Kia',     N'Rio Sedan',    2020, 4, 0, 0, 0, 'Disponible'),
 ('JKL-012', N'Toyota',  N'Hiace Taller', 2019, 8, 1, 1, 1, 'En mantenimiento');
GO

PRINT 'Listo';
GO
