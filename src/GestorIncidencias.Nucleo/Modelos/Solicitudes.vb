Namespace Modelos

    ''' <summary>Datos para registrar una incidencia nueva.</summary>
    Public Class SolicitudNuevaIncidencia

        Public Property Titulo As String
        Public Property Descripcion As String
        Public Property Prioridad As NivelPrioridad = NivelPrioridad.Media
        Public Property Solicitante As String

    End Class

    ''' <summary>Datos para cambiar el estado de una incidencia.</summary>
    Public Class SolicitudCambioEstado

        Public Property Estado As EstadoIncidencia

    End Class

    ''' <summary>Datos para asignar un responsable.</summary>
    Public Class SolicitudAsignacion

        Public Property Responsable As String

    End Class

End Namespace
