Namespace Modelos

    ''' <summary>Indicadores agregados para el tablero.</summary>
    Public Class ResumenIncidencias

        Public Property Total As Integer
        Public Property Abiertas As Integer
        Public Property EnProgreso As Integer
        Public Property Resueltas As Integer
        Public Property Cerradas As Integer

        ''' <summary>Incidencias sin resolver que ya superaron su tiempo objetivo.</summary>
        Public Property Vencidas As Integer

        ''' <summary>Promedio de horas entre la creación y la resolución.</summary>
        Public Property PromedioHorasResolucion As Double

    End Class

End Namespace
