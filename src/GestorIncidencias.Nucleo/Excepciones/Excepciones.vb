Namespace Excepciones

    ''' <summary>Los datos recibidos no cumplen las reglas de validación. La API responde 400.</summary>
    Public Class ExcepcionValidacion
        Inherits Exception

        Public Sub New(mensaje As String)
            MyBase.New(mensaje)
        End Sub

    End Class

    ''' <summary>El recurso solicitado no existe. La API responde 404.</summary>
    Public Class ExcepcionNoEncontrado
        Inherits Exception

        Public Sub New(mensaje As String)
            MyBase.New(mensaje)
        End Sub

    End Class

    ''' <summary>La operación es válida en forma pero no permitida por el negocio. La API responde 409.</summary>
    Public Class ExcepcionReglaNegocio
        Inherits Exception

        Public Sub New(mensaje As String)
            MyBase.New(mensaje)
        End Sub

    End Class

End Namespace
