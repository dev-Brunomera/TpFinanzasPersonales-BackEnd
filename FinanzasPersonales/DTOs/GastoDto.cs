using System.ComponentModel.DataAnnotations;

namespace FinanzasPersonales.DTOs
{
    // DTO de Gasto: lo usan las vistas (listado, formulario de alta/edición, detalle).
    public class GastoDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "La descripción es obligatoria")]
        [StringLength(100, ErrorMessage = "La descripción no puede superar los 100 caracteres")]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; } = string.Empty;

        [Required(ErrorMessage = "El monto es obligatorio")]
        [Range(0.01, 100000000, ErrorMessage = "El monto debe ser mayor a 0")]
        public decimal Monto { get; set; }

        [Required(ErrorMessage = "La fecha es obligatoria")]
        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; } = DateTime.Today;

        [Range(1, int.MaxValue, ErrorMessage = "Tenés que elegir una categoría")]
        [Display(Name = "Categoría")]
        public int CategoriaId { get; set; }

        // Sólo para mostrar el nombre de la categoría en las vistas
        [Display(Name = "Categoría")]
        public string? CategoriaNombre { get; set; }
    }
}
