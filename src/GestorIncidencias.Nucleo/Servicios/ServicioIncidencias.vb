Imports GestorIncidencias.Nucleo.Excepciones
Imports GestorIncidencias.Nucleo.Interfaces
Imports GestorIncidencias.Nucleo.Modelos

Namespace Servicios

    ''' <summary>Reglas de negocio de las incidencias. No depende de la forma de persistir.</summary>
    Public Class ServicioIncidencias

        Public Const LongitudMaximaTitulo As Integer = 120
        Public Const LongitudMaximaDescripcion As Integer = 2000
        Public Const LongitudMaximaPersona As Integer = 80

        Private ReadOnly _repositorio As IRepositorioIncidencias
        Private ReadOnly _obtenerAhora As Func(Of DateTime)

        Public Sub New(repositorio As IRepositorioIncidencias)
            Me.New(repositorio, Function() DateTime.UtcNow)
        End Sub

        ''' <param name="obtenerAhora">Reloj inyectable para poder probar reglas que dependen del tiempo.</param>
        Public Sub New(repositorio As IRepositorioIncidencias, obtenerAhora As Func(Of DateTime))
            If repositorio Is Nothing Then Throw New ArgumentNullException(NameOf(repositorio))
            If obtenerAhora Is Nothing Then Throw New ArgumentNullException(NameOf(obtenerAhora))
            _repositorio = repositorio
            _obtenerAhora = obtenerAhora
        End Sub

        Public Function Listar(filtro As FiltroIncidencias) As IReadOnlyList(Of Incidencia)
            Return _repositorio.ObtenerTodas(filtro)
        End Function

        Public Function ObtenerPorId(id As Integer) As Incidencia
            Dim encontrada As Incidencia = _repositorio.ObtenerPorId(id)
            If encontrada Is Nothing Then
                Throw New ExcepcionNoEncontrado($"No existe la incidencia con id {id}.")
            End If
            Return encontrada
        End Function

        Public Function Crear(solicitud As SolicitudNuevaIncidencia) As Incidencia
            If solicitud Is Nothing Then
                Throw New ExcepcionValidacion("La solicitud es obligatoria.")
            End If

            Dim titulo As String = NormalizarTextoObligatorio(solicitud.Titulo, "titulo", LongitudMaximaTitulo)
            Dim descripcion As String = NormalizarTextoObligatorio(solicitud.Descripcion, "descripcion", LongitudMaximaDescripcion)
            Dim solicitante As String = NormalizarTextoObligatorio(solicitud.Solicitante, "solicitante", LongitudMaximaPersona)

            If Not [Enum].IsDefined(GetType(NivelPrioridad), solicitud.Prioridad) Then
                Throw New ExcepcionValidacion("La prioridad indicada no es válida.")
            End If

            Dim ahora As DateTime = _obtenerAhora()
            Dim nueva As New Incidencia() With {
                .Titulo = titulo,
                .Descripcion = descripcion,
                .Prioridad = solicitud.Prioridad,
                .Solicitante = solicitante,
                .Estado = EstadoIncidencia.Abierta,
                .FechaCreacion = ahora,
                .FechaActualizacion = ahora
            }
            Return _repositorio.Crear(nueva)
        End Function

        Public Function Asignar(id As Integer, responsable As String) As Incidencia
            Dim nombre As String = NormalizarTextoObligatorio(responsable, "responsable", LongitudMaximaPersona)
            Dim elemento As Incidencia = ObtenerPorId(id)

            If elemento.Estado = EstadoIncidencia.Cerrada Then
                Throw New ExcepcionReglaNegocio("No se puede asignar una incidencia cerrada.")
            End If

            elemento.Responsable = nombre
            elemento.FechaActualizacion = _obtenerAhora()
            Guardar(elemento)
            Return elemento
        End Function

        Public Function CambiarEstado(id As Integer, nuevoEstado As EstadoIncidencia) As Incidencia
            If Not [Enum].IsDefined(GetType(EstadoIncidencia), nuevoEstado) Then
                Throw New ExcepcionValidacion("El estado indicado no es válido.")
            End If

            Dim elemento As Incidencia = ObtenerPorId(id)

            If Not TransicionPermitida(elemento.Estado, nuevoEstado) Then
                Throw New ExcepcionReglaNegocio($"No se puede pasar de {elemento.Estado} a {nuevoEstado}.")
            End If

            If nuevoEstado = EstadoIncidencia.EnProgreso AndAlso String.IsNullOrWhiteSpace(elemento.Responsable) Then
                Throw New ExcepcionReglaNegocio("Debe asignar un responsable antes de iniciar el trabajo.")
            End If

            Dim ahora As DateTime = _obtenerAhora()
            elemento.Estado = nuevoEstado
            elemento.FechaActualizacion = ahora

            If nuevoEstado = EstadoIncidencia.Resuelta Then
                elemento.FechaResolucion = ahora
            ElseIf nuevoEstado = EstadoIncidencia.Abierta OrElse nuevoEstado = EstadoIncidencia.EnProgreso Then
                elemento.FechaResolucion = Nothing
            End If

            Guardar(elemento)
            Return elemento
        End Function

        Public Sub Eliminar(id As Integer)
            Dim elemento As Incidencia = ObtenerPorId(id)
            If elemento.Estado = EstadoIncidencia.EnProgreso Then
                Throw New ExcepcionReglaNegocio("No se puede eliminar una incidencia que está en progreso.")
            End If
            If Not _repositorio.Eliminar(id) Then
                Throw New ExcepcionNoEncontrado($"No existe la incidencia con id {id}.")
            End If
        End Sub

        Public Function ObtenerResumen() As ResumenIncidencias
            Dim todas As IReadOnlyList(Of Incidencia) = _repositorio.ObtenerTodas(Nothing)
            Dim ahora As DateTime = _obtenerAhora()

            Dim promedioHoras As Double = 0
            Dim conResolucion As List(Of Incidencia) = todas.Where(Function(i) i.FechaResolucion.HasValue).ToList()
            If conResolucion.Count > 0 Then
                promedioHoras = conResolucion.Average(Function(i) (i.FechaResolucion.Value - i.FechaCreacion).TotalHours)
            End If

            Return New ResumenIncidencias() With {
                .Total = todas.Count,
                .Abiertas = todas.Where(Function(i) i.Estado = EstadoIncidencia.Abierta).Count(),
                .EnProgreso = todas.Where(Function(i) i.Estado = EstadoIncidencia.EnProgreso).Count(),
                .Resueltas = todas.Where(Function(i) i.Estado = EstadoIncidencia.Resuelta).Count(),
                .Cerradas = todas.Where(Function(i) i.Estado = EstadoIncidencia.Cerrada).Count(),
                .Vencidas = todas.Where(Function(i) PoliticaNivelServicio.EstaVencida(i, ahora)).Count(),
                .PromedioHorasResolucion = Math.Round(promedioHoras, 2)
            }
        End Function

        ''' <summary>
        ''' Flujo permitido: Abierta → EnProgreso → Resuelta → Cerrada.
        ''' Se puede devolver EnProgreso a Abierta y reabrir una Resuelta. Cerrada es definitiva.
        ''' </summary>
        Public Shared Function TransicionPermitida(actual As EstadoIncidencia, nuevo As EstadoIncidencia) As Boolean
            Select Case actual
                Case EstadoIncidencia.Abierta
                    Return nuevo = EstadoIncidencia.EnProgreso
                Case EstadoIncidencia.EnProgreso
                    Return nuevo = EstadoIncidencia.Resuelta OrElse nuevo = EstadoIncidencia.Abierta
                Case EstadoIncidencia.Resuelta
                    Return nuevo = EstadoIncidencia.Cerrada OrElse nuevo = EstadoIncidencia.EnProgreso
                Case Else
                    Return False
            End Select
        End Function

        Private Sub Guardar(elemento As Incidencia)
            If Not _repositorio.Actualizar(elemento) Then
                Throw New ExcepcionNoEncontrado($"No existe la incidencia con id {elemento.Id}.")
            End If
        End Sub

        Private Shared Function NormalizarTextoObligatorio(valor As String, nombreCampo As String, longitudMaxima As Integer) As String
            Dim limpio As String = If(valor, String.Empty).Trim()
            If limpio.Length = 0 Then
                Throw New ExcepcionValidacion($"El campo '{nombreCampo}' es obligatorio.")
            End If
            If limpio.Length > longitudMaxima Then
                Throw New ExcepcionValidacion($"El campo '{nombreCampo}' no puede exceder {longitudMaxima} caracteres.")
            End If
            Return limpio
        End Function

    End Class

End Namespace
