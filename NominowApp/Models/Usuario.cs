using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace NominowApp.Models
{
    public class Usuario
    {
        [Key]
        public int LoginId { get; set; }
        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        [StringLength(20, MinimumLength = 7,
        ErrorMessage = "El {0} del programa de tener entre {2} y {1} caracteres")]
        [Index("IndexDocumento", IsUnique = true)]
        public string Documento { get; set; }
        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        [StringLength(30, MinimumLength = 3,ErrorMessage = "El {0} del programa de tener entre {2} y {1} caracteres")]
        public string Nombres { get; set; }
        
        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        [StringLength(30, MinimumLength = 3,
        ErrorMessage = "El {0} del programa debe tener entre {2} y {1} caracteres")]
        public string Apellidos { get; set; }
        
        //atributo de solo lectura
        public string FullName { get { return this.Nombres + " " + this.Apellidos; } }
        
        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        [DataType(DataType.EmailAddress)]
        [StringLength(30, MinimumLength = 10,ErrorMessage = "El {0} del programa debe tener entre {2} y {1} caracteres")]
        [Index("IndexCorreo", IsUnique = true)]
        public string Correo { get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [StringLength(10, MinimumLength = 3, ErrorMessage = "El campo {0} debe tener entre {2} y {1} caracteres")]
        [Range(3000000000, 3999999999, ErrorMessage = "El campo {0} debe tener entre {1} y {2} caracteres")]
        [Index("IndexCelular", IsUnique = true)]
        public string Celular { get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        [StringLength(10, MinimumLength = 6,ErrorMessage = "El {0} del programa de tener entre {2} y {1} caracteres")]
        [Index("IndexUsuario", IsUnique = true)]
        public string NombreUsuario { get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        [StringLength(8, MinimumLength = 6,ErrorMessage = "El {0} del programa de tener entre {2} y {1} caracteres")]
        [Display(Name = "Password")]
        [DataType(DataType.Password)]
        public string Pass { get; set; }
        
        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        public int Permiso { get; set; }

        public virtual Empleado Empleado { get; set; }
    }
}