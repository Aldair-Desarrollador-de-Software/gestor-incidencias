Imports GestorIncidencias.Nucleo.Modelos
Imports GestorIncidencias.Nucleo.Repositorios
Imports Xunit

Public Class PruebasRepositorioMemoria

    Private ReadOnly _repositorio As New RepositorioIncidenciasMemoria()

    Private Function Agregar(titulo As String, prioridad As NivelPrioridad, estado As EstadoIncidencia, responsable As String, horasAtras As Integer) As Incidencia
        Dim fecha As DateTime = New DateTime(2026, 12, 16, 12, 0, 0, DateTimeKind.Utc).AddHours(-horasAtras)
        Return _repositorio.Crear(New Incidencia() With {
            .Titulo = titulo,
            .Descripcion = "Descripción de " & titulo,
            .Prioridad = prioridad,
            .Estado = estado,
            .Solicitante = "Prueba",
            .Responsable = responsable,
            .FechaCreacion = fecha,
            .FechaActualizacion = fecha
        })
    End Function

    <Fact>
    Public Sub Crear_asigna_identificadores_consecutivos()
        Dim primera As Incidencia = Agregar("Uno", NivelPrioridad.Baja, EstadoIncidencia.Abierta, Nothing, 1)
        Dim segunda As Incidencia = Agregar("Dos", NivelPrioridad.Baja, EstadoIncidencia.Abierta, Nothing, 1)

        Assert.Equal(1, primera.Id)
        Assert.Equal(2, segunda.Id)
    End Sub

    <Fact>
    Public Sub Los_cambios_en_una_copia_no_afectan_al_repositorio()
        Dim creada As Incidencia = Agregar("Original", NivelPrioridad.Media, EstadoIncidencia.Abierta, Nothing, 1)

        creada.Titulo = "Modificado fuera del repositorio"

        Assert.Equal("Original", _repositorio.ObtenerPorId(creada.Id).Titulo)
    End Sub

    <Fact>
    Public Sub ObtenerTodas_ordena_de_la_mas_reciente_a_la_mas_antigua()
        Agregar("Vieja", NivelPrioridad.Baja, EstadoIncidencia.Abierta, Nothing, 10)
        Agregar("Nueva", NivelPrioridad.Baja, EstadoIncidencia.Abierta, Nothing, 1)

        Dim lista As IReadOnlyList(Of Incidencia) = _repositorio.ObtenerTodas(Nothing)

        Assert.Equal("Nueva", lista(0).Titulo)
        Assert.Equal("Vieja", lista(1).Titulo)
    End Sub

    <Fact>
    Public Sub ObtenerTodas_filtra_por_estado_prioridad_texto_y_responsable()
        Agregar("Falla en facturación", NivelPrioridad.Critica, EstadoIncidencia.EnProgreso, "Carlos", 5)
        Agregar("Cambio de logotipo", NivelPrioridad.Baja, EstadoIncidencia.Abierta, Nothing, 4)
        Agregar("Reporte de ventas", NivelPrioridad.Alta, EstadoIncidencia.Abierta, "Sofía", 3)

        Dim porEstado As IReadOnlyList(Of Incidencia) =
            _repositorio.ObtenerTodas(New FiltroIncidencias() With {.Estado = EstadoIncidencia.Abierta})
        Dim porPrioridad As IReadOnlyList(Of Incidencia) =
            _repositorio.ObtenerTodas(New FiltroIncidencias() With {.Prioridad = NivelPrioridad.Critica})
        Dim porTexto As IReadOnlyList(Of Incidencia) =
            _repositorio.ObtenerTodas(New FiltroIncidencias() With {.Texto = "FACTURACIÓN"})
        Dim porResponsable As IReadOnlyList(Of Incidencia) =
            _repositorio.ObtenerTodas(New FiltroIncidencias() With {.Responsable = "sofía"})

        Assert.Equal(2, porEstado.Count)
        Assert.Equal(1, porPrioridad.Count)
        Assert.Equal(1, porTexto.Count)
        Assert.Equal(1, porResponsable.Count)
        Assert.Equal("Reporte de ventas", porResponsable(0).Titulo)
    End Sub

    <Fact>
    Public Sub Actualizar_y_eliminar_informan_si_la_incidencia_existe()
        Dim creada As Incidencia = Agregar("Existe", NivelPrioridad.Media, EstadoIncidencia.Abierta, Nothing, 1)

        creada.Titulo = "Cambiada"
        Assert.True(_repositorio.Actualizar(creada))
        Assert.Equal("Cambiada", _repositorio.ObtenerPorId(creada.Id).Titulo)

        Assert.True(_repositorio.Eliminar(creada.Id))
        Assert.False(_repositorio.Eliminar(creada.Id))
        Assert.False(_repositorio.Actualizar(creada))
    End Sub

    <Fact>
    Public Sub Los_datos_de_demostracion_incluyen_incidencias_de_varios_estados()
        Dim repositorioDemostracion As New RepositorioIncidenciasMemoria(True)

        Dim lista As IReadOnlyList(Of Incidencia) = repositorioDemostracion.ObtenerTodas(Nothing)

        Assert.True(lista.Count >= 5)
        Assert.True(lista.Any(Function(i) i.Estado = EstadoIncidencia.Cerrada))
        Assert.True(lista.Any(Function(i) i.Estado = EstadoIncidencia.EnProgreso))
    End Sub

End Class
