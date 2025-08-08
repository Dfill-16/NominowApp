using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace NominowApp.Models
{
    [Table("Jornadas")]
    public class Jornada : IValidatableObject
    {
        [Key, ForeignKey("ProgramacionJornada")]
        public int Jornada_id { get; set; }

        [Required]
        [Display(Name = "Empleado")]
        public int Empleado_id { get; set; }

        [Required]
        [Display(Name = "Código Jornada")]
        [StringLength(8, ErrorMessage = "El código debe tener máximo 8 caracteres.")]
        public string Codigo_jornada { get; set; }

        [Required]
        [Display(Name = "Fecha")]
        [DataType(DataType.Date)]
        public DateTime fechaJornada { get; set; }

        [Display(Name = "Hora de Ingreso")]
        [DataType(DataType.Time)]
        public TimeSpan? Hora_ingreso { get; set; }

        [Display(Name = "Hora de Retiro")]
        [DataType(DataType.Time)]
        public TimeSpan? Hora_retiro { get; set; }


        [Display(Name = "Horas Extra")]
        public bool Horas_extra { get; set; }

        [Display(Name = "Cantidad de Horas Extra")]
        public decimal? Cantidad_horas_extra { get; set; }

        [Display(Name = "Horas Totales")]
        public decimal Horas_totales { get; set; }

        [StringLength(15)]
        public string Status { get; set; } // Ej: "Asistió", "Injustificada", "Justificada", "Permiso"

        public bool Dominical { get; set; }

        public bool Festivo { get; set; }

        [Display(Name = "Inicio de Almuerzo")]
        [DataType(DataType.Time)]
        public TimeSpan? InicioAlmuerzo { get; set; }

        [Display(Name = "Fin de Almuerzo")]
        [DataType(DataType.Time)]
        public TimeSpan? FinAlmuerzo { get; set; }

        // Relaciones
        [ForeignKey("Empleado_id")]
        public virtual Empleado Empleado { get; set; }

        public virtual ProgramacionJornada ProgramacionJornada { get; set; }

        public virtual PagoTurno PagoTurno { get; set; }



        // 🔽 VALIDACIONES 🔽

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var errores = new List<ValidationResult>();

            if (Status == "Asistió")
            {
                if (Hora_ingreso == null || Hora_retiro == null)
                {
                    errores.Add(new ValidationResult("Debe registrar la hora de ingreso y retiro si el empleado asistió."));
                }
                else if (Hora_ingreso >= Hora_retiro)
                {
                    errores.Add(new ValidationResult("La hora de ingreso debe ser anterior a la hora de retiro."));
                }
            }

            if (Horas_extra && (Cantidad_horas_extra == null || Cantidad_horas_extra <= 0))
            {
                errores.Add(new ValidationResult("Debe especificar la cantidad de horas extra si se marcaron como trabajadas."));
            }

            if (InicioAlmuerzo != null && FinAlmuerzo != null && InicioAlmuerzo >= FinAlmuerzo)
            {
                errores.Add(new ValidationResult("La hora de inicio del almuerzo debe ser menor que la de finalización."));
            }

            var estadosPermitidos = new[] { "Asistió", "Injustificada", "Justificada", "Permiso", null };
            if (!estadosPermitidos.Contains(Status))
            {
                errores.Add(new ValidationResult("El estado de la jornada no es válido."));
            }

            return errores;
        }
    }
}
