Imports System.Drawing
Imports System.Windows.Forms
Imports GestorIncidencias.Nucleo.Modelos

''' <summary>Diálogo para capturar una incidencia nueva.</summary>
Public Class FormularioNuevaIncidencia
    Inherits Form

    Private ReadOnly _cuadroTitulo As New TextBox()
    Private ReadOnly _cuadroSolicitante As New TextBox()
    Private ReadOnly _cuadroDescripcion As New TextBox()
    Private ReadOnly _listaPrioridad As New ComboBox()

    Public Sub New()
        Text = "Nueva incidencia"
        FormBorderStyle = FormBorderStyle.FixedDialog
        StartPosition = FormStartPosition.CenterParent
        MaximizeBox = False
        MinimizeBox = False
        ClientSize = New Size(440, 330)

        AgregarEtiqueta("Título", 12, 12)
        _cuadroTitulo.SetBounds(12, 32, 416, 23)
        _cuadroTitulo.MaxLength = 120

        AgregarEtiqueta("Solicitante", 12, 66)
        _cuadroSolicitante.SetBounds(12, 86, 200, 23)
        _cuadroSolicitante.MaxLength = 80

        AgregarEtiqueta("Prioridad", 228, 66)
        _listaPrioridad.SetBounds(228, 86, 200, 23)
        _listaPrioridad.DropDownStyle = ComboBoxStyle.DropDownList
        _listaPrioridad.Items.AddRange(New Object() {"Baja", "Media", "Alta", "Crítica"})
        _listaPrioridad.SelectedIndex = 1

        AgregarEtiqueta("Descripción", 12, 120)
        _cuadroDescripcion.SetBounds(12, 140, 416, 130)
        _cuadroDescripcion.Multiline = True
        _cuadroDescripcion.ScrollBars = ScrollBars.Vertical
        _cuadroDescripcion.MaxLength = 2000

        Dim botonAceptar As New Button() With {
            .Text = "Registrar",
            .DialogResult = DialogResult.OK,
            .Location = New Point(272, 288)
        }
        Dim botonCancelar As New Button() With {
            .Text = "Cancelar",
            .DialogResult = DialogResult.Cancel,
            .Location = New Point(353, 288)
        }

        Controls.Add(_cuadroTitulo)
        Controls.Add(_cuadroSolicitante)
        Controls.Add(_listaPrioridad)
        Controls.Add(_cuadroDescripcion)
        Controls.Add(botonAceptar)
        Controls.Add(botonCancelar)
        AcceptButton = botonAceptar
        CancelButton = botonCancelar

        AddHandler FormClosing, AddressOf AlCerrar
    End Sub

    ''' <summary>Datos capturados, listos para enviarse a la API.</summary>
    Public ReadOnly Property Solicitud As SolicitudNuevaIncidencia
        Get
            Return New SolicitudNuevaIncidencia() With {
                .Titulo = _cuadroTitulo.Text.Trim(),
                .Descripcion = _cuadroDescripcion.Text.Trim(),
                .Solicitante = _cuadroSolicitante.Text.Trim(),
                .Prioridad = CType(_listaPrioridad.SelectedIndex + 1, NivelPrioridad)
            }
        End Get
    End Property

    Private Sub AgregarEtiqueta(texto As String, x As Integer, y As Integer)
        Controls.Add(New Label() With {.Text = texto, .AutoSize = True, .Location = New Point(x, y)})
    End Sub

    Private Sub AlCerrar(remitente As Object, argumentos As FormClosingEventArgs)
        If DialogResult <> DialogResult.OK Then Return

        If _cuadroTitulo.Text.Trim().Length = 0 OrElse
           _cuadroSolicitante.Text.Trim().Length = 0 OrElse
           _cuadroDescripcion.Text.Trim().Length = 0 Then
            MessageBox.Show("Título, solicitante y descripción son obligatorios.", Text,
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            argumentos.Cancel = True
        End If
    End Sub

End Class
