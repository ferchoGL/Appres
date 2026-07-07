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