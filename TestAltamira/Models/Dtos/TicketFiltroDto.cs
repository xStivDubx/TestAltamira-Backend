namespace TestAltamira.Models.Dtos
{
    public class TicketFiltroDto
    {

        public string? Estado { get; set; }
        public int? IdAplicacion { get; set; }
        public string? Prioridad { get; set; }
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }

        public int Pagina { get; set; } = 1;
        public int TamanoPagina { get; set; } = 10;

        public string? OrdenarPor { get; set; } = "IdTicket";
        public string? DireccionOrden { get; set; } = "asc";
    }
}
