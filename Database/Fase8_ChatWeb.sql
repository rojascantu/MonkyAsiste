-- =====================================================================
-- FASE 8: HISTORIAL DEL CHAT WEB EN LA BASE DE DATOS
-- Ejecutar DESPUES de Fase7_HoraLima.sql (usa dbo.FN_HoraLima()).
-- Se puede ejecutar mas de una vez.
-- =====================================================================
SET NOCOUNT ON;
GO

IF OBJECT_ID('dbo.ChatWeb') IS NULL
CREATE TABLE ChatWeb (
    ChatID      CHAR(32)     NOT NULL CONSTRAINT PK_ChatWeb PRIMARY KEY,
    Nombre      NVARCHAR(60) NOT NULL,
    FechaInicio DATETIME2(0) NOT NULL CONSTRAINT DF_ChatWeb_Inicio DEFAULT dbo.FN_HoraLima(),
    FechaCierre DATETIME2(0) NULL,
    Cerrado     BIT          NOT NULL CONSTRAINT DF_ChatWeb_Cerrado DEFAULT 0
);
GO
IF OBJECT_ID('dbo.ChatWebMensaje') IS NULL
CREATE TABLE ChatWebMensaje (
    MensajeID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ChatWebMensaje PRIMARY KEY,
    ChatID    CHAR(32)      NOT NULL,
    Autor     NVARCHAR(100) NOT NULL,
    EsAsesor  BIT           NOT NULL,
    Texto     NVARCHAR(300) NOT NULL,
    Fecha     DATETIME2(0)  NOT NULL CONSTRAINT DF_ChatWebMensaje_Fecha DEFAULT dbo.FN_HoraLima()
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_ChatWebMensaje_Chat')
    CREATE INDEX IX_ChatWebMensaje_Chat ON ChatWebMensaje (ChatID, MensajeID);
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

-- PRUEBA
SELECT COUNT(*) AS Chats FROM ChatWeb;
