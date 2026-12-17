Imports GestorIncidencias.Nucleo.Modelos
Imports GestorIncidencias.Nucleo.Servicios
Imports Xunit

Public Class PruebasExportadorCsv

    <Fact>
    Public Sub Escapar_encierra_entre_comillas_los_valores_con_comas()
        Assert.Equal("""uno, dos""", ExportadorCsv.Escapar("uno, dos"))
    End Sub

    <Fact>
    Public Sub Escapar_duplica_las_comillas_internas()
        Assert.Equal("""dijo """"hola""""""", ExportadorCsv.Escapar("dijo ""hola"""))
    End Sub

    <Theory>
    <InlineData("=SUMA(A1:A2)")>
    <InlineData("+52 55 1234")>
    <InlineData("-1+1")>
    <InlineData("@usuario")>
    Public Sub Escapar_neutraliza_formulas_de_Excel(valor As String)
        Assert.StartsWith("'", ExportadorCsv.Escapar(valor))
    End Sub

    <Fact>
    Public Sub Escapar_devuelve_vacio_para_valores_nulos()
        Assert.Equal(String.Empty, ExportadorCsv.Escapar(Nothing))
    End Sub

    <Fact>
    Public Sub Generar_incluye_encabezado_y_una_linea_por_incidencia()
        Dim incidencias As New List(Of Incidencia) From {
            New Incidencia() With {
                .Id = 7,
                .Titulo = "Falla, urgente",
                .Descripcion = "Texto",
                .Prioridad = NivelPrioridad.Alta,
                .Estado = EstadoIncidencia.Abierta,
                .Solicitante = "Ana",
                .FechaCreacion = New DateTime(2026, 12, 16, 8, 30, 0)
            }
        }

        Dim csv As String = ExportadorCsv.Generar(incidencias)
        Dim lineas As String() = csv.Split({vbCrLf}, StringSplitOptions.RemoveEmptyEntries)

        Assert.Equal(2, lineas.Length)
        Assert.StartsWith("Id,Titulo,Descripcion", lineas(0))
        Assert.Equal("7,""Falla, urgente"",Texto,Alta,Abierta,Ana,,2026-12-16 08:30:00,", lineas(1))
    End Sub

End Class
