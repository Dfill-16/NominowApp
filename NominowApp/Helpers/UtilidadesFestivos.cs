using System;
using System.Collections.Generic;

namespace NominowApp.Helpers
{
    public static class UtilidadesFestivos
    {
        public static List<DateTime> ObtenerFestivos2025()
        {
            return new List<DateTime>
            {
                new DateTime(2025, 1, 1),   // Año Nuevo
                new DateTime(2025, 1, 6),   // Reyes
                new DateTime(2025, 3, 24),  // San José
                new DateTime(2025, 4, 17),  // Jueves Santo
                new DateTime(2025, 4, 18),  // Viernes Santo
                new DateTime(2025, 5, 1),   // Día del Trabajo
                new DateTime(2025, 6, 2),   // Ascensión
                new DateTime(2025, 6, 23),  // Corpus Christi
                new DateTime(2025, 6, 30),  // Sagrado Corazón
                new DateTime(2025, 7, 20),  // Independencia
                new DateTime(2025, 8, 7),   // Batalla de Boyacá
                new DateTime(2025, 8, 18),  // Asunción
                new DateTime(2025, 10, 13), // Día de la Raza
                new DateTime(2025, 11, 3),  // Todos los Santos
                new DateTime(2025, 11, 17), // Independencia de Cartagena
                new DateTime(2025, 12, 8),  // Inmaculada Concepción
                new DateTime(2025, 12, 25)  // Navidad
            };
        }

        public static bool EsFestivo(DateTime fecha)
        {
            return ObtenerFestivos2025().Contains(fecha.Date);
        }
    }
}
