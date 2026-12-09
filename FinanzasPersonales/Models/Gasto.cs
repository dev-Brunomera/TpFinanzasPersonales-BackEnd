namespace FinanzasPersonales.Models
{
    // ENTIDAD: representa la tabla "Gastos" de la base de datos.
    public class Gasto
    {
        public int Id { get; set; }                       // Clave primaria (PK)

        public string Descripcion { get; set; } = string.Empty;

        public decimal Monto { get; set; }                // decimal es el tipo correcto para dinero

        public DateTime Fecha { get; set; }

        // Clave foránea (FK): indica a qué categoría pertenece este gasto
        public int CategoriaId { get; set; }

        // Propiedad de navegación: cada gasto pertenece a UNA categoría
        public Categoria? Categoria { get; set; }
    }
}
