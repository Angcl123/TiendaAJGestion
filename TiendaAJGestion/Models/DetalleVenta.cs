using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TiendaAJGestion.Models
{
    public class DetalleVenta
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required, Range(0, int.MaxValue)]
        public int Cantidad { get; set; }

        [Required, Range(0, int.MaxValue)]
        public decimal Total { get; set; }

        [ForeignKey("Producto")]
        public int ProductoId { get; set; }

        public Producto Producto { get; set; }

        [ForeignKey("Venta")]
        public int VentaId { get; set; }

        public Venta Venta { get; set; }
    }
}
