using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TiendaAJGestion.Models
{
    public class Venta
    {

        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required, Range(0, int.MaxValue)]
        public decimal Total { get; set; }

        [Required]
        public DateTime Fecha { get; set; }


        [ForeignKey("Cliente")]
        public int ClienteId { get; set; }

        public Cliente Cliente { get; set; }

        [ForeignKey("Usuario")]
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; }

        public Boleta Boleta { get; set; }

        public ICollection<DetalleVenta> Detalles { get; set; }
    }
}
