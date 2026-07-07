namespace Appres.Models
{
    public class PaginacionViewModel
    {
        public int Pagina { get; set; } = 1;
        
        private int recordsPorPagina = 3;
        private int recordsPorPaginaMax = 50;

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

        public int SaltoRecords => RecordsPorPagina * (Pagina - 1);


    }
}
