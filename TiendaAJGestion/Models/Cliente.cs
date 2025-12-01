using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TiendaAJGestion.Models
{
    public class Cliente
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Nombre { get; set; }

        [Required, Range(0, int.MaxValue)]
        public int DNI { get; set; }

        [Required, Range(0, int.MaxValue)]
        public int Telefono { get; set; }

        [Required, StringLength(100)]
        public string Direccion { get; set; }

        public ICollection<Venta> Ventas { get; set; }
    }
}
