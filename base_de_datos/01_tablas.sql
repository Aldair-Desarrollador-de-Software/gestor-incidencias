/* ============================================================
   Gestor de incidencias - Paso 1: base de datos y tablas
   Requiere SQL Server 2016 SP1 o superior (CREATE OR ALTER).
   Es idempotente: se puede ejecutar varias veces sin perder datos.
   ============================================================ */

IF DB_ID(N'GestorIncidencias') IS NULL
    CREATE DATABASE GestorIncidencias;
GO

USE GestorIncidencias;
GO

IF OBJECT_ID(N'dbo.Incidencias', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Incidencias
    (
        Id                  INT IDENTITY(1, 1) NOT NULL,
        Titulo              NVARCHAR(120)  NOT NULL,
        Descripcion         NVARCHAR(2000) NOT NULL,
        Prioridad           TINYINT        NOT NULL,   -- 1 Baja, 2 Media, 3 Alta, 4 Crítica
        Estado              TINYINT        NOT NULL
                            CONSTRAINT DF_Incidencias_Estado DEFAULT (1), -- 1 Abierta, 2 EnProgreso, 3 Resuelta, 4 Cerrada
        Solicitante         NVARCHAR(80)   NOT NULL,
        Responsable         NVARCHAR(80)   NULL,
        FechaCreacion       DATETIME2(0)   NOT NULL,
        FechaActualizacion  DATETIME2(0)   NOT NULL,
        FechaResolucion     DATETIME2(0)   NULL,
        CONSTRAINT PK_Incidencias PRIMARY KEY CLUSTERED (Id),
        CONSTRAINT CK_Incidencias_Prioridad CHECK (Prioridad BETWEEN 1 AND 4),
        CONSTRAINT CK_Incidencias_Estado    CHECK (Estado BETWEEN 1 AND 4)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = N'IX_Incidencias_Estado_Prioridad'
                 AND object_id = OBJECT_ID(N'dbo.Incidencias'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_Incidencias_Estado_Prioridad
        ON dbo.Incidencias (Estado, Prioridad)
        INCLUDE (FechaCreacion, Responsable);
END
GO

/* Bitácora de cambios de estado, alimentada por un disparador. */
IF OBJECT_ID(N'dbo.HistorialIncidencias', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.HistorialIncidencias
    (
        Id              BIGINT IDENTITY(1, 1) NOT NULL,
        IncidenciaId    INT          NOT NULL,
        EstadoAnterior  TINYINT      NOT NULL,
        EstadoNuevo     TINYINT      NOT NULL,
        FechaCambio     DATETIME2(0) NOT NULL,
        CONSTRAINT PK_HistorialIncidencias PRIMARY KEY CLUSTERED (Id),
        CONSTRAINT FK_HistorialIncidencias_Incidencias
            FOREIGN KEY (IncidenciaId) REFERENCES dbo.Incidencias (Id) ON DELETE CASCADE
    );

    CREATE NONCLUSTERED INDEX IX_HistorialIncidencias_IncidenciaId
        ON dbo.HistorialIncidencias (IncidenciaId, FechaCambio);
END
GO

CREATE OR ALTER TRIGGER dbo.trg_Incidencias_Historial
ON dbo.Incidencias
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.HistorialIncidencias (IncidenciaId, EstadoAnterior, EstadoNuevo, FechaCambio)
    SELECT nuevo.Id, anterior.Estado, nuevo.Estado, SYSUTCDATETIME()
    FROM inserted AS nuevo
    INNER JOIN deleted AS anterior ON anterior.Id = nuevo.Id
    WHERE anterior.Estado <> nuevo.Estado;
END
GO
