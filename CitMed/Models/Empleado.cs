using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CitMed.Models
{
    public class Empleado
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Los nombres son obligatorios")]
        [StringLength(100, ErrorMessage = "Los nombres no pueden exceder 100 caracteres")]
        public string Nombres { get; set; } = string.Empty;

        [Required(ErrorMessage = "Los apellidos son obligatorios")]
        [StringLength(100, ErrorMessage = "Los apellidos no pueden exceder 100 caracteres")]
        public string Apellidos { get; set; } = string.Empty;

        [Required(ErrorMessage = "El genero es obligatorio")]
        [StringLength(1)]
        public string Genero { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha de nacimiento es obligatoria")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de Nacimiento")]
        public DateTime FechaNacimiento { get; set; }

        [Required(ErrorMessage = "El DUI es obligatorio")]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "El DUI debe tener exactamente 10 caracteres ")]
        [RegularExpression(@"^\d{8}-\d{1}$", ErrorMessage = "Formato de DUI invalido (########-#)")]
        public string DUI { get; set; } = string.Empty;

        [Required(ErrorMessage = "El NIT es obligatorio")]
        [StringLength(17, MinimumLength = 17, ErrorMessage = "El NIT debe tener exactamente 17 caracteres ")]
        [RegularExpression(@"^\d{4}-\d{6}-\d{3}-\d{1}$" ,ErrorMessage = "Formato de NIT inválido (####-######-###-#)")]
        public string NIT { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "El formato del correo es invalido")]
        [StringLength(100)]
        public string Correo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La dirrecion es obligatoria")]
        [StringLength(200)]
        public string Direccion { get; set; } = string.Empty;

        [Required]
        public bool Estado { get; set; } = true;


        [Required]
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        public DateTime? FechaActualizacion { get; set; }

        //Propiedades de navegación
        public virtual Credencial? Credencial { get; set; }
        public virtual ICollection<TokenRecuperacion> TokenRecuperacion { get; set; } = new List<TokenRecuperacion>();

        //Propiedas calculadas 
        [NotMapped]
        public string NombreCompleto => $"{Nombres} {Apellidos}";

        [NotMapped]
        public int Edad
        {
            get
            {
                var today = DateTime.Today;
                var age = today.Year - FechaNacimiento.Year;
                if (FechaNacimiento.Date > today.AddYears(-age)) age--;
                return age;
            }
        }

    }
}
