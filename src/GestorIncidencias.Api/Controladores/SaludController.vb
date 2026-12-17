Imports Microsoft.AspNetCore.Mvc

Namespace Controladores

    ''' <summary>Punto de verificación para monitoreo (balanceadores, contenedores, etc.).</summary>
    <ApiController>
    <Route("salud")>
    Public Class SaludController
        Inherits ControllerBase

        <HttpGet>
        Public Function Consultar() As IActionResult
            Return Ok(New With {
                .estado = "saludable",
                .version = "1.0.0",
                .fechaUtc = DateTime.UtcNow
            })
        End Function

    End Class

End Namespace
