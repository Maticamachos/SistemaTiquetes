using System.ComponentModel.DataAnnotations;

namespace MVC.Models
{
    public class RegistroViewModel
    {
        [Required(ErrorMessage = "Ingresá tu nombre.")]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "Ingresá tu primer apellido.")]
        [StringLength(100)]
        [Display(Name = "Primer apellido")]
        public string PrimerApellido { get; set; }

        [Required(ErrorMessage = "Ingresá tu segundo apellido.")]
        [StringLength(100)]
        [Display(Name = "Segundo apellido")]
        public string SegundoApellido { get; set; }

        [Required(ErrorMessage = "Ingresá tu correo.")]
        [EmailAddress(ErrorMessage = "Ingresá un correo válido.")]
        [StringLength(100)]
        public string Correo { get; set; }

        [Required(ErrorMessage = "Ingresá una contraseña.")]
        [StringLength(256, MinimumLength = 12,
            ErrorMessage = "La contraseña debe tener entre 12 y 256 caracteres.")]
        [Display(Name = "Contraseña")]
        public string Contrasena { get; set; }

        [Required(ErrorMessage = "Confirmá tu contraseña.")]
        [Compare("Contrasena", ErrorMessage = "Las contraseñas deben coincidir.")]
        [Display(Name = "Confirmar contraseña")]
        public string ConfirmarContrasena { get; set; }
    }
}