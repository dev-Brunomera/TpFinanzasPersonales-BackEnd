namespace FinanzasPersonales.Models
{
    // ENTIDAD: representa la tabla "Categorias" de la base de datos.
    // Una categoría agrupa muchos gastos (ej: Comida, Transporte, Servicios).
    public class Categoria
    {
        public int Id { get; set; }                       // Clave primaria (PK)

        public string Nombre { get; set; } = string.Empty;

        public string? Descripcion { get; set; }          // El "?" indica que puede ser null (es opcional)

        // Propiedad de navegación: una categoría tiene MUCHOS gastos (relación 1 a N)
        public List<Gasto> Gastos { get; set; } = new List<Gasto>();
    }
}
