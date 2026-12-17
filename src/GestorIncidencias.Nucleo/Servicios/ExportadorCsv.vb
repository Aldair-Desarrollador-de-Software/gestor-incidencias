Imports System.Globalization
Imports System.Text
Imports GestorIncidencias.Nucleo.Modelos

Namespace Servicios

    ''' <summary>Genera un CSV de incidencias abrible en Excel.</summary>
    Public NotInheritable Class ExportadorCsv

        Private Sub New()
        End Sub

        Public Shared Function Generar(incidencias As IEnumerable(Of Incidencia)) As String
            If incidencias Is Nothing Then Throw New ArgumentNullException(NameOf(incidencias))

            Dim constructor As New StringBuilder()
            constructor.Append("Id,Titulo,Descripcion,Prioridad,Estado,Solicitante,Responsable,FechaCreacion,FechaResolucion")
            constructor.Append(vbCrLf)

            For Each elemento As Incidencia In incidencias
                constructor.Append(elemento.Id.ToString(CultureInfo.InvariantCulture)).Append(","c)
                constructor.Append(Escapar(elemento.Titulo)).Append(","c)
                constructor.Append(Escapar(elemento.Descripcion)).Append(","c)
                constructor.Append(elemento.Prioridad.ToString()).Append(","c)
                constructor.Append(elemento.Estado.ToString()).Append(","c)
                constructor.Append(Escapar(elemento.Solicitante)).Append(","c)
                constructor.Append(Escapar(elemento.Responsable)).Append(","c)
                constructor.Append(FormatearFecha(elemento.FechaCreacion)).Append(","c)
                If elemento.FechaResolucion.HasValue Then
                    constructor.Append(FormatearFecha(elemento.FechaResolucion.Value))
                End If
                constructor.Append(vbCrLf)
            Next

            Return constructor.ToString()
        End Function

        Private Shared Function FormatearFecha(valor As DateTime) As String
            Return valor.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)
        End Function

        ''' <summary>
        ''' Escapa comas, comillas y saltos de línea. También neutraliza valores que Excel interpretaría
        ''' como fórmula (=, +, -, @) para evitar inyección de fórmulas.
        ''' </summary>
        Public Shared Function Escapar(valor As String) As String
            If String.IsNullOrEmpty(valor) Then Return String.Empty

            Dim limpio As String = valor
            If "=+-@".IndexOf(limpio(0)) >= 0 Then
                limpio = "'" & limpio
            End If

            Dim caracteresEspeciales As Char() = {","c, """"c, ControlChars.Cr, ControlChars.Lf}
            If limpio.IndexOfAny(caracteresEspeciales) >= 0 Then
                Return """" & limpio.Replace("""", """""") & """"
            End If
            Return limpio
        End Function

    End Class

End Namespace
