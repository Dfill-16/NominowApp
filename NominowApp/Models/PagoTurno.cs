using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace NominowApp.Models
{
    [Table("PagoTurno")]
    public class PagoTurno
    {
        [Key, ForeignKey("Jornada")]
        public int PagoTurno_id { get; set; }
        
        
        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [Display(Name = "Empleado")]
        public int Empleado_id { get; set; }

        public virtual Empleado Empleado { get; set; }

        
        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [Display(Name = "Total bruto")]
        public decimal TotalBruto { get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [Display(Name = "Total Neto")]
        public decimal TotalNeto { get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [Display(Name = "Total deducciones")]
        public decimal TotalDeducciones { get; set; }

        public virtual Jornada Jornada { get; set; }
    }
}