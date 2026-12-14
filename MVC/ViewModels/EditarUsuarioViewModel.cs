using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace MVC.ViewModels
{
    public class EditarUsuarioViewModel
    {
        public int UsuarioId { get; set; }

        [Required(ErrorMessage = "Ingrese el nombre.")]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "Ingrese el primer apellido.")]
        [StringLength(100)]
        [Display(Name = "Primer apellido")]
        public string PrimerApellido { get; set; }

        [Required(ErrorMessage = "Ingrese el segundo apellido.")]
        [StringLength(100)]
        [Display(Name = "Segundo apellido")]
        public string SegundoApellido { get; set; }

        [Required(ErrorMessage = "Ingrese el correo.")]
        [StringLength(100)]
        [EmailAddress(ErrorMessage = "Ingrese un correo válido.")]
        [Display(Name = "Correo electrónico")]
        public string Correo { get; set; }

        [Required(ErrorMessage = "Seleccione un rol.")]
        [Display(Name = "Rol")]
        public int? RolId { get; set; }

        [Required(ErrorMessage = "Seleccione un estado.")]
        [Display(Name = "Estado")]
        public int? EstadoId { get; set; }
    }
}