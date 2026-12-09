namespace FinanzasPersonales.DTOs
{
    // DTO para la pantalla de inicio (resumen / dashboard)
    public class ResumenDto
    {
        public decimal TotalGastado { get; set; }
        public decimal TotalMesActual { get; set; }
        public int CantidadGastos { get; set; }
        public List<TotalPorCategoriaDto> TotalesPorCategoria { get; set; } = new List<TotalPorCategoriaDto>();
        public List<GastoDto> UltimosGastos { get; set; } = new List<GastoDto>();
    }

    public class TotalPorCategoriaDto
    {
        public string Categoria { get; set; } = string.Empty;
        public decimal Total { get; set; }
        public decimal Porcentaje { get; set; }
    }
}
