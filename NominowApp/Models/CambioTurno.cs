using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NominowApp.Models
{
    [Table("CambiosTurno")]
    public class CambioTurno : IValidatableObject
    {
        [Key]
        public int CambioTurno_id { get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [Display(Name = "Empleado que será reemplazado")]
        public int EmpleadoAnterior_id { get; set; }
        public virtual Empleado EmpleadoAnterior { get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [Display(Name = "Empleado que asume el turno")]
        public int EmpleadoCambio_id { get; set; }
        public virtual Empleado EmpleadoCambio { get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [Display(Name = "Programación del empleado a reemplazar")]
        public int ProgramacionJornadaOrigen_id { get; set; }
        public virtual ProgramacionJornada ProgramacionJornadaOrigen { get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [Display(Name = "Programación del empleado que hace el reemplazo")]
        public int ProgramacionJornadaDestino_id { get; set; }
        public virtual ProgramacionJornada ProgramacionJornadaDestino { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Fecha del reemplazo")]
        public DateTime FechaCambio { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [StringLength(80, ErrorMessage = "El motivo no puede exceder los 80 caracteres.")]
        [Display(Name = "Motivo del Cambio")]
        public string Motivo { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (EmpleadoAnterior_id == EmpleadoCambio_id)
            {
                yield return new ValidationResult("El empleado reemplazado y el que hace el reemplazo no pueden ser el mismo.", new[] { nameof(EmpleadoAnterior_id), nameof(EmpleadoCambio_id) });
            }

            if (ProgramacionJornadaOrigen_id == ProgramacionJornadaDestino_id)
            {
                yield return new ValidationResult("Las programaciones de jornada no pueden ser iguales.", new[] { nameof(ProgramacionJornadaOrigen_id), nameof(ProgramacionJornadaDestino_id) });
            }
        }
    }
}
