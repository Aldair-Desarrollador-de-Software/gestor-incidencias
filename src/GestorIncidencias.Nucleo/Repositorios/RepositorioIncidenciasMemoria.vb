Imports GestorIncidencias.Nucleo.Interfaces
Imports GestorIncidencias.Nucleo.Modelos

Namespace Repositorios

    ''' <summary>
    ''' Repositorio en memoria, seguro para varios hilos. Útil para demostraciones y pruebas;
    ''' los datos se pierden al detener la aplicación.
    ''' </summary>
    Public Class RepositorioIncidenciasMemoria
        Implements IRepositorioIncidencias

        Private ReadOnly _incidencias As New Dictionary(Of Integer, Incidencia)()
        Private ReadOnly _candado As New Object()
        Private _siguienteId As Integer = 1

        Public Sub New(Optional cargarDatosDemostracion As Boolean = False)
            If cargarDatosDemostracion Then
                CargarDatosDemostracion()
            End If
        End Sub

        Public Function ObtenerTodas(filtro As FiltroIncidencias) As IReadOnlyList(Of Incidencia) Implements IRepositorioIncidencias.ObtenerTodas
            SyncLock _candado
                Dim consulta As IEnumerable(Of Incidencia) = _incidencias.Values

                If filtro IsNot Nothing Then
                    If filtro.Estado.HasValue Then
                        Dim estadoBuscado As EstadoIncidencia = filtro.Estado.Value
                        consulta = consulta.Where(Function(i) i.Estado = estadoBuscado)
                    End If
                    If filtro.Prioridad.HasValue Then
                        Dim prioridadBuscada As NivelPrioridad = filtro.Prioridad.Value
                        consulta = consulta.Where(Function(i) i.Prioridad = prioridadBuscada)
                    End If
                    If Not String.IsNullOrWhiteSpace(filtro.Texto) Then
                        Dim texto As String = filtro.Texto.Trim()
                        consulta = consulta.Where(Function(i) ContieneTexto(i, texto))
                    End If
                    If Not String.IsNullOrWhiteSpace(filtro.Responsable) Then
                        Dim responsable As String = filtro.Responsable.Trim()
                        consulta = consulta.Where(Function(i) String.Equals(i.Responsable, responsable, StringComparison.OrdinalIgnoreCase))
                    End If
                End If

                Dim ordenadas As IOrderedEnumerable(Of Incidencia) =
                    consulta.OrderByDescending(Function(i) i.FechaCreacion).ThenByDescending(Function(i) i.Id)
                Dim copias As New List(Of Incidencia)()
                For Each elemento As Incidencia In ordenadas
                    copias.Add(elemento.Copiar())
                Next
                Return copias
            End SyncLock
        End Function

        Private Shared Function ContieneTexto(elemento As Incidencia, texto As String) As Boolean
            Return elemento.Titulo.IndexOf(texto, StringComparison.OrdinalIgnoreCase) >= 0 OrElse
                   elemento.Descripcion.IndexOf(texto, StringComparison.OrdinalIgnoreCase) >= 0
        End Function

        Public Function ObtenerPorId(id As Integer) As Incidencia Implements IRepositorioIncidencias.ObtenerPorId
            SyncLock _candado
                Dim encontrada As Incidencia = Nothing
                If _incidencias.TryGetValue(id, encontrada) Then
                    Return encontrada.Copiar()
                End If
                Return Nothing
            End SyncLock
        End Function

        Public Function Crear(nueva As Incidencia) As Incidencia Implements IRepositorioIncidencias.Crear
            If nueva Is Nothing Then Throw New ArgumentNullException(NameOf(nueva))
            SyncLock _candado
                Dim guardada As Incidencia = nueva.Copiar()
                guardada.Id = _siguienteId
                _siguienteId += 1
                _incidencias(guardada.Id) = guardada
                Return guardada.Copiar()
            End SyncLock
        End Function

        Public Function Actualizar(elemento As Incidencia) As Boolean Implements IRepositorioIncidencias.Actualizar
            If elemento Is Nothing Then Throw New ArgumentNullException(NameOf(elemento))
            SyncLock _candado
                If Not _incidencias.ContainsKey(elemento.Id) Then
                    Return False
                End If
                _incidencias(elemento.Id) = elemento.Copiar()
                Return True
            End SyncLock
        End Function

        Public Function Eliminar(id As Integer) As Boolean Implements IRepositorioIncidencias.Eliminar
            SyncLock _candado
                Return _incidencias.Remove(id)
            End SyncLock
        End Function

        Private Sub CargarDatosDemostracion()
            Dim ahora As DateTime = DateTime.UtcNow

            Crear(New Incidencia() With {
                .Titulo = "No abre el módulo de facturación",
                .Descripcion = "Al entrar al módulo aparece un error 500 después de iniciar sesión.",
                .Prioridad = NivelPrioridad.Critica,
                .Estado = EstadoIncidencia.EnProgreso,
                .Solicitante = "Laura Méndez",
                .Responsable = "Carlos Ruiz",
                .FechaCreacion = ahora.AddHours(-6),
                .FechaActualizacion = ahora.AddHours(-1)
            })
            Crear(New Incidencia() With {
                .Titulo = "Reporte mensual con totales incorrectos",
                .Descripcion = "La consulta de ventas suma dos veces las devoluciones.",
                .Prioridad = NivelPrioridad.Alta,
                .Estado = EstadoIncidencia.Abierta,
                .Solicitante = "Jorge Salinas",
                .FechaCreacion = ahora.AddHours(-3),
                .FechaActualizacion = ahora.AddHours(-3)
            })
            Crear(New Incidencia() With {
                .Titulo = "Agregar columna de folio en la pantalla de envíos",
                .Descripcion = "Se necesita mostrar el folio de rastreo en la cuadrícula.",
                .Prioridad = NivelPrioridad.Media,
                .Estado = EstadoIncidencia.Abierta,
                .Solicitante = "Ana Torres",
                .FechaCreacion = ahora.AddHours(-20),
                .FechaActualizacion = ahora.AddHours(-20)
            })
            Crear(New Incidencia() With {
                .Titulo = "Actualizar el logotipo en el correo de confirmación",
                .Descripcion = "El correo todavía usa la imagen anterior.",
                .Prioridad = NivelPrioridad.Baja,
                .Estado = EstadoIncidencia.Resuelta,
                .Solicitante = "Marco Díaz",
                .Responsable = "Carlos Ruiz",
                .FechaCreacion = ahora.AddHours(-30),
                .FechaActualizacion = ahora.AddHours(-26),
                .FechaResolucion = ahora.AddHours(-26)
            })
            Crear(New Incidencia() With {
                .Titulo = "Usuario sin acceso al portal de clientes",
                .Descripcion = "Recuperó la contraseña pero el sistema sigue rechazando el acceso.",
                .Prioridad = NivelPrioridad.Alta,
                .Estado = EstadoIncidencia.Cerrada,
                .Solicitante = "Patricia Lara",
                .Responsable = "Sofía Herrera",
                .FechaCreacion = ahora.AddHours(-50),
                .FechaActualizacion = ahora.AddHours(-44),
                .FechaResolucion = ahora.AddHours(-46)
            })
        End Sub

    End Class

End Namespace
