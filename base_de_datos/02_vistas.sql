/* ============================================================
   Gestor de incidencias - Paso 2: vistas
   ============================================================ */

USE GestorIncidencias;
GO

/* Conteo de incidencias por estado. */
CREATE OR ALTER VIEW dbo.vw_ResumenPorEstado
AS
SELECT
    Estado,
    CASE Estado
        WHEN 1 THEN N'Abierta'
        WHEN 2 THEN N'En progreso'
        WHEN 3 THEN N'Resuelta'
        WHEN 4 THEN N'Cerrada'
    END AS NombreEstado,
    COUNT(*) AS Total
FROM dbo.Incidencias
GROUP BY Estado;
GO

/* Incidencias sin resolver con las horas objetivo (SLA) según su prioridad.
   Debe coincidir con PoliticaNivelServicio.HorasObjetivo de la aplicación. */
CREATE OR ALTER VIEW dbo.vw_IncidenciasPendientesConSla
AS
SELECT
    i.Id,
    i.Titulo,
    i.Prioridad,
    i.Estado,
    i.Responsable,
    i.FechaCreacion,
    sla.HorasObjetivo,
    DATEDIFF(HOUR, i.FechaCreacion, SYSUTCDATETIME()) AS HorasTranscurridas,
    CASE WHEN DATEDIFF(MINUTE, i.FechaCreacion, SYSUTCDATETIME()) > sla.HorasObjetivo * 60
         THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END AS Vencida
FROM dbo.Incidencias AS i
CROSS APPLY (
    SELECT CASE i.Prioridad
               WHEN 4 THEN 4
               WHEN 3 THEN 8
               WHEN 2 THEN 24
               ELSE 72
           END AS HorasObjetivo
) AS sla
WHERE i.Estado IN (1, 2);
GO

/* Carga de trabajo por responsable. */
CREATE OR ALTER VIEW dbo.vw_CargaPorResponsable
AS
SELECT
    Responsable,
    COUNT(*) AS IncidenciasActivas,
    SUM(CASE WHEN Prioridad >= 3 THEN 1 ELSE 0 END) AS AltaOCritica
FROM dbo.Incidencias
WHERE Responsable IS NOT NULL
  AND Estado IN (1, 2)
GROUP BY Responsable;
GO
