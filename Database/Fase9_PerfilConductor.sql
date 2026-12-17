-- =====================================================================
-- FASE 9: PERFIL DEL CONDUCTOR
-- Ejecutar DESPUES de Fase7_HoraLima.sql (usa dbo.FN_HoraLima()). Se puede repetir.
-- Un conductor solo aparece como disponible y solo se le puede asignar un servicio
-- si su perfil esta completo (foto, idiomas, preferencias, contacto de emergencia)
-- y la licencia no esta vencida. Los conductores existentes deben completar su perfil.
-- =====================================================================
SET NOCOUNT ON;
GO

IF OBJECT_ID('dbo.PerfilConductor') IS NULL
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

-- CONDUCTORES HABILITADOS: PERFIL COMPLETO Y LICENCIA VIGENTE (HORA DE LIMA)
CREATE OR ALTER VIEW V_ConductorHabilitado
AS
    SELECT EmpleadoID FROM PerfilConductor
    WHERE Completo = 1 AND LicenciaVence >= CAST(dbo.FN_HoraLima() AS DATE);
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

-- PRUEBA: conductores y si estan habilitados
SELECT e.EmpleadoID, e.Nombres, e.Apellidos,
       CASE WHEN h.EmpleadoID IS NULL THEN 'Perfil pendiente' ELSE 'Habilitado' END AS Estado
FROM Empleado e
INNER JOIN Rol r ON r.RolID = e.RolID AND r.Nombre = N'Conductor'
LEFT JOIN V_ConductorHabilitado h ON h.EmpleadoID = e.EmpleadoID;
