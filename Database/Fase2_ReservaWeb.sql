-- FASE 2: RESERVAS DESDE LA WEB (se puede ejecutar mas de una vez)
ALTER TABLE Reserva DROP CONSTRAINT CK_Reserva_Canal;
GO
ALTER TABLE Reserva ADD CONSTRAINT CK_Reserva_Canal CHECK (CanalSolicitud IN ('WhatsApp','Chat con asesor','Web'));
GO
-- Usuario tecnico que figura como asesor de las reservas web (nadie conoce su clave)
IF NOT EXISTS (SELECT 1 FROM Usuario WHERE Correo = N'web@monkyasiste.pe')
BEGIN
    INSERT INTO Empleado (Nombres, Apellidos, DNI, Correo, Telefono, RolID)
    SELECT N'Reserva', N'Web', '00000000', N'web@monkyasiste.pe', '000000000', RolID FROM Rol WHERE Nombre = N'Asesor';
    INSERT INTO Usuario (EmpleadoID, Correo, Clave)
    SELECT EmpleadoID, Correo, '$2a$11$l0TjWFhwuCdF3Pw7dFpJ2ebMJdMBUjg.9NFmBAuW5xPhLKRcHnCyi' FROM Empleado WHERE Correo = N'web@monkyasiste.pe';
END
GO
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
    IF @FechaServicio < CAST(DATEADD(HOUR,-5,SYSUTCDATETIME()) AS DATE)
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
    IF @FechaServicio < CAST(DATEADD(HOUR,-5,SYSUTCDATETIME()) AS DATE)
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
