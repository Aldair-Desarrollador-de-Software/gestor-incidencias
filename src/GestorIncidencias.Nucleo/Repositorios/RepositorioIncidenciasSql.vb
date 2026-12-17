Imports System.Data
Imports GestorIncidencias.Nucleo.Interfaces
Imports GestorIncidencias.Nucleo.Modelos
Imports Microsoft.Data.SqlClient

Namespace Repositorios

    ''' <summary>
    ''' Persistencia en SQL Server mediante ADO.NET y procedimientos almacenados
    ''' (ver la carpeta base_de_datos). Todas las consultas están parametrizadas.
    ''' </summary>
    Public Class RepositorioIncidenciasSql
        Implements IRepositorioIncidencias

        Private ReadOnly _cadenaConexion As String

        Public Sub New(cadenaConexion As String)
            If String.IsNullOrWhiteSpace(cadenaConexion) Then
                Throw New ArgumentException("La cadena de conexión es obligatoria.", NameOf(cadenaConexion))
            End If
            _cadenaConexion = cadenaConexion
        End Sub

        Public Function ObtenerTodas(filtro As FiltroIncidencias) As IReadOnlyList(Of Incidencia) Implements IRepositorioIncidencias.ObtenerTodas
            Dim estado As Object = Nothing
            Dim prioridad As Object = Nothing
            Dim texto As Object = Nothing
            Dim responsable As Object = Nothing

            If filtro IsNot Nothing Then
                If filtro.Estado.HasValue Then estado = CByte(filtro.Estado.Value)
                If filtro.Prioridad.HasValue Then prioridad = CByte(filtro.Prioridad.Value)
                If Not String.IsNullOrWhiteSpace(filtro.Texto) Then texto = filtro.Texto.Trim()
                If Not String.IsNullOrWhiteSpace(filtro.Responsable) Then responsable = filtro.Responsable.Trim()
            End If

            Using conexion As SqlConnection = AbrirConexion()
                Using comando As New SqlCommand("dbo.usp_Incidencias_Listar", conexion)
                    comando.CommandType = CommandType.StoredProcedure
                    AgregarParametro(comando, "@Estado", SqlDbType.TinyInt, estado)
                    AgregarParametro(comando, "@Prioridad", SqlDbType.TinyInt, prioridad)
                    AgregarParametro(comando, "@Texto", SqlDbType.NVarChar, texto, 200)
                    AgregarParametro(comando, "@Responsable", SqlDbType.NVarChar, responsable, 80)

                    Dim lista As New List(Of Incidencia)()
                    Using lector As SqlDataReader = comando.ExecuteReader()
                        While lector.Read()
                            lista.Add(Mapear(lector))
                        End While
                    End Using
                    Return lista
                End Using
            End Using
        End Function

        Public Function ObtenerPorId(id As Integer) As Incidencia Implements IRepositorioIncidencias.ObtenerPorId
            Using conexion As SqlConnection = AbrirConexion()
                Using comando As New SqlCommand("dbo.usp_Incidencias_ObtenerPorId", conexion)
                    comando.CommandType = CommandType.StoredProcedure
                    AgregarParametro(comando, "@Id", SqlDbType.Int, id)

                    Using lector As SqlDataReader = comando.ExecuteReader()
                        If lector.Read() Then
                            Return Mapear(lector)
                        End If
                        Return Nothing
                    End Using
                End Using
            End Using
        End Function

        Public Function Crear(nueva As Incidencia) As Incidencia Implements IRepositorioIncidencias.Crear
            If nueva Is Nothing Then Throw New ArgumentNullException(NameOf(nueva))

            Using conexion As SqlConnection = AbrirConexion()
                Using comando As New SqlCommand("dbo.usp_Incidencias_Crear", conexion)
                    comando.CommandType = CommandType.StoredProcedure
                    AgregarParametro(comando, "@Titulo", SqlDbType.NVarChar, nueva.Titulo, 120)
                    AgregarParametro(comando, "@Descripcion", SqlDbType.NVarChar, nueva.Descripcion, 2000)
                    AgregarParametro(comando, "@Prioridad", SqlDbType.TinyInt, CByte(nueva.Prioridad))
                    AgregarParametro(comando, "@Estado", SqlDbType.TinyInt, CByte(nueva.Estado))
                    AgregarParametro(comando, "@Solicitante", SqlDbType.NVarChar, nueva.Solicitante, 80)
                    AgregarParametro(comando, "@Responsable", SqlDbType.NVarChar, nueva.Responsable, 80)
                    AgregarParametro(comando, "@FechaCreacion", SqlDbType.DateTime2, nueva.FechaCreacion)
                    AgregarParametro(comando, "@FechaActualizacion", SqlDbType.DateTime2, nueva.FechaActualizacion)
                    AgregarParametro(comando, "@FechaResolucion", SqlDbType.DateTime2, CObj(nueva.FechaResolucion))

                    Dim identificador As Object = comando.ExecuteScalar()
                    Dim creada As Incidencia = nueva.Copiar()
                    creada.Id = Convert.ToInt32(identificador)
                    Return creada
                End Using
            End Using
        End Function

        Public Function Actualizar(elemento As Incidencia) As Boolean Implements IRepositorioIncidencias.Actualizar
            If elemento Is Nothing Then Throw New ArgumentNullException(NameOf(elemento))

            Using conexion As SqlConnection = AbrirConexion()
                Using comando As New SqlCommand("dbo.usp_Incidencias_Actualizar", conexion)
                    comando.CommandType = CommandType.StoredProcedure
                    AgregarParametro(comando, "@Id", SqlDbType.Int, elemento.Id)
                    AgregarParametro(comando, "@Titulo", SqlDbType.NVarChar, elemento.Titulo, 120)
                    AgregarParametro(comando, "@Descripcion", SqlDbType.NVarChar, elemento.Descripcion, 2000)
                    AgregarParametro(comando, "@Prioridad", SqlDbType.TinyInt, CByte(elemento.Prioridad))
                    AgregarParametro(comando, "@Estado", SqlDbType.TinyInt, CByte(elemento.Estado))
                    AgregarParametro(comando, "@Responsable", SqlDbType.NVarChar, elemento.Responsable, 80)
                    AgregarParametro(comando, "@FechaActualizacion", SqlDbType.DateTime2, elemento.FechaActualizacion)
                    AgregarParametro(comando, "@FechaResolucion", SqlDbType.DateTime2, CObj(elemento.FechaResolucion))

                    Return Convert.ToInt32(comando.ExecuteScalar()) > 0
                End Using
            End Using
        End Function

        Public Function Eliminar(id As Integer) As Boolean Implements IRepositorioIncidencias.Eliminar
            Using conexion As SqlConnection = AbrirConexion()
                Using comando As New SqlCommand("dbo.usp_Incidencias_Eliminar", conexion)
                    comando.CommandType = CommandType.StoredProcedure
                    AgregarParametro(comando, "@Id", SqlDbType.Int, id)
                    Return Convert.ToInt32(comando.ExecuteScalar()) > 0
                End Using
            End Using
        End Function

        Private Function AbrirConexion() As SqlConnection
            Dim conexion As New SqlConnection(_cadenaConexion)
            conexion.Open()
            Return conexion
        End Function

        ''' <summary>Agrega un parámetro; un valor Nothing se envía como NULL.</summary>
        Private Shared Sub AgregarParametro(comando As SqlCommand, nombre As String, tipo As SqlDbType, valor As Object, Optional tamano As Integer = 0)
            Dim parametro As SqlParameter
            If tamano > 0 Then
                parametro = comando.Parameters.Add(nombre, tipo, tamano)
            Else
                parametro = comando.Parameters.Add(nombre, tipo)
            End If
            parametro.Value = If(valor, DBNull.Value)
        End Sub

        Private Shared Function Mapear(lector As SqlDataReader) As Incidencia
            Dim elemento As New Incidencia()
            elemento.Id = lector.GetInt32(lector.GetOrdinal("Id"))
            elemento.Titulo = lector.GetString(lector.GetOrdinal("Titulo"))
            elemento.Descripcion = lector.GetString(lector.GetOrdinal("Descripcion"))
            elemento.Prioridad = CType(lector.GetByte(lector.GetOrdinal("Prioridad")), NivelPrioridad)
            elemento.Estado = CType(lector.GetByte(lector.GetOrdinal("Estado")), EstadoIncidencia)
            elemento.Solicitante = lector.GetString(lector.GetOrdinal("Solicitante"))
            elemento.FechaCreacion = lector.GetDateTime(lector.GetOrdinal("FechaCreacion"))
            elemento.FechaActualizacion = lector.GetDateTime(lector.GetOrdinal("FechaActualizacion"))

            Dim posicionResponsable As Integer = lector.GetOrdinal("Responsable")
            If Not lector.IsDBNull(posicionResponsable) Then
                elemento.Responsable = lector.GetString(posicionResponsable)
            End If

            Dim posicionResolucion As Integer = lector.GetOrdinal("FechaResolucion")
            If Not lector.IsDBNull(posicionResolucion) Then
                elemento.FechaResolucion = lector.GetDateTime(posicionResolucion)
            End If

            Return elemento
        End Function

    End Class

End Namespace
