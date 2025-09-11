using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CitMed.Models
{
    [Table("Cita")]
    public class Cita
    {
        [Key]
        public int id_cita { get; set; }

        [Required]
        [ForeignKey("Paciente")]
        public int id_paciente { get; set; }

        [Required]
        [ForeignKey("Empleado")]
        public int id_empleado { get; set; } //Medico

        [Required]
        public DateTime Fecha { get; set; }

        [Required]
        [StringLength(20)]
        public string Estado { get; set; } = "Pendiente";

        [StringLength(500)]
        public string? Motivo { get; set; }

        //Propiedades de navegacion
        public virtual Paciente Paciente { get; set; } = null!;
        public virtual Empleado Empleado { get; set; } = null!;
    }
}
