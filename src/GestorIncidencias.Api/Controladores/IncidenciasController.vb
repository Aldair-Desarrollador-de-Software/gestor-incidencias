Imports System.Text
Imports GestorIncidencias.Nucleo.Modelos
Imports GestorIncidencias.Nucleo.Servicios
Imports Microsoft.AspNetCore.Mvc

Namespace Controladores

    ''' <summary>API REST de incidencias.</summary>
    <ApiController>
    <Route("api/incidencias")>
    Public Class IncidenciasController
        Inherits ControllerBase

        Private ReadOnly _servicio As ServicioIncidencias

        Public Sub New(servicio As ServicioIncidencias)
            _servicio = servicio
        End Sub

        ''' <summary>Lista incidencias. Todos los filtros son opcionales.</summary>
        <HttpGet>
        Public Function Listar(
                <FromQuery> estado As EstadoIncidencia?,
                <FromQuery> prioridad As NivelPrioridad?,
                <FromQuery> texto As String,
                <FromQuery> responsable As String) As IActionResult

            Dim filtro As New FiltroIncidencias() With {
                .Estado = estado,
                .Prioridad = prioridad,
                .Texto = texto,
                .Responsable = responsable
            }
            Return Ok(_servicio.Listar(filtro))
        End Function

        <HttpGet("{id:int}")>
        Public Function ObtenerPorId(id As Integer) As IActionResult
            Return Ok(_servicio.ObtenerPorId(id))
        End Function

        <HttpGet("resumen")>
        Public Function ObtenerResumen() As IActionResult
            Return Ok(_servicio.ObtenerResumen())
        End Function

        <HttpGet("exportar/csv")>
        Public Function ExportarCsv() As IActionResult
            Dim contenido As String = ExportadorCsv.Generar(_servicio.Listar(Nothing))
            ' Se antepone la marca BOM para que Excel reconozca los acentos (UTF-8).
            Dim marca As Byte() = Encoding.UTF8.GetPreamble()
            Dim cuerpo As Byte() = Encoding.UTF8.GetBytes(contenido)
            Dim bytes As Byte() = marca.Concat(cuerpo).ToArray()
            Return File(bytes, "text/csv; charset=utf-8", "incidencias.csv")
        End Function

        <HttpPost>
        Public Function Crear(<FromBody> solicitud As SolicitudNuevaIncidencia) As IActionResult
            Dim creada As Incidencia = _servicio.Crear(solicitud)
            Return Created($"/api/incidencias/{creada.Id}", creada)
        End Function

        <HttpPut("{id:int}/estado")>
        Public Function CambiarEstado(id As Integer, <FromBody> solicitud As SolicitudCambioEstado) As IActionResult
            Return Ok(_servicio.CambiarEstado(id, solicitud.Estado))
        End Function

        <HttpPut("{id:int}/asignacion")>
        Public Function Asignar(id As Integer, <FromBody> solicitud As SolicitudAsignacion) As IActionResult
            Return Ok(_servicio.Asignar(id, solicitud.Responsable))
        End Function

        <HttpDelete("{id:int}")>
        Public Function Eliminar(id As Integer) As IActionResult
            _servicio.Eliminar(id)
            Return NoContent()
        End Function

    End Class

End Namespace
