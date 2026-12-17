Imports System.Windows.Forms

''' <summary>
''' Punto de entrada. Uso: GestorIncidencias.Escritorio.exe [direccion-de-la-api]
''' Por omisión se conecta a http://localhost:5080
''' </summary>
Public Module Programa

    <STAThread>
    Public Sub Main(argumentos As String())
        Dim direccionBase As String = If(argumentos.Length > 0, argumentos(0), "http://localhost:5080")

        Dim direccion As Uri = Nothing
        If Not Uri.TryCreate(direccionBase, UriKind.Absolute, direccion) Then
            MessageBox.Show($"La dirección '{direccionBase}' no es válida.", "Gestor de incidencias",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)

        Using cliente As New ClienteApi(direccion)
            Application.Run(New FormularioPrincipal(cliente))
        End Using
    End Sub

End Module
