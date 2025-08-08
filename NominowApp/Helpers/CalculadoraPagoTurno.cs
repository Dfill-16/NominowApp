using NominowApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NominowApp.Helpers
{
    public class CalculadoraPagoTurno
    {
        public static PagoTurno CalcularPara(Jornada jornada, decimal salarioMensual, decimal porcentajeARL = 0.00522m)
        {
            decimal valorHora = salarioMensual / 240;

            decimal horasOrdinarias = jornada.Horas_totales;
            decimal horasExtra = jornada.Cantidad_horas_extra ?? 0;

            decimal recargoDominical = jornada.Dominical ? 0.75m : 0m;
            decimal recargoFestivo = jornada.Festivo ? 0.75m : 0m;
            decimal recargoExtra = jornada.Horas_extra ? 0.25m : 0m;

            decimal totalHorasPagadas = horasOrdinarias + horasExtra * (1 + recargoExtra);
            decimal totalRecargos = totalHorasPagadas * (recargoDominical + recargoFestivo);

            decimal totalBruto = valorHora * (totalHorasPagadas + totalRecargos);
            decimal totalDeducciones = totalBruto * 0.08m;
            decimal totalNeto = totalBruto - totalDeducciones;

            return new PagoTurno
            {
                PagoTurno_id = jornada.Jornada_id,
                Empleado_id = jornada.Empleado_id,
                TotalBruto = Math.Round(totalBruto, 2),
                TotalDeducciones = Math.Round(totalDeducciones, 2),
                TotalNeto = Math.Round(totalNeto, 2),
            };
        }
    }
}