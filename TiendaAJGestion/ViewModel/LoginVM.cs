using System.ComponentModel.DataAnnotations;

namespace TiendaAJGestion.ViewModel
{
    public class LoginVM
    {
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "Formato de correo inválido.")]
        public string Correo { get; set; }
        public string Contraseña { get; set; }
        public int RolID { get; set; }
    }
}
