"use strict";

// Etiquetas legibles para los valores que devuelve la API.
const etiquetasEstado = {
  Abierta: "Abierta",
  EnProgreso: "En progreso",
  Resuelta: "Resuelta",
  Cerrada: "Cerrada"
};
const etiquetasPrioridad = { Baja: "Baja", Media: "Media", Alta: "Alta", Critica: "Crítica" };

// Debe coincidir con las reglas de ServicioIncidencias.TransicionPermitida.
const transicionesPermitidas = {
  Abierta: ["EnProgreso"],
  EnProgreso: ["Resuelta", "Abierta"],
  Resuelta: ["Cerrada", "EnProgreso"],
  Cerrada: []
};

const horasObjetivo = { Critica: 4, Alta: 8, Media: 24, Baja: 72 };

const elementos = {
  mensaje: document.getElementById("mensaje"),
  resumen: document.getElementById("resumen"),
  cuerpoTabla: document.getElementById("cuerpoTabla"),
  sinResultados: document.getElementById("sinResultados"),
  formularioFiltros: document.getElementById("formularioFiltros"),
  filtroTexto: document.getElementById("filtroTexto"),
  filtroEstado: document.getElementById("filtroEstado"),
  filtroPrioridad: document.getElementById("filtroPrioridad"),
  botonLimpiar: document.getElementById("botonLimpiar"),
  formularioNueva: document.getElementById("formularioNueva"),
  dialogoAsignar: document.getElementById("dialogoAsignar"),
  formularioAsignar: document.getElementById("formularioAsignar"),
  asignarNombre: document.getElementById("asignarNombre"),
  botonCancelarAsignar: document.getElementById("botonCancelarAsignar")
};

let identificadorParaAsignar = null;

/** Llama a la API y traduce los errores ProblemDetails a mensajes legibles. */
async function solicitarApi(ruta, opciones) {
  const respuesta = await fetch(ruta, opciones);
  if (!respuesta.ok) {
    let detalle = `Error ${respuesta.status}`;
    try {
      const problema = await respuesta.json();
      if (problema && problema.detail) detalle = problema.detail;
      else if (problema && problema.title) detalle = problema.title;
    } catch (_) {
      // La respuesta no tenía cuerpo JSON; se conserva el mensaje genérico.
    }
    throw new Error(detalle);
  }
  if (respuesta.status === 204) return null;
  return respuesta.json();
}

function enviarJson(metodo, cuerpo) {
  return {
    method: metodo,
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(cuerpo)
  };
}

function mostrarMensaje(texto, tipo) {
  elementos.mensaje.textContent = texto;
  elementos.mensaje.className = `mensaje ${tipo}`;
  elementos.mensaje.hidden = false;
  window.clearTimeout(mostrarMensaje.temporizador);
  mostrarMensaje.temporizador = window.setTimeout(() => { elementos.mensaje.hidden = true; }, 6000);
}

function formatearFecha(texto) {
  // La API devuelve fechas UTC; si llegan sin zona horaria se interpretan como UTC.
  const fecha = new Date(/[zZ]|[+-]\d\d:\d\d$/.test(texto) ? texto : `${texto}Z`);
  return fecha.toLocaleString("es-MX", { dateStyle: "short", timeStyle: "short" });
}

function estaVencida(incidencia) {
  if (incidencia.estado === "Resuelta" || incidencia.estado === "Cerrada") return false;
  const texto = incidencia.fechaCreacion;
  const creada = new Date(/[zZ]|[+-]\d\d:\d\d$/.test(texto) ? texto : `${texto}Z`);
  const horas = (Date.now() - creada.getTime()) / 3600000;
  return horas > horasObjetivo[incidencia.prioridad];
}

function crearElemento(etiqueta, texto, clase) {
  const elemento = document.createElement(etiqueta);
  if (texto !== undefined) elemento.textContent = texto;
  if (clase) elemento.className = clase;
  return elemento;
}

/* ---------- Resumen ---------- */

async function cargarResumen() {
  const resumen = await solicitarApi("/api/incidencias/resumen");
  const tarjetas = [
    ["Total", resumen.total],
    ["Abiertas", resumen.abiertas],
    ["En progreso", resumen.enProgreso],
    ["Resueltas", resumen.resueltas],
    ["Cerradas", resumen.cerradas],
    ["Vencidas", resumen.vencidas, resumen.vencidas > 0],
    ["Horas promedio de resolución", resumen.promedioHorasResolucion]
  ];
  elementos.resumen.replaceChildren(...tarjetas.map(([etiqueta, valor, alerta]) => {
    const tarjeta = crearElemento("div", undefined, alerta ? "tarjeta alerta" : "tarjeta");
    tarjeta.append(crearElemento("div", String(valor), "valor"), crearElemento("div", etiqueta, "etiqueta"));
    return tarjeta;
  }));
}

/* ---------- Lista ---------- */

