using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CitMed.Models
{
    public class HistorialMedico
    {
        [Key]
        public int id_historial { get; set; }

        [Required]
        [ForeignKey("Paciente")]
        public int id_paciente { get; set; }

        [Required]
        [StringLength(500)]
        public string Notas { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Tratamientos { get; set; } = string.Empty;

        [Required]
        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        //Relacion uno a uno
        public virtual Paciente? Paciente { get; set; }
    }
}
