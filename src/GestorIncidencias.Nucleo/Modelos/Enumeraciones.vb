Namespace Modelos

    ''' <summary>Ciclo de vida de una incidencia.</summary>
    Public Enum EstadoIncidencia
        Abierta = 1
        EnProgreso = 2
        Resuelta = 3
        Cerrada = 4
    End Enum

    ''' <summary>Nivel de prioridad; determina el tiempo objetivo de atención.</summary>
    Public Enum NivelPrioridad
        Baja = 1
        Media = 2
        Alta = 3
        Critica = 4
    End Enum

End Namespace
