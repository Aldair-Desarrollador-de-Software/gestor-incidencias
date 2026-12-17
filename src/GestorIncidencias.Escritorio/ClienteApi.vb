Imports System.Net.Http
Imports System.Text
Imports System.Text.Json
Imports System.Text.Json.Serialization
Imports GestorIncidencias.Nucleo.Modelos

''' <summary>Cliente HTTP tipado para la API de incidencias.</summary>
Public Class ClienteApi
    Implements IDisposable

    Private ReadOnly _http As HttpClient
    Private ReadOnly _opcionesJson As JsonSerializerOptions

    Public Sub New(direccionBase As Uri)
        If direccionBase Is Nothing Then Throw New ArgumentNullException(NameOf(direccionBase))

        _http = New HttpClient() With {
            .BaseAddress = direccionBase,
            .Timeout = TimeSpan.FromSeconds(30)
        }
        _opcionesJson = New JsonSerializerOptions(JsonSerializerDefaults.Web)
        _opcionesJson.Converters.Add(New JsonStringEnumConverter())
    End Sub

    Public Async Function ObtenerIncidenciasAsync(estado As EstadoIncidencia?, texto As String) As Task(Of List(Of Incidencia))
        Dim parametros As New List(Of String)()
        If estado.HasValue Then
            parametros.Add("estado=" & estado.Value.ToString())
        End If
        If Not String.IsNullOrWhiteSpace(texto) Then
            parametros.Add("texto=" & Uri.EscapeDataString(texto.Trim()))
        End If

        Dim ruta As String = "api/incidencias"
        If parametros.Count > 0 Then
            ruta &= "?" & String.Join("&", parametros)
        End If

        Dim respuesta As HttpResponseMessage = Await _http.GetAsync(ruta)
        Await AsegurarExitoAsync(respuesta)
        Dim contenido As String = Await respuesta.Content.ReadAsStringAsync()
        Dim lista As List(Of Incidencia) = JsonSerializer.Deserialize(Of List(Of Incidencia))(contenido, _opcionesJson)
        Return If(lista, New List(Of Incidencia)())
    End Function

    Public Async Function ObtenerResumenAsync() As Task(Of ResumenIncidencias)
        Dim respuesta As HttpResponseMessage = Await _http.GetAsync("api/incidencias/resumen")
        Await AsegurarExitoAsync(respuesta)
        Dim contenido As String = Await respuesta.Content.ReadAsStringAsync()
        Return JsonSerializer.Deserialize(Of ResumenIncidencias)(contenido, _opcionesJson)
    End Function

    Public Async Function CrearAsync(solicitud As SolicitudNuevaIncidencia) As Task(Of Incidencia)
        Dim respuesta As HttpResponseMessage = Await _http.PostAsync("api/incidencias", CrearContenido(solicitud))
        Await AsegurarExitoAsync(respuesta)
        Dim contenido As String = Await respuesta.Content.ReadAsStringAsync()
        Return JsonSerializer.Deserialize(Of Incidencia)(contenido, _opcionesJson)
    End Function

    Public Async Function CambiarEstadoAsync(id As Integer, estado As EstadoIncidencia) As Task
        Dim solicitud As New SolicitudCambioEstado() With {.Estado = estado}
        Dim respuesta As HttpResponseMessage = Await _http.PutAsync($"api/incidencias/{id}/estado", CrearContenido(solicitud))
        Await AsegurarExitoAsync(respuesta)
    End Function

    Public Async Function AsignarAsync(id As Integer, responsable As String) As Task
        Dim solicitud As New SolicitudAsignacion() With {.Responsable = responsable}
        Dim respuesta As HttpResponseMessage = Await _http.PutAsync($"api/incidencias/{id}/asignacion", CrearContenido(solicitud))
        Await AsegurarExitoAsync(respuesta)
    End Function

    Public Async Function EliminarAsync(id As Integer) As Task
        Dim respuesta As HttpResponseMessage = Await _http.DeleteAsync($"api/incidencias/{id}")
        Await AsegurarExitoAsync(respuesta)
    End Function

    Public Async Function ExportarCsvAsync() As Task(Of Byte())
        Dim respuesta As HttpResponseMessage = Await _http.GetAsync("api/incidencias/exportar/csv")
        Await AsegurarExitoAsync(respuesta)
        Return Await respuesta.Content.ReadAsByteArrayAsync()
    End Function

    Private Function CrearContenido(valor As Object) As StringContent
        Dim json As String = JsonSerializer.Serialize(valor, valor.GetType(), _opcionesJson)
        Return New StringContent(json, Encoding.UTF8, "application/json")
    End Function

    ''' <summary>Lanza una excepción con el detalle que informa la API (formato ProblemDetails).</summary>
    Private Shared Async Function AsegurarExitoAsync(respuesta As HttpResponseMessage) As Task
        If respuesta.IsSuccessStatusCode Then Return

        Dim contenido As String = Await respuesta.Content.ReadAsStringAsync()
        Dim mensaje As String = $"La API respondió {CInt(respuesta.StatusCode)} {respuesta.ReasonPhrase}."

        Try
            Using documento As JsonDocument = JsonDocument.Parse(contenido)
                Dim detalle As JsonElement = Nothing
                If documento.RootElement.ValueKind = JsonValueKind.Object AndAlso
                   documento.RootElement.TryGetProperty("detail", detalle) AndAlso
                   detalle.ValueKind = JsonValueKind.String Then
                    mensaje = detalle.GetString()
                End If
            End Using
        Catch ex As JsonException
            ' La respuesta no tenía formato ProblemDetails; se conserva el mensaje genérico.
        End Try

        Throw New InvalidOperationException(mensaje)
    End Function

    Public Sub Dispose() Implements IDisposable.Dispose
        _http.Dispose()
    End Sub

End Class
