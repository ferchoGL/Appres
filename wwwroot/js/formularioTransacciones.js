/**
 * Inicializa el comportamiento del formulario de transacciones.
 * - Llama vía POST a la URL `urlObtenerCategorias` que expone el backend (en este proyecto el controlador
 *   `TransaccionesController.ObtenerCategorias([FromBody] TipoOperacionModel tipoOperacion)`).
 * - El endpoint espera recibir en el body un valor que represente el tipo de operación (ej. enum `TipoOperacionModel`)
 *   y devuelve un JSON con las opciones de categoría (se espera una colección con propiedades `value` y `text`,
 *   equivalente a `SelectListItem` en MVC).
 * - El código establece la cabecera `Content-Type: application/json`. Asegúrate de serializar correctamente el body
 *   en el servidor/cliente si cambias el tipo de dato enviado.
 *
 * Consideraciones de seguridad:
 * - Si el servidor requiere token antiforgery para llamadas POST desde JavaScript, es necesario enviar el token
 *   (por ejemplo en una cabecera) junto con la petición fetch.
 *
 * Uso:
 * - Llamar a `inicializarFormularioTransacciones('/Usuarios/ObtenerCategorias')` desde la vista después de cargar el DOM.
 */
function inicializarFormularioTransacciones(urlObtenerCategorias) {
    $("#TipoTransaccionId").change(async function () {
        const tipoTransaccionId = $(this).val();
        const respuesta = await fetch(urlObtenerCategorias, { method: 'POST', body: tipoTransaccionId, headers: { 'Content-Type': 'application/json' } });
        const json = await respuesta.json();
        const opciones = json.map(categoria => `<option value="${categoria.value}">${categoria.text}</option>`);
        $("#CategoriaId").html(opciones);
        console.log(json);
    });
};