using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TiendaAJGestion.Models
{
    public class Boleta
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public DateTime Fecha { get; set; }

        [Required, Range(0, int.MaxValue)]
        public decimal Total { get; set; }

        [ForeignKey("Venta")]
        public int VentaId { get; set; }

        public Venta Venta { get; set; }
    }
}
