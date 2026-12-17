Imports GestorIncidencias.Nucleo.Modelos

Namespace Servicios

    ''' <summary>Tiempos objetivo de atención (SLA) según la prioridad.</summary>
    Public Module PoliticaNivelServicio

        ''' <summary>Horas máximas, desde la creación, para resolver una incidencia.</summary>
        Public Function HorasObjetivo(prioridad As NivelPrioridad) As Integer
            Select Case prioridad
                Case NivelPrioridad.Critica
                    Return 4
                Case NivelPrioridad.Alta
                    Return 8
                Case NivelPrioridad.Media
                    Return 24
                Case Else
                    Return 72
            End Select
        End Function

        ''' <summary>Una incidencia está vencida si sigue sin resolver y superó su tiempo objetivo.</summary>
        Public Function EstaVencida(elemento As Incidencia, ahora As DateTime) As Boolean
            If elemento Is Nothing Then Return False
            If elemento.Estado = EstadoIncidencia.Resuelta OrElse elemento.Estado = EstadoIncidencia.Cerrada Then
                Return False
            End If
            Dim horasTranscurridas As Double = (ahora - elemento.FechaCreacion).TotalHours
            Return horasTranscurridas > HorasObjetivo(elemento.Prioridad)
        End Function

    End Module

End Namespace
