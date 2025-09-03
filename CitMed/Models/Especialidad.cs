using System.ComponentModel.DataAnnotations;

namespace CitMed.Models
{
    public class Especialidad
    {
        [Key]
        public int id_especialidad { get; set; }
        [Required(ErrorMessage = "El nombre de la especialidad es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre de la especialidad no puede exceder 100 caracteres")]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "La descripción no puede exceder 500 caracteres")]
        public string? Descripcion { get; set; }

        [Required]
        public bool Estado { get; set; } = true;

        public virtual ICollection<Empleado> Empleados { get; set; } = new List<Empleado>();
    }
}
