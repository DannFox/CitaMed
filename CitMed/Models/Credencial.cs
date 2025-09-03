using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CitMed.Models
{

    public class Credencial
    {
        [Key]
        public int IdCredencial { get; set; }

        [Required]
        [ForeignKey("Empleado")]
        public int IdEmpleado { get; set; }

        [Required]
        [StringLength(255)]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string PasswordSalt { get; set; } = string.Empty;

        [Required]
        public DateTime FechaUltimoCambio { get; set; } = DateTime.Now;

        [Required]
        public int IntentosFallidos { get; set; } = 0;

        public DateTime? BloqueadoHasta { get; set; }

        [Required]
        public bool RequiereCambioPassword { get; set; } = false;

        // Propiedad de navegación
        public virtual Empleado Empleado { get; set; } = null!;

        // Métodos de utilidad
        [NotMapped]
        public bool EstaBloqueado => BloqueadoHasta.HasValue && BloqueadoHasta.Value > DateTime.Now;

        [NotMapped]
        public bool RequiereActualizacionPassword
        {
            get
            {
                // Requiere cambio si han pasado más de 90 días
                var diasSinCambio = (DateTime.Now - FechaUltimoCambio).Days;
                return RequiereCambioPassword || diasSinCambio > 90;
            }
        }
    }
}
