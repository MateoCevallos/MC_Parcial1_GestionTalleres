using System.ComponentModel.DataAnnotations;

namespace MC_Parcial1_GestionTalleres.Models
{
    public class ParticipanteModel
    {
        [Key]
        public int ParticipanteId { get; set; }

        [Display(Name = "Nombre del Participante")]
        [MaxLength(100, ErrorMessage = "El máximo número de caracteres es 100")]
        [Required(ErrorMessage = "El campo es requerido")]
        public string nombre { get; set; }

        [Display(Name = "Apellido del Participante")]
        [MaxLength(100, ErrorMessage = "El máximo número de caracteres es 100")]
        [Required(ErrorMessage = "El campo es requerido")]
        public string apellido { get; set; }

        [Display(Name = "Correo Electrónico")]
        [EmailAddress(ErrorMessage = "El correo electrónico no es válido")]
        [Required(ErrorMessage = "El campo es requerido")]
        public string email { get; set; }

        [Display(Name = "Teléfono")]
        [Required(ErrorMessage = "El campo es requerido")]
        [MaxLength(17, ErrorMessage = "El máximo número de caracteres es 17")]
        [MinLength(9, ErrorMessage = "El mínimo número de caracteres es 9")]
        public string telefono { get; set; }
    }
}
