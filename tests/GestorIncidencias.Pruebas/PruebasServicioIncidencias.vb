Imports GestorIncidencias.Nucleo.Excepciones
Imports GestorIncidencias.Nucleo.Modelos
Imports GestorIncidencias.Nucleo.Repositorios
Imports GestorIncidencias.Nucleo.Servicios
Imports Xunit

Public Class PruebasServicioIncidencias

    Private _ahora As DateTime = New DateTime(2026, 12, 16, 12, 0, 0, DateTimeKind.Utc)
    Private ReadOnly _repositorio As RepositorioIncidenciasMemoria
    Private ReadOnly _servicio As ServicioIncidencias

    Public Sub New()
        _repositorio = New RepositorioIncidenciasMemoria()
        _servicio = New ServicioIncidencias(_repositorio, Function() _ahora)
    End Sub

    Private Shared Function CrearSolicitudValida() As SolicitudNuevaIncidencia
        Return New SolicitudNuevaIncidencia() With {
            .Titulo = "No imprime la etiqueta",
            .Descripcion = "La impresora de la bodega no responde.",
            .Prioridad = NivelPrioridad.Alta,
            .Solicitante = "Laura Méndez"
        }
    End Function

    ' ---------- Alta ----------

    <Fact>
    Public Sub Crear_asigna_estado_abierta_y_fechas()
        Dim creada As Incidencia = _servicio.Crear(CrearSolicitudValida())

        Assert.True(creada.Id > 0)
        Assert.Equal(EstadoIncidencia.Abierta, creada.Estado)
        Assert.Equal(_ahora, creada.FechaCreacion)
        Assert.Equal(_ahora, creada.FechaActualizacion)
        Assert.Null(creada.FechaResolucion)
    End Sub

    <Fact>
    Public Sub Crear_recorta_espacios_sobrantes()
        Dim solicitud As SolicitudNuevaIncidencia = CrearSolicitudValida()
        solicitud.Titulo = "   Error en reporte   "

        Dim creada As Incidencia = _servicio.Crear(solicitud)

        Assert.Equal("Error en reporte", creada.Titulo)
    End Sub

    <Fact>
    Public Sub Crear_con_titulo_vacio_lanza_validacion()
        Dim solicitud As SolicitudNuevaIncidencia = CrearSolicitudValida()
        solicitud.Titulo = "   "

        Assert.Throws(Of ExcepcionValidacion)(Sub() _servicio.Crear(solicitud))
    End Sub

    <Fact>
    Public Sub Crear_con_titulo_demasiado_largo_lanza_validacion()
        Dim solicitud As SolicitudNuevaIncidencia = CrearSolicitudValida()
        solicitud.Titulo = New String("x"c, ServicioIncidencias.LongitudMaximaTitulo + 1)

        Assert.Throws(Of ExcepcionValidacion)(Sub() _servicio.Crear(solicitud))
    End Sub

    <Fact>
    Public Sub Crear_con_prioridad_inexistente_lanza_validacion()
        Dim solicitud As SolicitudNuevaIncidencia = CrearSolicitudValida()
        solicitud.Prioridad = CType(99, NivelPrioridad)

        Assert.Throws(Of ExcepcionValidacion)(Sub() _servicio.Crear(solicitud))
    End Sub

    <Fact>
    Public Sub Crear_sin_solicitud_lanza_validacion()
        Assert.Throws(Of ExcepcionValidacion)(Sub() _servicio.Crear(Nothing))
    End Sub

    ' ---------- Flujo de estados ----------

    <Fact>
    Public Sub Iniciar_trabajo_sin_responsable_lanza_regla_de_negocio()
        Dim creada As Incidencia = _servicio.Crear(CrearSolicitudValida())

        Assert.Throws(Of ExcepcionReglaNegocio)(
            Sub() _servicio.CambiarEstado(creada.Id, EstadoIncidencia.EnProgreso))
    End Sub

    <Fact>
    Public Sub Flujo_completo_registra_fecha_de_resolucion()
        Dim creada As Incidencia = _servicio.Crear(CrearSolicitudValida())

        _servicio.Asignar(creada.Id, "Carlos Ruiz")
        _servicio.CambiarEstado(creada.Id, EstadoIncidencia.EnProgreso)

        _ahora = _ahora.AddHours(3)
        Dim resuelta As Incidencia = _servicio.CambiarEstado(creada.Id, EstadoIncidencia.Resuelta)

        Assert.Equal(EstadoIncidencia.Resuelta, resuelta.Estado)
        Assert.Equal(_ahora, resuelta.FechaResolucion)

        Dim cerrada As Incidencia = _servicio.CambiarEstado(creada.Id, EstadoIncidencia.Cerrada)
        Assert.Equal(EstadoIncidencia.Cerrada, cerrada.Estado)
        Assert.Equal("Carlos Ruiz", cerrada.Responsable)
    End Sub

    <Fact>
    Public Sub Reabrir_una_incidencia_resuelta_limpia_la_fecha_de_resolucion()
        Dim creada As Incidencia = _servicio.Crear(CrearSolicitudValida())
        _servicio.Asignar(creada.Id, "Carlos Ruiz")
        _servicio.CambiarEstado(creada.Id, EstadoIncidencia.EnProgreso)
        _servicio.CambiarEstado(creada.Id, EstadoIncidencia.Resuelta)

        Dim reabierta As Incidencia = _servicio.CambiarEstado(creada.Id, EstadoIncidencia.EnProgreso)

        Assert.Equal(EstadoIncidencia.EnProgreso, reabierta.Estado)
        Assert.Null(reabierta.FechaResolucion)
    End Sub

    <Fact>
    Public Sub Saltar_de_abierta_a_resuelta_lanza_regla_de_negocio()
        Dim creada As Incidencia = _servicio.Crear(CrearSolicitudValida())

        Assert.Throws(Of ExcepcionReglaNegocio)(
            Sub() _servicio.CambiarEstado(creada.Id, EstadoIncidencia.Resuelta))
    End Sub

    <Fact>
    Public Sub Una_incidencia_cerrada_no_se_puede_reabrir_ni_asignar()
        Dim creada As Incidencia = _servicio.Crear(CrearSolicitudValida())
        _servicio.Asignar(creada.Id, "Carlos Ruiz")
        _servicio.CambiarEstado(creada.Id, EstadoIncidencia.EnProgreso)
        _servicio.CambiarEstado(creada.Id, EstadoIncidencia.Resuelta)
        _servicio.CambiarEstado(creada.Id, EstadoIncidencia.Cerrada)

        Assert.Throws(Of ExcepcionReglaNegocio)(
            Sub() _servicio.CambiarEstado(creada.Id, EstadoIncidencia.Abierta))
        Assert.Throws(Of ExcepcionReglaNegocio)(
            Sub() _servicio.Asignar(creada.Id, "Otra persona"))
    End Sub

    <Fact>
    Public Sub Estado_inexistente_lanza_validacion()
        Dim creada As Incidencia = _servicio.Crear(CrearSolicitudValida())

        Assert.Throws(Of ExcepcionValidacion)(
            Sub() _servicio.CambiarEstado(creada.Id, CType(42, EstadoIncidencia)))
    End Sub

    <Theory>
    <InlineData(EstadoIncidencia.Abierta, EstadoIncidencia.EnProgreso, True)>
    <InlineData(EstadoIncidencia.EnProgreso, EstadoIncidencia.Resuelta, True)>
    <InlineData(EstadoIncidencia.EnProgreso, EstadoIncidencia.Abierta, True)>
    <InlineData(EstadoIncidencia.Resuelta, EstadoIncidencia.Cerrada, True)>
    <InlineData(EstadoIncidencia.Resuelta, EstadoIncidencia.EnProgreso, True)>
    <InlineData(EstadoIncidencia.Abierta, EstadoIncidencia.Cerrada, False)>
    <InlineData(EstadoIncidencia.Abierta, EstadoIncidencia.Resuelta, False)>
    <InlineData(EstadoIncidencia.Cerrada, EstadoIncidencia.Abierta, False)>
    <InlineData(EstadoIncidencia.Cerrada, EstadoIncidencia.EnProgreso, False)>
    Public Sub Transiciones_de_estado_segun_las_reglas(actual As EstadoIncidencia, nuevo As EstadoIncidencia, esperado As Boolean)
        Assert.Equal(esperado, ServicioIncidencias.TransicionPermitida(actual, nuevo))
    End Sub

    ' ---------- Consulta y baja ----------

    <Fact>
    Public Sub Obtener_una_incidencia_inexistente_lanza_no_encontrado()
        Assert.Throws(Of ExcepcionNoEncontrado)(Sub() _servicio.ObtenerPorId(999))
    End Sub

    <Fact>
    Public Sub No_se_puede_eliminar_una_incidencia_en_progreso()
        Dim creada As Incidencia = _servicio.Crear(CrearSolicitudValida())
        _servicio.Asignar(creada.Id, "Carlos Ruiz")
        _servicio.CambiarEstado(creada.Id, EstadoIncidencia.EnProgreso)

        Assert.Throws(Of ExcepcionReglaNegocio)(Sub() _servicio.Eliminar(creada.Id))
    End Sub

    <Fact>
    Public Sub Eliminar_una_incidencia_abierta_la_quita_del_repositorio()
        Dim creada As Incidencia = _servicio.Crear(CrearSolicitudValida())

        _servicio.Eliminar(creada.Id)

        Assert.Null(_repositorio.ObtenerPorId(creada.Id))
    End Sub

    ' ---------- Resumen y SLA ----------

    <Fact>
    Public Sub Resumen_cuenta_por_estado_y_calcula_promedio_de_resolucion()
        Dim primera As Incidencia = _servicio.Crear(CrearSolicitudValida())
        _servicio.Crear(CrearSolicitudValida())
        _servicio.Asignar(primera.Id, "Carlos Ruiz")
        _servicio.CambiarEstado(primera.Id, EstadoIncidencia.EnProgreso)
        _ahora = _ahora.AddHours(2)
        _servicio.CambiarEstado(primera.Id, EstadoIncidencia.Resuelta)

        Dim resumen As ResumenIncidencias = _servicio.ObtenerResumen()

        Assert.Equal(2, resumen.Total)
        Assert.Equal(1, resumen.Abiertas)
        Assert.Equal(1, resumen.Resueltas)
        Assert.Equal(0, resumen.EnProgreso)
        Assert.Equal(2.0, resumen.PromedioHorasResolucion)
    End Sub

    <Fact>
    Public Sub Resumen_marca_como_vencida_la_incidencia_que_supera_su_sla()
        Dim solicitud As SolicitudNuevaIncidencia = CrearSolicitudValida()
        solicitud.Prioridad = NivelPrioridad.Critica
        _servicio.Crear(solicitud)

        Assert.Equal(0, _servicio.ObtenerResumen().Vencidas)

        _ahora = _ahora.AddHours(5)

        Assert.Equal(1, _servicio.ObtenerResumen().Vencidas)
    End Sub

    <Theory>
    <InlineData(NivelPrioridad.Critica, 4)>
    <InlineData(NivelPrioridad.Alta, 8)>
    <InlineData(NivelPrioridad.Media, 24)>
    <InlineData(NivelPrioridad.Baja, 72)>
    Public Sub Horas_objetivo_segun_prioridad(prioridad As NivelPrioridad, horas As Integer)
        Assert.Equal(horas, PoliticaNivelServicio.HorasObjetivo(prioridad))
    End Sub

    <Fact>
    Public Sub Una_incidencia_resuelta_nunca_esta_vencida()
        Dim elemento As New Incidencia() With {
            .Prioridad = NivelPrioridad.Critica,
            .Estado = EstadoIncidencia.Resuelta,
            .FechaCreacion = _ahora.AddDays(-30)
        }

        Assert.False(PoliticaNivelServicio.EstaVencida(elemento, _ahora))
    End Sub

End Class
