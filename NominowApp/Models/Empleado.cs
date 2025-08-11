using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace NominowApp.Models
{
    [Table("Empleados")]
    public class Empleado
    {
        [Key]
        public int Empleado_id { get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [StringLength(70, MinimumLength = 2, ErrorMessage = "El campo {0} debe tener entre {2} y {1} caracteres")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [StringLength(70, MinimumLength = 2, ErrorMessage = "El campo {0} debe tener entre {2} y {1} caracteres")]
        public string Apellido { get; set; }

        [Display(Name ="Empleado")]
        public string FullName { get { return this.Nombre + " " + this.Apellido; } }

        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [StringLength(12, MinimumLength = 6, ErrorMessage = "El campo {0} debe tener entre {2} y {1} caracteres")]
        [Index("IndexCedula", IsUnique = true)]
        public string Cedula { get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [StringLength(10, MinimumLength = 3, ErrorMessage = "El campo {0} debe tener entre {2} y {1} caracteres")]
        [Range(3000000000, 3999999999, ErrorMessage = "El campo {0} debe tener entre {1} y {2} caracteres")]
        [Index("IndexCelular", IsUnique = true)]
        public string Celular { get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        [DataType(DataType.EmailAddress)]
        [StringLength(30, MinimumLength = 10,ErrorMessage = "El {0} del programa debe tener entre {2} y {1} caracteres")]
        [Index("IndexCorreo", IsUnique = true)]
        public string Correo { get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [Range(1, 5, ErrorMessage = "El campo {0} debe ser un valor entre {1} y {2}")]
        [Display(Name ="Tipo de Riesgo Arl")]
        public int TipoRiesgoArl { get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [Range(1423500, double.MaxValue, ErrorMessage = "El campo {0} debe ser al menos {1}.")]
        [Display(Name = "Salario Mensual")]
        public decimal SalarioMensual { get; set; }

        public string SalarioMensualFormateado => SalarioMensual.ToString("N0");


        [Display(Name = "Porcentaje Bonificacion")]
        public int? PorcentajeBonificacion { get; set; }

        public string PorcentajeBonificacionFormateado => (PorcentajeBonificacion.HasValue ? PorcentajeBonificacion.Value.ToString()+"%" : "0%");

        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [Range(0, int.MaxValue, ErrorMessage = "El campo {0} debe ser al menos {1}.")]
        [Display(Name = "Porcentaje Deducciones")]
        public decimal PorcentajeDeducciones { get; set; }

        [StringLength(100, ErrorMessage = "El campo {0} no puede exceder los {1} caracteres.")]
        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        public string FondoPensiones { get; set; }

        public Boolean AuxilioTransporte { get; set; }

        public decimal AuxilioTransporteValor { get; set; }
        
        [Display(Name = "Empresa")]
        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        public int Empresa_id { get; set; }
        // Relación con la entidad Empresa
        public virtual Empresa Empresa { get; set; }

        public int Usuario_id { get; set; }

        public virtual Usuario Usuario { get; set; }

        public ICollection<ProgramacionJornada> ProgramacionJornadas { get; set; }
        public ICollection<CambioTurno> CambioTurnosOrigen { get; set; }
        public ICollection<CambioTurno> CambioTurnosDestino { get; set; }
        public ICollection<Jornada> Jornadas { get; set; }
        public ICollection<PagoTurno> PagoTurnos { get; set; }
    }
}