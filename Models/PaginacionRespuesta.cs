namespace Appres.Models
{
    public class PaginacionRespuesta
    {
        public int Pagina { get; set; } = 1;
        public int RecordsPorPagina { get; set; }
        public int CantidadTotalRecords { get; set;}
        public int CantidadTotalPaginas => (int)Math.Ceiling((double)CantidadTotalRecords / RecordsPorPagina);
        /// <summary>
        /// URL base utilizada para construir enlaces de paginación desde la vista.
        /// </summary>
        /// <remarks>
        /// Suele generarse mediante <c>Url.Action()</c> o similares en el controlador para preservar la ruta y los parámetros.
        /// </remarks>
        public string BaseURL { get; set; }
    }

    public class PaginacionRespuesta<T> : PaginacionRespuesta
    {
        public IEnumerable<T> Elementos { get; set; }
    }

}
