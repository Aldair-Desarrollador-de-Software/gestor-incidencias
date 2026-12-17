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

## Cómo se ve

Sitio web con los datos de demostración (repositorio en memoria):

![Tablero con totales y búsqueda](docs/capturas/tablero.png)

![Lista de incidencias con acciones por estado](docs/capturas/lista-incidencias.png)

![Formulario para registrar una incidencia](docs/capturas/registrar-incidencia.png)

## Cómo compilarlo y ejecutarlo

Requisito en todos los sistemas: el [SDK de .NET 8](https://dotnet.microsoft.com/download/dotnet/8.0)
(comprueba la instalación con `dotnet --version`). Sin configuración adicional la API usa un
repositorio **en memoria** con datos de demostración, así que funciona sin instalar SQL Server.

Los comandos son los mismos en todos los sistemas; cambia solo la instalación del SDK y la forma de abrir el navegador.

```bash
dotnet build GestorIncidencias.sln --configuration Release   # compilar (ver nota sobre la app de escritorio)
dotnet test tests/GestorIncidencias.Pruebas                  # pruebas
dotnet run --project src/GestorIncidencias.Api --urls http://localhost:5080
```

Después abre <http://localhost:5080>.

> La aplicación de escritorio (Windows Forms) solo se abre en Windows. En Linux y macOS la solución
> completa puede fallar al compilar ese proyecto; en esos sistemas compila solo lo que necesitas:
> `dotnet build src/GestorIncidencias.Api` y `dotnet build tests/GestorIncidencias.Pruebas`.

### Linux (Ubuntu / Debian)

1. Instala el SDK:

   ```bash
   sudo apt update
   sudo apt install -y dotnet-sdk-8.0
   ```

   En otras distribuciones usa el script oficial (no requiere permisos de administrador):

   ```bash
   curl -sSL https://dot.net/v1/dotnet-install.sh | bash -s -- --channel 8.0
   export PATH="$HOME/.dotnet:$PATH"
   ```

2. Clona el repositorio y entra a la carpeta:

   ```bash
   git clone https://github.com/Aldair-Desarrollador-de-Software/gestor-incidencias.git
   cd gestor-incidencias
   ```

3. Compila, prueba y ejecuta:

   ```bash
   dotnet build src/GestorIncidencias.Api --configuration Release
   dotnet test tests/GestorIncidencias.Pruebas
   dotnet run --project src/GestorIncidencias.Api --urls http://localhost:5080
   ```

4. Abre <http://localhost:5080> en el navegador. Para detener la API, pulsa `Ctrl + C`.

### Windows

**Opción A: ejecutar la aplicación ya compilada (sin instalar nada)**

1. En GitHub entra a **Actions**, abre la última ejecución en verde de *Integración continua* y baja a **Artifacts**.
2. Descarga `api` y `escritorio-windows`; son archivos `.zip`. Descomprime cada uno en su propia carpeta.
3. Abre una terminal (PowerShell) en la carpeta de `api` y ejecuta:

   ```powershell
   dotnet GestorIncidencias.Api.dll --urls http://localhost:5080
   ```

   Este paso necesita el [Runtime de ASP.NET Core 8](https://dotnet.microsoft.com/download/dotnet/8.0).
4. Con la API en marcha, abre `GestorIncidencias.Escritorio.exe` en la carpeta de `escritorio-windows`.
   Se conecta por omisión a `http://localhost:5080`.

**Opción B: compilar desde el código**

1. Instala el SDK de .NET 8 (puedes usar `winget`):

   ```powershell
   winget install Microsoft.DotNet.SDK.8
   ```

   Cierra y vuelve a abrir la terminal para que reconozca `dotnet`.
2. Clona el repositorio (o descarga el ZIP desde GitHub y descomprímelo):

   ```powershell
   git clone https://github.com/Aldair-Desarrollador-de-Software/gestor-incidencias.git
   cd gestor-incidencias
   ```

3. Compila la solución completa, incluida la aplicación de escritorio:

   ```powershell
   dotnet build GestorIncidencias.sln --configuration Release
   dotnet test tests/GestorIncidencias.Pruebas
   ```

4. Abre **dos** terminales en la carpeta del proyecto. En la primera inicia la API:

   ```powershell
   dotnet run --project src/GestorIncidencias.Api --urls http://localhost:5080
   ```

   En la segunda abre la aplicación de escritorio:

   ```powershell
   dotnet run --project src/GestorIncidencias.Escritorio
   # o apuntando a otra API:
   dotnet run --project src/GestorIncidencias.Escritorio -- http://servidor:5080
   ```

5. El sitio web está en <http://localhost:5080>.

### macOS

1. Instala el SDK de .NET 8. Con [Homebrew](https://brew.sh):

   ```bash
   brew install --cask dotnet-sdk
   ```

   Si prefieres no usar Homebrew, descarga el instalador `.pkg` de
   <https://dotnet.microsoft.com/download/dotnet/8.0>. Comprueba con `dotnet --version`.
   Si Homebrew instala una versión más nueva que la 8, instala la 8 desde el instalador oficial,
   porque el proyecto apunta a `net8.0`.

2. Clona el repositorio y entra a la carpeta:

   ```bash
   git clone https://github.com/Aldair-Desarrollador-de-Software/gestor-incidencias.git
   cd gestor-incidencias
   ```

3. Compila solo la API y las pruebas (la app de escritorio no se abre en macOS):

   ```bash
   dotnet build src/GestorIncidencias.Api --configuration Release
   dotnet test tests/GestorIncidencias.Pruebas
   ```

4. Ejecuta la API y abre el sitio:

   ```bash
   dotnet run --project src/GestorIncidencias.Api --urls http://localhost:5080
   open http://localhost:5080
   ```

5. Para detener la API, pulsa `Control + C` en la terminal.

### En la nube con GitHub Codespaces (sin instalar nada)

1. En el repositorio pulsa **Code → Codespaces → Create codespace on main**.
2. En la terminal del Codespace instala .NET si hace falta y ejecuta la API:

   ```bash
   curl -sSL https://dot.net/v1/dotnet-install.sh | bash -s -- --channel 8.0
   export PATH="$HOME/.dotnet:$PATH"
   dotnet run --project src/GestorIncidencias.Api --urls http://localhost:5080
   ```

3. Abre la pestaña **Ports** y haz clic en el globo junto al puerto indicado (5080). Se abre el sitio en una pestaña nueva.
4. Al terminar, detén el Codespace en <https://github.com/codespaces> (menú **…** → **Stop codespace**) para no gastar horas del plan gratuito.

![Codespace con la API en ejecución](docs/capturas/codespaces.png)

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
