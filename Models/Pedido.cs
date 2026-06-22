using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ejemplolic.Models
{
    [Table("Pedido")]
    public class Pedido
    {
        [Key]
        public int IdPedido { get; set; }

        [Required]
        public int UsuarioId { get; set; }

        [Required]
        [Display(Name = "Total Productos")]
        public int TotalProducto { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "Monto Total")]
        public decimal MontoTotal { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Contacto")]
        public string Contacto { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Display(Name = "ID Transacción")]
        public string IdTransaccion { get; set; } = string.Empty;

        public DateTime FechaPedido { get; set; } = DateTime.Now;

        // Navegación
        [ForeignKey("UsuarioId")]
        public Usuario? Usuario { get; set; }

        public ICollection<DetallePedido> Detalles { get; set; } = new List<DetallePedido>();
    }
}