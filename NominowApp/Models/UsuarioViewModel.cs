using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace NominowApp.Models
{
    public class UsuarioViewModel
    {
        [Display(Name = "Nombre de Usuario")]
        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        [StringLength(10, MinimumLength = 6, ErrorMessage = "El {0} del programa de tener entre {2} y {1} caracteres")]
        [Index("IndexUsuario", IsUnique = true)]
        public string NombreUsuario { get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        [StringLength(8, MinimumLength = 6,ErrorMessage = "El {0} del programa de tener entre {2} y {1} caracteres")]
        [Display(Name = "Contraseña")]
        [DataType(DataType.Password)]
        public string Pass { get; set; }
    }
}