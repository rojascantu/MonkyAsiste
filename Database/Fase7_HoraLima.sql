-- =====================================================================
-- FASE 7: HORA DE LIMA EN LA BASE DE DATOS
-- Azure SQL trabaja en UTC (5 horas adelante de Lima). Este script hace que
-- la fecha de registro, el historial y la validacion "no anterior a hoy"
-- usen la hora de Lima. Se puede ejecutar mas de una vez.
-- Ejecutar en Azure SQL (y en la BD local si se desea) sobre MonkyAsisteBD.
-- =====================================================================
SET NOCOUNT ON;
GO

-- 1) FUNCION: HORA ACTUAL DE LIMA
CREATE OR ALTER FUNCTION dbo.FN_HoraLima()
RETURNS DATETIME2(0)
AS
BEGIN
    RETURN CAST(SYSDATETIMEOFFSET() AT TIME ZONE 'SA Pacific Standard Time' AS DATETIME2(0));
END;
GO

-- 2) VALORES POR DEFECTO DE LAS FECHAS DE REGISTRO
IF EXISTS (SELECT 1 FROM sys.default_constraints WHERE name = 'DF_Empleado_Fecha')
    ALTER TABLE Empleado DROP CONSTRAINT DF_Empleado_Fecha;
ALTER TABLE Empleado ADD CONSTRAINT DF_Empleado_Fecha DEFAULT dbo.FN_HoraLima() FOR FechaRegistro;

IF EXISTS (SELECT 1 FROM sys.default_constraints WHERE name = 'DF_Reserva_FechaReg')
    ALTER TABLE Reserva DROP CONSTRAINT DF_Reserva_FechaReg;
ALTER TABLE Reserva ADD CONSTRAINT DF_Reserva_FechaReg DEFAULT dbo.FN_HoraLima() FOR FechaRegistro;

IF EXISTS (SELECT 1 FROM sys.default_constraints WHERE name = 'DF_Historial_Fecha')
    ALTER TABLE HistorialReserva DROP CONSTRAINT DF_Historial_Fecha;
ALTER TABLE HistorialReserva ADD CONSTRAINT DF_Historial_Fecha DEFAULT dbo.FN_HoraLima() FOR FechaCambio;
GO

-- 3) PROCEDIMIENTOS: "FECHA NO ANTERIOR A HOY" SEGUN LIMA (antes usaban GETDATE() = UTC)
CREATE OR ALTER PROCEDURE SP_Reserva_Insertar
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
    IF @FechaServicio < CAST(dbo.FN_HoraLima() AS DATE)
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

CREATE OR ALTER PROCEDURE SP_Reserva_Actualizar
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
    IF @FechaServicio < CAST(dbo.FN_HoraLima() AS DATE)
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

-- 4) OPCIONAL: CORREGIR REGISTROS YA GUARDADOS EN UTC (restar 5 horas).
--    Ejecutar UNA SOLA VEZ y solo si los datos viejos se crearon en Azure.
-- UPDATE Reserva          SET FechaRegistro = DATEADD(HOUR, -5, FechaRegistro);
-- UPDATE HistorialReserva SET FechaCambio   = DATEADD(HOUR, -5, FechaCambio);
-- UPDATE Empleado         SET FechaRegistro = DATEADD(HOUR, -5, FechaRegistro);

-- PRUEBA: debe mostrar la hora de Lima
SELECT dbo.FN_HoraLima() AS HoraLima, SYSDATETIME() AS HoraServidor;
