# Gestor de incidencias

![Integración continua](../../actions/workflows/integracion-continua.yml/badge.svg)

Mesa de ayuda interna para registrar, asignar y dar seguimiento a incidencias de soporte.
Es una solución completa en **VB.NET / .NET 8** con API REST, sitio web, aplicación de escritorio,
base de datos en **SQL Server**, pruebas automatizadas e integración continua en GitHub Actions.

Todo el código (clases, métodos, variables, tablas y procedimientos) está nombrado en español.

## Qué incluye

| Pieza | Carpeta | Tecnología |
|---|---|---|
| Lógica de negocio y acceso a datos | `src/GestorIncidencias.Nucleo` | VB.NET, ADO.NET, procedimientos almacenados |
| API REST + sitio web | `src/GestorIncidencias.Api` | ASP.NET Core, HTML, CSS, JavaScript |
| Aplicación de escritorio | `src/GestorIncidencias.Escritorio` | Windows Forms, consume la API con `HttpClient` |
| Base de datos | `base_de_datos` | T-SQL: tablas, índices, vistas, procedimientos, disparador |
| Pruebas | `tests/GestorIncidencias.Pruebas` | xUnit |
| CI/CD | `.github/workflows` | GitHub Actions (Linux y Windows) |

### Funcionalidad

- Alta de incidencias con validación (longitudes, prioridad, campos obligatorios).
- Flujo de estados con reglas de negocio: `Abierta → EnProgreso → Resuelta → Cerrada`.
  No se puede iniciar el trabajo sin responsable, ni reabrir una incidencia cerrada,
  ni eliminar una que está en progreso.
- Tiempos objetivo (SLA) por prioridad: Crítica 4 h, Alta 8 h, Media 24 h, Baja 72 h; se marcan las vencidas.
- Tablero con totales, vencidas y promedio de horas de resolución.
- Búsqueda por texto, estado, prioridad y responsable.
- Exportación a CSV (con protección contra inyección de fórmulas en Excel).
- Bitácora de cambios de estado en SQL Server mediante un disparador.
- Errores de la API en formato estándar `ProblemDetails` (400, 404, 409).

## Cómo compilarlo y ejecutarlo

Requisito: [SDK de .NET 8](https://dotnet.microsoft.com/download/dotnet/8.0).

```bash
dotnet build GestorIncidencias.sln --configuration Release
dotnet test tests/GestorIncidencias.Pruebas
dotnet run --project src/GestorIncidencias.Api
```

Abra <http://localhost:5080>. Sin configuración adicional la API usa un repositorio **en memoria**
con datos de demostración, así que funciona sin instalar SQL Server.

La aplicación de escritorio solo se ejecuta en Windows (en Linux/macOS se puede compilar, no abrir):

```powershell
dotnet run --project src/GestorIncidencias.Escritorio
# o apuntando a otra API:
dotnet run --project src/GestorIncidencias.Escritorio -- http://servidor:5080
```

### Usar SQL Server

1. Ejecute en orden los scripts de `base_de_datos` (SSMS, Azure Data Studio o `sqlcmd`):
   `01_tablas.sql`, `02_vistas.sql`, `03_procedimientos.sql` y, opcionalmente, `04_datos_demostracion.sql`.
2. Indique la cadena de conexión (de preferencia por variable de entorno, no en el repositorio):

   ```bash
   export ConnectionStrings__GestorIncidencias="Server=localhost;Database=GestorIncidencias;User Id=sa;Password=<su-contraseña>;TrustServerCertificate=True"
   dotnet run --project src/GestorIncidencias.Api
   ```

   En Windows con autenticación integrada:
   `Server=.;Database=GestorIncidencias;Integrated Security=True;TrustServerCertificate=True`.

## API

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/incidencias?estado=&prioridad=&texto=&responsable=` | Lista con filtros opcionales |
| GET | `/api/incidencias/{id}` | Detalle |
| GET | `/api/incidencias/resumen` | Indicadores del tablero |
| GET | `/api/incidencias/exportar/csv` | Descarga en CSV |
| POST | `/api/incidencias` | Crea una incidencia |
| PUT | `/api/incidencias/{id}/estado` | Cambia el estado, p. ej. `{ "estado": "EnProgreso" }` |
| PUT | `/api/incidencias/{id}/asignacion` | Asigna responsable, p. ej. `{ "responsable": "Carlos Ruiz" }` |
| DELETE | `/api/incidencias/{id}` | Elimina |
| GET | `/salud` | Verificación de salud |

Ejemplo:

```bash
curl -X POST http://localhost:5080/api/incidencias \
  -H "Content-Type: application/json" \
  -d '{"titulo":"No imprime","descripcion":"La impresora no responde","prioridad":"Alta","solicitante":"Ana"}'
```

Los valores de `estado` son `Abierta`, `EnProgreso`, `Resuelta`, `Cerrada`; los de `prioridad`,
`Baja`, `Media`, `Alta`, `Critica`.

## Arquitectura

```
Escritorio (WinForms) ──HTTP──┐
Sitio web (JS) ───────HTTP────┼──> API (controladores) ──> ServicioIncidencias ──> IRepositorioIncidencias
                              │                                                      ├─ RepositorioIncidenciasMemoria
                              │                                                      └─ RepositorioIncidenciasSql ──> SQL Server (procedimientos almacenados)
```

- Las reglas de negocio viven en `ServicioIncidencias` y no dependen de la forma de guardar los datos.
- El reloj se inyecta en el servicio, por lo que las reglas de tiempo (SLA, fechas de resolución) se prueban sin esperar.
- Las consultas a SQL Server están parametrizadas y usan procedimientos almacenados (sin concatenar SQL).
- El sitio web construye el DOM con `textContent`, no con `innerHTML`, para evitar XSS.

## Integración continua

El workflow `integracion-continua.yml` se ejecuta en cada *push* y *pull request*:

1. **Linux:** restaura, compila el núcleo y la API, y ejecuta las pruebas xUnit.
2. **Windows:** compila la solución completa (incluida la aplicación de escritorio) y publica
   como artefactos la API y el ejecutable de escritorio.

## Alcance y límites

- No incluye ASP.NET Web Forms (`.aspx`, .NET Framework); la API y el sitio usan ASP.NET Core, la plataforma vigente.
- Las pruebas no se conectan a SQL Server: cubren la lógica, el repositorio en memoria, el CSV y la API.
  Los scripts SQL conviene validarlos en una instancia propia antes de usarlos en producción.
- No incluye autenticación ni autorización; antes de exponerla fuera de una red de confianza hay que agregarlas.
