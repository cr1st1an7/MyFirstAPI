// ----------------- CARGAR VISTAS PARCIALES -----------------
async function cargarVista(controlador, vista, id = 0) {
    let url = `/${controlador}/${vista}`;
    if (id != 0) url += `?id=${id}`;

    try {
        const resp = await fetch(url);
        if (!resp.ok) throw new Error(`Error al cargar la vista: ${resp.status}`);
        const html = await resp.text();
        document.getElementById('contenido-dinamico').innerHTML = html;
    } catch (err) {
        console.error(err);
        document.getElementById('contenido-dinamico').innerHTML = "<p>Error al cargar la vista.</p>";
    }
}

// ----------------- ENVIAR FORMULARIOS PARCIALES UNIFICADO -----------------
async function enviarFormularioUnificado(event) {
    event.preventDefault();

    const form = event.target;

    // Obtenemos info del formulario usando atributos data-*
    const controlador = form.dataset.controller;
    const accion = form.dataset.action;
    const vistaRetorno = form.dataset.returnview;
    const formData = new FormData(form);

    try {
        const resp = await fetch(`/${controlador}/${accion}`, {
            method: "POST",
            body: formData
        });

        if (resp.ok) {
            // Si la vista de retorno existe, la cargamos
            if (vistaRetorno) cargarVista(controlador, vistaRetorno);
        } else {
            const error = await resp.text();
            alert("Error: " + error);
        }
    } catch (err) {
        console.error(err);
        alert("Error al enviar el formulario.");
    }
}