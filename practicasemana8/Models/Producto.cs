using System.ComponentModel.DataAnnotations;

namespace practicasemana8.Models
{
    public class Producto
    {

        public int Id { get; set; }


        [Required]
        [StringLength(30, ErrorMessage = "El nombre no puede tener más de 30 caracteres.")]
        public string Name { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser un número positivo.")]
        public decimal Price { get; set; }

    }
}
