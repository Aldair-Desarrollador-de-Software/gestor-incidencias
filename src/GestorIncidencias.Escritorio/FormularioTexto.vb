Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Diálogo mínimo para pedir una línea de texto (por ejemplo, el nombre del responsable).</summary>
Public Class FormularioTexto
    Inherits Form

    Private ReadOnly _cuadroTexto As New TextBox()

    Public Sub New(titulo As String, indicacion As String)
        Text = titulo
        FormBorderStyle = FormBorderStyle.FixedDialog
        StartPosition = FormStartPosition.CenterParent
        MaximizeBox = False
        MinimizeBox = False
        ClientSize = New Size(360, 110)

        Dim etiqueta As New Label() With {
            .Text = indicacion,
            .AutoSize = True,
            .Location = New Point(12, 12)
        }
        _cuadroTexto.Location = New Point(12, 36)
        _cuadroTexto.Width = 336
        _cuadroTexto.MaxLength = 80

        Dim botonAceptar As New Button() With {
            .Text = "Aceptar",
            .DialogResult = DialogResult.OK,
            .Location = New Point(192, 72)
        }
        Dim botonCancelar As New Button() With {
            .Text = "Cancelar",
            .DialogResult = DialogResult.Cancel,
            .Location = New Point(273, 72)
        }

        Controls.Add(etiqueta)
        Controls.Add(_cuadroTexto)
        Controls.Add(botonAceptar)
        Controls.Add(botonCancelar)
        AcceptButton = botonAceptar
        CancelButton = botonCancelar

        AddHandler FormClosing, AddressOf AlCerrar
    End Sub

    ''' <summary>Texto capturado, sin espacios sobrantes.</summary>
    Public ReadOnly Property Valor As String
        Get
            Return _cuadroTexto.Text.Trim()
        End Get
    End Property

    Private Sub AlCerrar(remitente As Object, argumentos As FormClosingEventArgs)
        If DialogResult = DialogResult.OK AndAlso Valor.Length = 0 Then
            MessageBox.Show("Escriba un valor.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            argumentos.Cancel = True
        End If
    End Sub

End Class
