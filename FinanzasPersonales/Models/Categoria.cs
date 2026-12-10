namespace FinanzasPersonales.Models
{
 
    public class Categoria
    {
        public int Id { get; set; }                       

        public string Nombre { get; set; } = string.Empty;

        public string? Descripcion { get; set; }          // El ? indica que puede ser null 

        // una categoría tiene MUCHOS gastos
        public List<Gasto> Gastos { get; set; } = new List<Gasto>();
    }
}
