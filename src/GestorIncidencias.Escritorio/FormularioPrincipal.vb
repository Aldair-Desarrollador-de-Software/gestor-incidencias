Imports System.Drawing
Imports System.Globalization
Imports System.IO
Imports System.Windows.Forms
Imports GestorIncidencias.Nucleo.Modelos
Imports GestorIncidencias.Nucleo.Servicios

''' <summary>Ventana principal: consulta, alta, asignación y cambio de estado de incidencias.</summary>
Public Class FormularioPrincipal
    Inherits Form

    Private Const OpcionTodos As String = "Todos"

    Private ReadOnly _cliente As ClienteApi
    Private ReadOnly _cuadricula As New DataGridView()
    Private ReadOnly _cuadroBusqueda As New TextBox()
    Private ReadOnly _listaEstado As New ComboBox()
    Private ReadOnly _etiquetaResumen As New Label()
    Private ReadOnly _etiquetaEstado As New Label()
    Private _ocupado As Boolean

    Public Sub New(cliente As ClienteApi)
        If cliente Is Nothing Then Throw New ArgumentNullException(NameOf(cliente))
        _cliente = cliente

        Text = "Gestor de incidencias"
        StartPosition = FormStartPosition.CenterScreen
        ClientSize = New Size(1100, 620)
        MinimumSize = New Size(820, 420)

        ConstruirInterfaz()
        AddHandler Shown, AddressOf AlMostrarFormulario
    End Sub

    Private Sub ConstruirInterfaz()
        Dim disposicion As New TableLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 4
        }
        disposicion.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        disposicion.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        disposicion.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        disposicion.RowStyles.Add(New RowStyle(SizeType.AutoSize))

        ' Barra de herramientas
        Dim barra As New FlowLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .AutoSize = True,
            .Padding = New Padding(8, 8, 8, 0),
            .WrapContents = True
        }

        _cuadroBusqueda.Width = 220
        _cuadroBusqueda.MaxLength = 120

        _listaEstado.DropDownStyle = ComboBoxStyle.DropDownList
        _listaEstado.Width = 130
        _listaEstado.Items.AddRange(New Object() {OpcionTodos, "Abierta", "En progreso", "Resuelta", "Cerrada"})
        _listaEstado.SelectedIndex = 0

        barra.Controls.Add(New Label() With {.Text = "Buscar:", .AutoSize = True, .Margin = New Padding(3, 7, 3, 0)})
        barra.Controls.Add(_cuadroBusqueda)
        barra.Controls.Add(New Label() With {.Text = "Estado:", .AutoSize = True, .Margin = New Padding(12, 7, 3, 0)})
        barra.Controls.Add(_listaEstado)
        barra.Controls.Add(CrearBoton("Actualizar", AddressOf AlActualizar))
        barra.Controls.Add(CrearBoton("Nueva…", AddressOf AlCrearNueva))
        barra.Controls.Add(CrearBoton("Asignar…", AddressOf AlAsignar))
        barra.Controls.Add(CrearBoton("Siguiente estado", AddressOf AlAvanzarEstado))
        barra.Controls.Add(CrearBoton("Eliminar", AddressOf AlEliminar))
        barra.Controls.Add(CrearBoton("Exportar CSV…", AddressOf AlExportar))

        ' Resumen
        _etiquetaResumen.AutoSize = True
        _etiquetaResumen.Padding = New Padding(10, 8, 8, 4)
        _etiquetaResumen.Font = New Font(Font, FontStyle.Bold)

        ' Cuadrícula
        _cuadricula.Dock = DockStyle.Fill
        _cuadricula.ReadOnly = True
        _cuadricula.AllowUserToAddRows = False
        _cuadricula.AllowUserToDeleteRows = False
        _cuadricula.MultiSelect = False
        _cuadricula.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        _cuadricula.RowHeadersVisible = False
        _cuadricula.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        _cuadricula.Columns.Add("Id", "Id")
        _cuadricula.Columns.Add("Titulo", "Título")
        _cuadricula.Columns.Add("Prioridad", "Prioridad")
        _cuadricula.Columns.Add("Estado", "Estado")
        _cuadricula.Columns.Add("Solicitante", "Solicitante")
        _cuadricula.Columns.Add("Responsable", "Responsable")
        _cuadricula.Columns.Add("Creada", "Creada")
        _cuadricula.Columns("Id").FillWeight = 30
        _cuadricula.Columns("Titulo").FillWeight = 220

        ' Barra de estado
        _etiquetaEstado.AutoSize = True
        _etiquetaEstado.Padding = New Padding(10, 4, 8, 6)

        disposicion.Controls.Add(barra, 0, 0)
        disposicion.Controls.Add(_etiquetaResumen, 0, 1)
        disposicion.Controls.Add(_cuadricula, 0, 2)
        disposicion.Controls.Add(_etiquetaEstado, 0, 3)
        Controls.Add(disposicion)

        AddHandler _cuadroBusqueda.KeyDown, AddressOf AlPresionarTeclaEnBusqueda
        AddHandler _listaEstado.SelectedIndexChanged, AddressOf AlCambiarFiltro
    End Sub

    Private Shared Function CrearBoton(texto As String, accion As EventHandler) As Button
        Dim boton As New Button() With {.Text = texto, .AutoSize = True}
        AddHandler boton.Click, accion
        Return boton
    End Function

    ' ---------- Carga de datos ----------

    Private Async Sub AlMostrarFormulario(remitente As Object, argumentos As EventArgs)
        Await RecargarAsync()
    End Sub

    Private Async Function RecargarAsync() As Task
        If _ocupado Then Return
        _ocupado = True
        Try
            _etiquetaEstado.Text = "Cargando…"
            Dim incidencias As List(Of Incidencia) = Await _cliente.ObtenerIncidenciasAsync(ObtenerFiltroEstado(), _cuadroBusqueda.Text)
            Dim resumen As ResumenIncidencias = Await _cliente.ObtenerResumenAsync()

            LlenarCuadricula(incidencias)
            _etiquetaResumen.Text =
                $"Total: {resumen.Total}   Abiertas: {resumen.Abiertas}   En progreso: {resumen.EnProgreso}   " &
                $"Resueltas: {resumen.Resueltas}   Cerradas: {resumen.Cerradas}   Vencidas: {resumen.Vencidas}"
            _etiquetaEstado.Text = $"{incidencias.Count} incidencia(s) mostradas."
        Catch ex As Exception
            _etiquetaEstado.Text = "No se pudo cargar: " & ex.Message
        Finally
            _ocupado = False
        End Try
    End Function

    Private Function ObtenerFiltroEstado() As EstadoIncidencia?
        Select Case _listaEstado.SelectedIndex
            Case 1 : Return EstadoIncidencia.Abierta
            Case 2 : Return EstadoIncidencia.EnProgreso
            Case 3 : Return EstadoIncidencia.Resuelta
            Case 4 : Return EstadoIncidencia.Cerrada
            Case Else : Return Nothing
        End Select
    End Function

    Private Sub LlenarCuadricula(incidencias As List(Of Incidencia))
        Dim ahora As DateTime = DateTime.UtcNow
        _cuadricula.Rows.Clear()

        For Each elemento As Incidencia In incidencias
            Dim indice As Integer = _cuadricula.Rows.Add(
                elemento.Id,
                elemento.Titulo,
                EtiquetaPrioridad(elemento.Prioridad),
                EtiquetaEstadoIncidencia(elemento.Estado),
                elemento.Solicitante,
                If(elemento.Responsable, "—"),
                elemento.FechaCreacion.ToLocalTime().ToString("g", CultureInfo.CurrentCulture))

            If PoliticaNivelServicio.EstaVencida(elemento, ahora) Then
                _cuadricula.Rows(indice).DefaultCellStyle.ForeColor = Color.Firebrick
            End If
        Next
    End Sub

    Private Shared Function EtiquetaPrioridad(prioridad As NivelPrioridad) As String
        Select Case prioridad
            Case NivelPrioridad.Critica : Return "Crítica"
            Case NivelPrioridad.Alta : Return "Alta"
            Case NivelPrioridad.Media : Return "Media"
            Case Else : Return "Baja"
        End Select
    End Function

    Private Shared Function EtiquetaEstadoIncidencia(estado As EstadoIncidencia) As String
        Select Case estado
            Case EstadoIncidencia.Abierta : Return "Abierta"
            Case EstadoIncidencia.EnProgreso : Return "En progreso"
            Case EstadoIncidencia.Resuelta : Return "Resuelta"
            Case Else : Return "Cerrada"
        End Select
    End Function

    ''' <summary>Id de la fila seleccionada, o Nothing si no hay selección.</summary>
    Private Function ObtenerIdSeleccionado() As Integer?
        If _cuadricula.SelectedRows.Count = 0 Then
            MessageBox.Show("Seleccione una incidencia de la lista.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return Nothing
        End If
        Return Convert.ToInt32(_cuadricula.SelectedRows(0).Cells("Id").Value, CultureInfo.InvariantCulture)
    End Function

    ''' <summary>Estado de la fila seleccionada según el texto de la cuadrícula.</summary>
    Private Function ObtenerEstadoSeleccionado() As EstadoIncidencia
        Dim texto As String = Convert.ToString(_cuadricula.SelectedRows(0).Cells("Estado").Value, CultureInfo.InvariantCulture)
        Select Case texto
            Case "Abierta" : Return EstadoIncidencia.Abierta
            Case "En progreso" : Return EstadoIncidencia.EnProgreso
            Case "Resuelta" : Return EstadoIncidencia.Resuelta
            Case Else : Return EstadoIncidencia.Cerrada
        End Select
    End Function

    ''' <summary>Ejecuta una operación contra la API, informa errores y refresca la lista.</summary>
    Private Async Function EjecutarAsync(operacion As Func(Of Task), mensajeExito As String) As Task
        Try
            Await operacion()
            Await RecargarAsync()
            _etiquetaEstado.Text = mensajeExito
        Catch ex As Exception
            MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Function

    ' ---------- Eventos ----------

    Private Async Sub AlActualizar(remitente As Object, argumentos As EventArgs)
        Await RecargarAsync()
    End Sub

    Private Async Sub AlCambiarFiltro(remitente As Object, argumentos As EventArgs)
        Await RecargarAsync()
    End Sub

    Private Async Sub AlPresionarTeclaEnBusqueda(remitente As Object, argumentos As KeyEventArgs)
        If argumentos.KeyCode = Keys.Enter Then
            argumentos.SuppressKeyPress = True
            Await RecargarAsync()
        End If
    End Sub

    Private Async Sub AlCrearNueva(remitente As Object, argumentos As EventArgs)
        Using formulario As New FormularioNuevaIncidencia()
            If formulario.ShowDialog(Me) <> DialogResult.OK Then Return

            Dim solicitud As SolicitudNuevaIncidencia = formulario.Solicitud
            Await EjecutarAsync(Function() _cliente.CrearAsync(solicitud), "Incidencia registrada.")
        End Using
    End Sub

    Private Async Sub AlAsignar(remitente As Object, argumentos As EventArgs)
        Dim id As Integer? = ObtenerIdSeleccionado()
        If Not id.HasValue Then Return

        Using formulario As New FormularioTexto("Asignar responsable", "Nombre del responsable:")
            If formulario.ShowDialog(Me) <> DialogResult.OK Then Return

            Dim identificador As Integer = id.Value
            Dim responsable As String = formulario.Valor
            Await EjecutarAsync(Function() _cliente.AsignarAsync(identificador, responsable), "Responsable asignado.")
        End Using
    End Sub

    Private Async Sub AlAvanzarEstado(remitente As Object, argumentos As EventArgs)
        Dim id As Integer? = ObtenerIdSeleccionado()
        If Not id.HasValue Then Return

        Dim actual As EstadoIncidencia = ObtenerEstadoSeleccionado()
        If actual = EstadoIncidencia.Cerrada Then
            MessageBox.Show("La incidencia ya está cerrada.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim siguiente As EstadoIncidencia = CType(CInt(actual) + 1, EstadoIncidencia)
        Dim identificador As Integer = id.Value
        Await EjecutarAsync(Function() _cliente.CambiarEstadoAsync(identificador, siguiente), "Estado actualizado.")
    End Sub

    Private Async Sub AlEliminar(remitente As Object, argumentos As EventArgs)
        Dim id As Integer? = ObtenerIdSeleccionado()
        If Not id.HasValue Then Return

        Dim respuesta As DialogResult = MessageBox.Show(
            $"¿Eliminar la incidencia {id.Value}? Esta acción no se puede deshacer.", Text,
            MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If respuesta <> DialogResult.Yes Then Return

        Dim identificador As Integer = id.Value
        Await EjecutarAsync(Function() _cliente.EliminarAsync(identificador), "Incidencia eliminada.")
    End Sub

    Private Async Sub AlExportar(remitente As Object, argumentos As EventArgs)
        Using dialogo As New SaveFileDialog()
            dialogo.Filter = "Archivo CSV (*.csv)|*.csv"
            dialogo.FileName = "incidencias.csv"
            If dialogo.ShowDialog(Me) <> DialogResult.OK Then Return

            Dim ruta As String = dialogo.FileName
            Try
                Dim bytes As Byte() = Await _cliente.ExportarCsvAsync()
                Await File.WriteAllBytesAsync(ruta, bytes)
                _etiquetaEstado.Text = $"Exportado a {ruta}"
            Catch ex As Exception
                MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Using
    End Sub

End Class
