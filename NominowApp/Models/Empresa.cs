using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace NominowApp.Models
{
    public class Empresa
    {
        [Key]
        [Display(Name ="Empresa")]
        public int Empresa_id { get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [StringLength(50, MinimumLength =3, ErrorMessage = "El campo {0} debe tener entre {2} y {1} caracteres.")]
        [Display(Name = "Razón Social")]
        [Index("Index_RazonSocial", IsUnique = true)]
        public string Razon_social { get; set; }

        public Boolean Sena { get; set; }

        public int CantidadEmpleados { get; set; } = 0;

        public virtual ICollection<Empleado> Empleados { get; set; }

    }
}