function construirConsulta() {
  const parametros = new URLSearchParams();
  const texto = elementos.filtroTexto.value.trim();
  if (texto) parametros.set("texto", texto);
  if (elementos.filtroEstado.value) parametros.set("estado", elementos.filtroEstado.value);
  if (elementos.filtroPrioridad.value) parametros.set("prioridad", elementos.filtroPrioridad.value);
  const consulta = parametros.toString();
  return consulta ? `?${consulta}` : "";
}

function crearBoton(texto, clase, alHacerClic) {
  const boton = crearElemento("button", texto, `pequeno ${clase}`.trim());
  boton.type = "button";
  boton.addEventListener("click", alHacerClic);
  return boton;
}

function crearFila(incidencia) {
  const fila = document.createElement("tr");

  const celdaPrioridad = document.createElement("td");
  celdaPrioridad.append(crearElemento("span", etiquetasPrioridad[incidencia.prioridad], `insignia ${incidencia.prioridad}`));

  const celdaEstado = document.createElement("td");
  celdaEstado.append(document.createTextNode(etiquetasEstado[incidencia.estado]));
  if (estaVencida(incidencia)) celdaEstado.append(crearElemento("div", "Vencida", "vencida"));

  const celdaAcciones = crearElemento("td", undefined, "acciones-celda");
  if (incidencia.estado !== "Cerrada") {
    celdaAcciones.append(crearBoton("Asignar", "secundario", () => abrirDialogoAsignar(incidencia.id)));
  }
  for (const destino of transicionesPermitidas[incidencia.estado]) {
    celdaAcciones.append(crearBoton(`→ ${etiquetasEstado[destino]}`, "secundario", () => cambiarEstado(incidencia.id, destino)));
  }
  if (incidencia.estado !== "EnProgreso") {
    celdaAcciones.append(crearBoton("Eliminar", "peligro", () => eliminar(incidencia.id)));
  }

  fila.append(
    crearElemento("td", String(incidencia.id)),
    crearElemento("td", incidencia.titulo),
    celdaPrioridad,
    celdaEstado,
    crearElemento("td", incidencia.solicitante),
    crearElemento("td", incidencia.responsable || "—"),
    crearElemento("td", formatearFecha(incidencia.fechaCreacion)),
    celdaAcciones
  );
  return fila;
}

async function cargarIncidencias() {
  const incidencias = await solicitarApi(`/api/incidencias${construirConsulta()}`);
  elementos.cuerpoTabla.replaceChildren(...incidencias.map(crearFila));
  elementos.sinResultados.hidden = incidencias.length > 0;
}

async function actualizarTodo() {
  await Promise.all([cargarResumen(), cargarIncidencias()]);
}

/** Ejecuta una acción, muestra errores y refresca la pantalla. */
async function ejecutar(accion, mensajeOk) {
  try {
    await accion();
    if (mensajeOk) mostrarMensaje(mensajeOk, "ok");
    await actualizarTodo();
  } catch (error) {
    mostrarMensaje(error.message, "error");
  }
}

/* ---------- Acciones ---------- */

function cambiarEstado(id, estado) {
  return ejecutar(
    () => solicitarApi(`/api/incidencias/${id}/estado`, enviarJson("PUT", { estado })),
    `Incidencia ${id} actualizada a «${etiquetasEstado[estado]}».`
  );
}

function eliminar(id) {
  if (!window.confirm(`¿Eliminar la incidencia ${id}? Esta acción no se puede deshacer.`)) return;
  return ejecutar(
    () => solicitarApi(`/api/incidencias/${id}`, { method: "DELETE" }),
    `Incidencia ${id} eliminada.`
  );
}

function abrirDialogoAsignar(id) {
  identificadorParaAsignar = id;
  elementos.asignarNombre.value = "";
  elementos.dialogoAsignar.showModal();
  elementos.asignarNombre.focus();
}

/* ---------- Eventos ---------- */

elementos.formularioFiltros.addEventListener("submit", (evento) => {
  evento.preventDefault();
  ejecutar(cargarIncidencias);
});

elementos.botonLimpiar.addEventListener("click", () => {
  elementos.formularioFiltros.reset();
  ejecutar(cargarIncidencias);
});

elementos.formularioNueva.addEventListener("submit", (evento) => {
  evento.preventDefault();
  const solicitud = {
    titulo: document.getElementById("nuevaTitulo").value,
    descripcion: document.getElementById("nuevaDescripcion").value,
    prioridad: document.getElementById("nuevaPrioridad").value,
    solicitante: document.getElementById("nuevaSolicitante").value
  };
  ejecutar(async () => {
    const creada = await solicitarApi("/api/incidencias", enviarJson("POST", solicitud));
    elementos.formularioNueva.reset();
    return creada;
  }, "Incidencia registrada.");
});

elementos.formularioAsignar.addEventListener("submit", () => {
  const id = identificadorParaAsignar;
  const responsable = elementos.asignarNombre.value;
  ejecutar(
    () => solicitarApi(`/api/incidencias/${id}/asignacion`, enviarJson("PUT", { responsable })),
    `Incidencia ${id} asignada.`
  );
});

elementos.botonCancelarAsignar.addEventListener("click", () => elementos.dialogoAsignar.close());

ejecutar(async () => { /* carga inicial */ });
