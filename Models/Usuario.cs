using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ejemplolic.Models
{
    [Table("Usuarios")]
    public class Usuario
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es requerido")]
        [StringLength(100)]
        [Display(Name = "Nombre Completo")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El email es requerido")]
        [EmailAddress(ErrorMessage = "Email inválido")]
        [StringLength(100)]
        [Display(Name = "Correo Electrónico")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es requerida")]
        [StringLength(100)]
        [Display(Name = "Contraseña")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "La edad es requerida")]
        [Range(1, 120, ErrorMessage = "Edad inválida")]
        [Display(Name = "Edad")]
        public int Edad { get; set; }

        [Display(Name = "Ciudad")]
        public string Ciudad { get; set; } = "no especificada";

        // FK hacia Rol
        [Display(Name = "Rol")]
        public int IdRol { get; set; } = 3;   // 3 = Cliente por defecto

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        // Navegación
        [ForeignKey("IdRol")]
        public Rol? Rol { get; set; }
    }
}