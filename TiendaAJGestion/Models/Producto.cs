using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TiendaAJGestion.Models
{
    public class Producto
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Nombre { get; set; }

        [Required, Range(0, int.MaxValue)]
        public decimal Precio { get; set; }

        [Required, Range(0, int.MaxValue)]
        public int Stock { get; set; }

        [ForeignKey("Proveedor")]
        public int ProveedorId { get; set; }

        public Proveedor Proveedor { get; set; }

        public ICollection<DetalleVenta> DetalleVentas { get; set; }
    }
}
