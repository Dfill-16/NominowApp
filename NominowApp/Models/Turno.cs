using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace NominowApp.Models
{
    [Table("Turnos")]
    public class Turno
    {
        [Key]
        public int Turno_id { get; set; }

        [Display(Name = "Horas Trabajadas")]
        public decimal HorasTurno { get; set; } 

        [Display(Name = "Horas Netas")]
        public decimal HorasNetas { get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [Display(Name = "Hora de Entrada")]
        public TimeSpan HoraEntrada { get; set; }
        
        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [Display(Name = "Hora de Salida")]
        public TimeSpan HoraSalida { get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [Display(Name = "Tiempo de Almuerzo")]
        public Boolean TiempoAlmuerzo { get; set; }

        [Display(Name = "Tiempo de almuerzo")]
        public decimal HorasTiempoAlmuerzo { get; set; }
        
        [Display(Name = "Inicio hora de almuerzo")]
        public TimeSpan? HoraInicioAlmuerzo { get; set; }
        
        [Display(Name = "Fin hora de almuerzo")]
        public TimeSpan? HoraFinAlmuerzo { get; set; }
        
        public string InfoTurno
        {
            get
            {
                return $"{HoraEntrada:hh\\:mm} - {HoraSalida:hh\\:mm} ({HorasNetas} horas)";
            }
        }
        public void CalcularHorasTurno() {
            var horas = HoraSalida >= HoraEntrada
                ? (decimal)(HoraSalida - HoraEntrada).TotalHours
                : (decimal)((TimeSpan.FromHours(24) - HoraEntrada) + HoraSalida).TotalHours;
            HorasTurno = Math.Round(horas, 2);
        }

        public void CalcularHorasTiempoAlmuerzo()
        {
            if (HoraInicioAlmuerzo.HasValue && HoraFinAlmuerzo.HasValue)
            {
                var horasAlmuerzo = HoraFinAlmuerzo.Value >= HoraInicioAlmuerzo.Value
                    ? (decimal)(HoraFinAlmuerzo.Value - HoraInicioAlmuerzo.Value).TotalHours
                    : (decimal)((TimeSpan.FromHours(24) - HoraInicioAlmuerzo.Value) + HoraFinAlmuerzo.Value).TotalHours;
                HorasTiempoAlmuerzo = Math.Round(horasAlmuerzo, 2);
            }
            else
            {
                HorasTiempoAlmuerzo = 0;
            }
        }

        public void CalcularHorasNetas()
        {
            HorasNetas = HorasTurno - HorasTiempoAlmuerzo;
        }

        public void CalcularHoras()
        {
            CalcularHorasTurno();
            CalcularHorasTiempoAlmuerzo();
            CalcularHorasNetas();
        }

        public ICollection<ProgramacionJornada> ProgramacionJornadas { get; set; }
        public ICollection<CambioTurno> CambioTurnosOrigen { get; set; }
        public ICollection<CambioTurno> CambioTurnosDestino { get; set; }
    }

     
}