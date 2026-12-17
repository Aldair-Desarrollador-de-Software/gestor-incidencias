Imports GestorIncidencias.Api.Controladores
Imports GestorIncidencias.Api.Filtros
Imports GestorIncidencias.Nucleo.Excepciones
Imports GestorIncidencias.Nucleo.Modelos
Imports GestorIncidencias.Nucleo.Repositorios
Imports GestorIncidencias.Nucleo.Servicios
Imports Microsoft.AspNetCore.Http
Imports Microsoft.AspNetCore.Mvc
Imports Microsoft.AspNetCore.Mvc.Abstractions
Imports Microsoft.AspNetCore.Mvc.Filters
Imports Microsoft.AspNetCore.Routing
Imports Xunit

Public Class PruebasApi

    Private Shared Function CrearControlador() As IncidenciasController
        Dim servicio As New ServicioIncidencias(New RepositorioIncidenciasMemoria(True))
        Return New IncidenciasController(servicio)
    End Function

    Private Shared Function CrearContextoDeExcepcion(excepcion As Exception) As ExceptionContext
        Dim contextoAccion As New ActionContext(New DefaultHttpContext(), New RouteData(), New ActionDescriptor())
        Return New ExceptionContext(contextoAccion, New List(Of IFilterMetadata)()) With {.Exception = excepcion}
    End Function

    <Fact>
    Public Sub Listar_devuelve_200_con_las_incidencias()
        Dim controlador As IncidenciasController = CrearControlador()

        Dim resultado As IActionResult = controlador.Listar(Nothing, Nothing, Nothing, Nothing)

        Dim ok As OkObjectResult = Assert.IsType(Of OkObjectResult)(resultado)
        Dim lista As IReadOnlyList(Of Incidencia) = Assert.IsAssignableFrom(Of IReadOnlyList(Of Incidencia))(ok.Value)
        Assert.True(lista.Count > 0)
    End Sub

    <Fact>
    Public Sub Crear_devuelve_201_con_la_ubicacion_del_recurso()
        Dim controlador As IncidenciasController = CrearControlador()
        Dim solicitud As New SolicitudNuevaIncidencia() With {
            .Titulo = "Nueva",
            .Descripcion = "Detalle",
            .Prioridad = NivelPrioridad.Media,
            .Solicitante = "Prueba"
        }

        Dim resultado As IActionResult = controlador.Crear(solicitud)

        Dim creado As CreatedResult = Assert.IsType(Of CreatedResult)(resultado)
        Assert.StartsWith("/api/incidencias/", creado.Location)
    End Sub

    <Fact>
    Public Sub Exportar_csv_devuelve_un_archivo_de_texto()
        Dim controlador As IncidenciasController = CrearControlador()

        Dim resultado As IActionResult = controlador.ExportarCsv()

        Dim archivo As FileContentResult = Assert.IsType(Of FileContentResult)(resultado)
        Assert.StartsWith("text/csv", archivo.ContentType)
        Assert.Equal("incidencias.csv", archivo.FileDownloadName)
    End Sub

    <Fact>
    Public Sub El_filtro_convierte_validacion_en_400()
        Dim contexto As ExceptionContext = CrearContextoDeExcepcion(New ExcepcionValidacion("dato incorrecto"))
        Dim filtro As New FiltroExcepciones()

        filtro.OnException(contexto)

        Dim resultado As ObjectResult = Assert.IsType(Of ObjectResult)(contexto.Result)
        Assert.Equal(400, resultado.StatusCode)
        Assert.True(contexto.ExceptionHandled)
    End Sub

    <Fact>
    Public Sub El_filtro_convierte_no_encontrado_en_404()
        Dim contexto As ExceptionContext = CrearContextoDeExcepcion(New ExcepcionNoEncontrado("no existe"))
        Dim filtro As New FiltroExcepciones()

        filtro.OnException(contexto)

        Dim resultado As ObjectResult = Assert.IsType(Of ObjectResult)(contexto.Result)
        Assert.Equal(404, resultado.StatusCode)
    End Sub

    <Fact>
    Public Sub El_filtro_convierte_regla_de_negocio_en_409()
        Dim contexto As ExceptionContext = CrearContextoDeExcepcion(New ExcepcionReglaNegocio("no permitido"))
        Dim filtro As New FiltroExcepciones()

        filtro.OnException(contexto)

        Dim resultado As ObjectResult = Assert.IsType(Of ObjectResult)(contexto.Result)
        Assert.Equal(409, resultado.StatusCode)
    End Sub

    <Fact>
    Public Sub El_filtro_no_oculta_excepciones_inesperadas()
        Dim contexto As ExceptionContext = CrearContextoDeExcepcion(New InvalidOperationException("fallo interno"))
        Dim filtro As New FiltroExcepciones()

        filtro.OnException(contexto)

        Assert.Null(contexto.Result)
        Assert.False(contexto.ExceptionHandled)
    End Sub

End Class
