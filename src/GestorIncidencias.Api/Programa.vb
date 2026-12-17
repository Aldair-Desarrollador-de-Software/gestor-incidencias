Imports System.Text.Json.Serialization
Imports GestorIncidencias.Api.Filtros
Imports GestorIncidencias.Nucleo.Interfaces
Imports GestorIncidencias.Nucleo.Repositorios
Imports GestorIncidencias.Nucleo.Servicios
Imports Microsoft.AspNetCore.Builder
Imports Microsoft.Extensions.Configuration
Imports Microsoft.Extensions.DependencyInjection

''' <summary>Punto de entrada de la API REST y del sitio estático (carpeta wwwroot).</summary>
Public Module Programa

    Public Sub Main(argumentos As String())
        Dim constructor As WebApplicationBuilder = WebApplication.CreateBuilder(argumentos)

        Dim mvc As IMvcBuilder = constructor.Services.AddControllers(
            Sub(opciones) opciones.Filters.Add(New FiltroExcepciones()))
        mvc.AddJsonOptions(
            Sub(opciones) opciones.JsonSerializerOptions.Converters.Add(New JsonStringEnumConverter()))

        ' Si no hay cadena de conexión se usa el repositorio en memoria con datos de demostración.
        Dim cadenaConexion As String = constructor.Configuration.GetConnectionString("GestorIncidencias")
        If String.IsNullOrWhiteSpace(cadenaConexion) Then
            constructor.Services.AddSingleton(Of IRepositorioIncidencias)(New RepositorioIncidenciasMemoria(True))
        Else
            constructor.Services.AddSingleton(Of IRepositorioIncidencias)(New RepositorioIncidenciasSql(cadenaConexion))
        End If

        constructor.Services.AddSingleton(Of ServicioIncidencias)(
            Function(proveedor) New ServicioIncidencias(proveedor.GetRequiredService(Of IRepositorioIncidencias)()))

        Dim aplicacion As WebApplication = constructor.Build()
        aplicacion.UseDefaultFiles()
        aplicacion.UseStaticFiles()
        aplicacion.MapControllers()
        aplicacion.Run()
    End Sub

End Module
