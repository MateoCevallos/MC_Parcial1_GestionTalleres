using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MC_Parcial1_GestionTalleres.Models
{
    public class InscripcionModel
    {
        [Key]
        public int InscripcionId { get; set; }

        [Display(Name = "Taller")]
        [Required(ErrorMessage = "El campo es requerido")]
        public int TallerId { get; set; }

        [ForeignKey("TallerId")]
        public TallerModel? Taller { get; set; }

        [Display(Name = "Participante")]
        [Required(ErrorMessage = "El campo es requerido")]
        public int ParticipanteId { get; set; }

        [ForeignKey("ParticipanteId")]
        public ParticipanteModel? Participante { get; set; }

        [Display(Name = "Fecha de Inscripción")]
        [Required(ErrorMessage = "El campo es requerido")]
        public DateTime fecha_inscripcion { get; set; }
    }
}