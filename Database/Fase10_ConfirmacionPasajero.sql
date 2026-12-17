-- FASE 10: EL PASAJERO CONFIRMA SU RESERVA DESDE /Consulta (se puede ejecutar mas de una vez)
-- Requiere Fase2_ReservaWeb.sql y Fase7_HoraLima.sql
CREATE OR ALTER PROCEDURE SP_Reserva_ConfirmarPasajero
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
    IF @Estado IN ('Confirmada','Asignada') AND @Inicio > dbo.FN_HoraLima() AND @UsuarioID IS NOT NULL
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
