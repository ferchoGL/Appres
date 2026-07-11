namespace Appres.Models
{
    public class PaginacionViewModel
    {
        public int Pagina { get; set; } = 1;
        
        private int recordsPorPagina = 3;
        private int recordsPorPaginaMax = 50;

        /// <summary>
        /// Número de registros por página solicitado.
        /// </summary>
        /// <remarks>
        /// - Contiene una protección interna que limita el valor máximo a <c>recordsPorPaginaMax</c>, evitando que se soliciten
        ///   páginas demasiado grandes que puedan afectar al rendimiento.
        /// - El llamador debe garantizar que el valor tenga sentido en el contexto (por ejemplo, mayor que cero) para evitar comportamientos inesperados
        ///   en cálculos posteriores que dependan de este valor.
        /// </remarks>
        public int RecordsPorPagina
        {
            get
            {
                return recordsPorPagina;
            }
            set
            {
                recordsPorPagina = (value > recordsPorPaginaMax) ? recordsPorPaginaMax : value;
            }
        }
        /// <summary>
        /// Calcula el número de registros a saltar para obtener la página solicitada (OFFSET).
        /// </summary>
        public int SaltoRecords => RecordsPorPagina * (Pagina - 1);


    }
}
