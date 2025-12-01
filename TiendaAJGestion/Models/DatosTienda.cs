using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TiendaAJGestion.Models
{
    public class DatosTienda
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string RUC { get; set; }

        [Required, StringLength(100)]
        public string Nombre { get; set; }

        [Required, StringLength(100)]
        public string Direccion { get; set; }

        [Required, Range(0, int.MaxValue)]
        public int Telefono { get; set; }

        public ICollection<Usuario> Usuarios { get; set; }
    }
}
