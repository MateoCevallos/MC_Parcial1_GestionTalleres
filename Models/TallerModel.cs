using System.ComponentModel.DataAnnotations;

namespace MC_Parcial1_GestionTalleres.Models
{
    public class TallerModel
    {
        [Key]
        public int TallerId { get; set; }

        [Display(Name = "Nombre del Taller")]
        [MaxLength(100, ErrorMessage = "El máximo número de caracteres es 100")]
        [Required(ErrorMessage = "El campo es requerido")]
        public string nombre { get; set; }

        [Display(Name = "Descripción")]
        [Required(ErrorMessage = "El campo es requerido")]
        public string descripcion { get; set; }

        [Display(Name = "Fecha")]
        [Required(ErrorMessage = "El campo es requerido")]
        public DateTime fecha { get; set; }

        [Display(Name = "Ubicación")]
        [MaxLength(150, ErrorMessage = "El máximo número de caracteres es 150")]
        [Required(ErrorMessage = "El campo es requerido")]
        public string ubicacion { get; set; }
    }
}
