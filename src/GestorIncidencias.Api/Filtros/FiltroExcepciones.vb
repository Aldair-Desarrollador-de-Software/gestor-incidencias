Imports GestorIncidencias.Nucleo.Excepciones
Imports Microsoft.AspNetCore.Http
Imports Microsoft.AspNetCore.Mvc
Imports Microsoft.AspNetCore.Mvc.Filters

Namespace Filtros

    ''' <summary>Convierte las excepciones de negocio en respuestas HTTP con formato ProblemDetails.</summary>
    Public Class FiltroExcepciones
        Implements IExceptionFilter

        Public Sub OnException(contexto As ExceptionContext) Implements IExceptionFilter.OnException
            Dim codigoEstado As Integer
            Dim titulo As String

            If TypeOf contexto.Exception Is ExcepcionValidacion Then
                codigoEstado = StatusCodes.Status400BadRequest
                titulo = "Datos no válidos"
            ElseIf TypeOf contexto.Exception Is ExcepcionNoEncontrado Then
                codigoEstado = StatusCodes.Status404NotFound
                titulo = "Recurso no encontrado"
            ElseIf TypeOf contexto.Exception Is ExcepcionReglaNegocio Then
                codigoEstado = StatusCodes.Status409Conflict
                titulo = "Operación no permitida"
            Else
                Return
            End If

            Dim problema As New ProblemDetails() With {
                .Status = codigoEstado,
                .Title = titulo,
                .Detail = contexto.Exception.Message
            }
            contexto.Result = New ObjectResult(problema) With {.StatusCode = codigoEstado}
            contexto.ExceptionHandled = True
        End Sub

    End Class

End Namespace
