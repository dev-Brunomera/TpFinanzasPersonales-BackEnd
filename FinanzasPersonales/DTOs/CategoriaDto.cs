using System.ComponentModel.DataAnnotations;

namespace FinanzasPersonales.DTOs
{
 
    public class CategoriaDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(50, ErrorMessage = "El nombre no puede superar los 50 caracteres")]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(200, ErrorMessage = "La descripción no puede superar los 200 caracteres")]
        [Display(Name = "Descripción")]
        public string? Descripcion { get; set; }

        // Estos datos NO existen en la tabla, los calculamos para mostrarlos en pantalla
        [Display(Name = "Cantidad de gastos")]
        public int CantidadGastos { get; set; }

        [Display(Name = "Total gastado")]
        public decimal TotalGastado { get; set; }
    }
}
