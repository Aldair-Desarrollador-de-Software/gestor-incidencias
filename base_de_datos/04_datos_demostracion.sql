/* ============================================================
   Gestor de incidencias - Paso 4 (opcional): datos de demostración
   Solo inserta si la tabla está vacía.
   ============================================================ */

USE GestorIncidencias;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Incidencias)
BEGIN
    DECLARE @ahora DATETIME2(0) = SYSUTCDATETIME();

    INSERT INTO dbo.Incidencias
        (Titulo, Descripcion, Prioridad, Estado, Solicitante, Responsable,
         FechaCreacion, FechaActualizacion, FechaResolucion)
    VALUES
        (N'No abre el módulo de facturación',
         N'Al entrar al módulo aparece un error 500 después de iniciar sesión.',
         4, 2, N'Laura Méndez', N'Carlos Ruiz',
         DATEADD(HOUR, -6, @ahora), DATEADD(HOUR, -1, @ahora), NULL),
        (N'Reporte mensual con totales incorrectos',
         N'La consulta de ventas suma dos veces las devoluciones.',
         3, 1, N'Jorge Salinas', NULL,
         DATEADD(HOUR, -3, @ahora), DATEADD(HOUR, -3, @ahora), NULL),
        (N'Agregar columna de folio en la pantalla de envíos',
         N'Se necesita mostrar el folio de rastreo en la cuadrícula.',
         2, 1, N'Ana Torres', NULL,
         DATEADD(HOUR, -20, @ahora), DATEADD(HOUR, -20, @ahora), NULL),
        (N'Actualizar el logotipo en el correo de confirmación',
         N'El correo todavía usa la imagen anterior.',
         1, 3, N'Marco Díaz', N'Carlos Ruiz',
         DATEADD(HOUR, -30, @ahora), DATEADD(HOUR, -26, @ahora), DATEADD(HOUR, -26, @ahora));
END
GO
