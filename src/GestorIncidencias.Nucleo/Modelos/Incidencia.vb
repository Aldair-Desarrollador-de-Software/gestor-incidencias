Namespace Modelos

    ''' <summary>Solicitud de soporte registrada por un usuario interno.</summary>
    Public Class Incidencia

        Public Property Id As Integer
        Public Property Titulo As String = String.Empty
        Public Property Descripcion As String = String.Empty
        Public Property Prioridad As NivelPrioridad = NivelPrioridad.Media
        Public Property Estado As EstadoIncidencia = EstadoIncidencia.Abierta
        Public Property Solicitante As String = String.Empty
        Public Property Responsable As String
        Public Property FechaCreacion As DateTime
        Public Property FechaActualizacion As DateTime
        Public Property FechaResolucion As DateTime?

        ''' <summary>Devuelve una copia independiente (los repositorios nunca exponen su estado interno).</summary>
        Public Function Copiar() As Incidencia
            Return DirectCast(MemberwiseClone(), Incidencia)
        End Function

    End Class

End Namespace
