Namespace Modelos

    ''' <summary>Criterios opcionales para consultar incidencias. Un valor sin definir no filtra.</summary>
    Public Class FiltroIncidencias

        Public Property Estado As EstadoIncidencia?
        Public Property Prioridad As NivelPrioridad?
        Public Property Texto As String
        Public Property Responsable As String

    End Class

End Namespace
