/* ============================================================
   Gestor de incidencias - Paso 3: procedimientos almacenados
   Son los que invoca RepositorioIncidenciasSql.
   ============================================================ */

USE GestorIncidencias;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Incidencias_Listar
    @Estado      TINYINT       = NULL,
    @Prioridad   TINYINT       = NULL,
    @Texto       NVARCHAR(200) = NULL,
    @Responsable NVARCHAR(80)  = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Titulo, Descripcion, Prioridad, Estado, Solicitante, Responsable,
           FechaCreacion, FechaActualizacion, FechaResolucion
    FROM dbo.Incidencias
    WHERE (@Estado IS NULL OR Estado = @Estado)
      AND (@Prioridad IS NULL OR Prioridad = @Prioridad)
      AND (@Responsable IS NULL OR Responsable = @Responsable)
      -- CHARINDEX evita tratar %, _ y [ como comodines, a diferencia de LIKE.
      AND (@Texto IS NULL
           OR CHARINDEX(@Texto, Titulo) > 0
           OR CHARINDEX(@Texto, Descripcion) > 0)
    ORDER BY FechaCreacion DESC, Id DESC
    OPTION (RECOMPILE);
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Incidencias_ObtenerPorId
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Titulo, Descripcion, Prioridad, Estado, Solicitante, Responsable,
           FechaCreacion, FechaActualizacion, FechaResolucion
    FROM dbo.Incidencias
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Incidencias_Crear
    @Titulo             NVARCHAR(120),
    @Descripcion        NVARCHAR(2000),
    @Prioridad          TINYINT,
    @Estado             TINYINT,
    @Solicitante        NVARCHAR(80),
    @Responsable        NVARCHAR(80) = NULL,
    @FechaCreacion      DATETIME2(0),
    @FechaActualizacion DATETIME2(0),
    @FechaResolucion    DATETIME2(0) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Incidencias
        (Titulo, Descripcion, Prioridad, Estado, Solicitante, Responsable,
         FechaCreacion, FechaActualizacion, FechaResolucion)
    VALUES
        (@Titulo, @Descripcion, @Prioridad, @Estado, @Solicitante, @Responsable,
         @FechaCreacion, @FechaActualizacion, @FechaResolucion);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Incidencias_Actualizar
    @Id                 INT,
    @Titulo             NVARCHAR(120),
    @Descripcion        NVARCHAR(2000),
    @Prioridad          TINYINT,
    @Estado             TINYINT,
    @Responsable        NVARCHAR(80) = NULL,
    @FechaActualizacion DATETIME2(0),
    @FechaResolucion    DATETIME2(0) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Incidencias
    SET Titulo = @Titulo,
        Descripcion = @Descripcion,
        Prioridad = @Prioridad,
        Estado = @Estado,
        Responsable = @Responsable,
        FechaActualizacion = @FechaActualizacion,
        FechaResolucion = @FechaResolucion
    WHERE Id = @Id;

    -- Filas afectadas (1 si existía, 0 si no).
    SELECT @@ROWCOUNT AS FilasAfectadas;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Incidencias_Eliminar
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.Incidencias WHERE Id = @Id;

    SELECT @@ROWCOUNT AS FilasAfectadas;
END
GO
