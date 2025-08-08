using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace NominowApp.Models
{
    [Table("ProgramacionesJornada")]
    public class ProgramacionJornada : IValidatableObject
    {
        [Key]
        public int ProgramacionJornada_id { get; set; }
        
        [Required(ErrorMessage ="El campo {0} es obligatorio")]
        [Display(Name = "Empleado")]
        public int Empleado_id { get; set; }
        public virtual Empleado Empleado { get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        [Display(Name = "Turno")]
        public int Turno_id { get; set; }
        public virtual Turno Turno { get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha Programada")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime Fecha_programada { get; set; }

        public bool Cambio { get; set; }

        public string InfoProgramacion
        {
            get
            {
                return $" Empleado: {Empleado.FullName} {Environment.NewLine} Fecha: {Fecha_programada.ToShortDateString()} {Environment.NewLine} Horas: {Turno.HorasNetas} ";
            }
        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (Fecha_programada < DateTime.Today)
            {
                yield return new ValidationResult("La fecha programada no puede ser anterior a la fecha actual.", new[] { nameof(Fecha_programada) });
            }
            if (Empleado_id <= 0)
            {
                yield return new ValidationResult("El empleado debe ser seleccionado.", new[] { nameof(Empleado_id) });
            }
            if (Turno_id <= 0)
            {
                yield return new ValidationResult("El turno debe ser seleccionado.", new[] { nameof(Turno_id) });
            }
        }

        public ICollection<CambioTurno> CambioTurnosOrigen { get; set; }
        public ICollection<CambioTurno> CambioTurnosDestino { get; set; }
        public virtual Jornada Jornada { get; set; }
    }
}