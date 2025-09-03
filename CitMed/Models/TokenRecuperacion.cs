using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CitMed.Models
{
    public class TokenRecuperacion
    {
        [Key]
        public int IdToken { get; set; }

        [Required]
        [ForeignKey("Empleado")]
        public int IdEmpleado { get; set; }

        [Required]
        [StringLength(6)]
        public string TokenCodigo { get; set; } = string.Empty;

        [Required]
        public DateTime FechaExpiracion { get; set; }

        [Required]
        public bool Usado { get; set; } = false;

        [Required]
        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public DateTime? FechaUso { get; set; }

        [StringLength(45)] // Para IPv6
        public string? DireccionIP { get; set; }

        // Propiedad de navegación
        public virtual Empleado Empleado { get; set; } = null!;

        // Métodos de utilidad
        [NotMapped]
        public bool EstaVigente => !this.Usado && DateTime.Now <= this.FechaExpiracion;

        [NotMapped]
        public bool HaExpirado => DateTime.Now > this.FechaExpiracion;

        [NotMapped]
        public TimeSpan TiempoRestante => this.FechaExpiracion > DateTime.Now
            ? this.FechaExpiracion - DateTime.Now
            : TimeSpan.Zero;
    }
}
