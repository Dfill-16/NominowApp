// JornadasController.cs (modificado para flujo automatizado de creación desde programación)
using NominowApp.Helpers;
using NominowApp.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace NominowApp.Controllers
{
    public class JornadasController : Controller
    {
        private NominowAppContext db = new NominowAppContext();

        // GET: Jornadas
        public ActionResult Index()
        {
            var hoy = DateTime.Today;

            var programacionesDeHoy = db.ProgramacionesJornada
                .Include(p => p.Empleado)
                .Include(p => p.Turno)
                .Where(p => p.Fecha_programada == hoy && p.Jornada == null)
                .ToList();

            var jornadasDeHoy = db.Jornadas
                .Include(j => j.Empleado)
                .Include(j => j.ProgramacionJornada.Turno)
                .Where(j => j.fechaJornada == hoy)
                .ToList();


            ViewBag.Programaciones = programacionesDeHoy;
            ViewBag.Jornadas = jornadasDeHoy;

            return View();
        }

        public ActionResult IndexGeneral()
        {
            var jornadas = db.Jornadas
                .Include(j => j.Empleado)
                .Include(j => j.ProgramacionJornada.Turno)
                .ToList();

            ViewBag.Empleados = db.Empleados
                .Select(e => new SelectListItem
                {
                    Value = e.Empleado_id.ToString(),
                    Text = e.Nombre + " " + e.Apellido
                })
                .ToList();

            return View(jornadas);
        }



        //GET: Jornadas/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Jornada jornada = db.Jornadas
                .Include(j => j.Empleado)
                .Include(j => j.ProgramacionJornada)
                .FirstOrDefault(j => j.Jornada_id == id);

            if (jornada == null)
                return HttpNotFound();

            return View(jornada);
        }

        // POST: Jornadas/CreateDesdeProgramacion
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateDesdeProgramacion(int id)
        {
            var programacion = db.ProgramacionesJornada
                .Include(p => p.Empleado)
                .Include(p => p.Turno)
                .FirstOrDefault(p => p.ProgramacionJornada_id == id);

            if (programacion == null)
                return HttpNotFound();

            var inicioAlmuerzo = TimeSpan.Zero;
            var finAlmuerzo = TimeSpan.Zero;
            if (programacion.Turno.HoraInicioAlmuerzo != null && programacion.Turno.HoraFinAlmuerzo != null)
            {
                inicioAlmuerzo = (TimeSpan)programacion.Turno.HoraInicioAlmuerzo;
                finAlmuerzo = (TimeSpan)programacion.Turno.HoraFinAlmuerzo;
            }

            var horasTrabajadas = (decimal)(programacion.Turno.HoraSalida - programacion.Turno.HoraEntrada).TotalHours - (decimal)(finAlmuerzo - inicioAlmuerzo).TotalHours;
            var horasExtras = horasTrabajadas > 7 ? horasTrabajadas - 7 : 0;

            if (horasTrabajadas < 0)
            {
                ModelState.AddModelError("", "La duración de la jornada no puede ser negativa. Verifique las horas de entrada y salida.");
                return RedirectToAction("Index");
            }

            var jornada = new Jornada
            {
                Jornada_id = programacion.ProgramacionJornada_id, // Usar el ID de programación como ID de jornada
                Empleado_id = programacion.Empleado_id,
                Empleado = programacion.Empleado,
                ProgramacionJornada = programacion,
                Codigo_jornada = "JR-" + Guid.NewGuid().ToString().Substring(0, 5).ToUpper(), // 8 caracteres
                fechaJornada = programacion.Fecha_programada,
                Hora_ingreso = programacion.Turno.HoraEntrada,
                Hora_retiro = programacion.Turno.HoraSalida,
                Horas_extra = false,
                Cantidad_horas_extra = 0,
                Horas_totales = horasTrabajadas,
                Status = "Asistió",
                Dominical = programacion.Fecha_programada.DayOfWeek == DayOfWeek.Sunday,
                Festivo = UtilidadesFestivos.EsFestivo(programacion.Fecha_programada),
                InicioAlmuerzo = programacion.Turno.HoraInicioAlmuerzo.HasValue ? inicioAlmuerzo : (TimeSpan?)null,
                FinAlmuerzo = programacion.Turno.HoraInicioAlmuerzo.HasValue ? finAlmuerzo : (TimeSpan?)null,
            };

            try
            {
                db.Jornadas.Add(jornada);
                db.SaveChanges();

                // 🐞 Confirmar que Jornada_id fue generado correctamente
                System.Diagnostics.Debug.WriteLine($"✅ Jornada creada con ID: {jornada.Jornada_id} para empleado {jornada.Empleado_id}");

                var pago = CalculadoraPagoTurno.CalcularPara(jornada, programacion.Empleado.SalarioMensual);
                pago.Jornada = jornada;
                pago.Empleado_id = jornada.Empleado_id;

                db.PagoTurno.Add(pago);
                db.SaveChanges();

                // 🐞 Confirmar que se creó el pago exitosamente
                System.Diagnostics.Debug.WriteLine($"💰 Pago creado para jornada {pago.Jornada.Jornada_id} con total neto: {pago.TotalNeto}");

                return RedirectToAction("Index");
            }
            catch (DbEntityValidationException e)
            {
                foreach (var eve in e.EntityValidationErrors)
                {
                    System.Diagnostics.Debug.WriteLine("❌ Error de validación en entidad: {0}", eve.Entry.Entity.GetType().Name);
                    foreach (var ve in eve.ValidationErrors)
                    {
                        System.Diagnostics.Debug.WriteLine($"- Campo: {ve.PropertyName}, Error: {ve.ErrorMessage}");
                    }
                }

                ModelState.AddModelError("", "Error al guardar la jornada. Verifique los campos obligatorios.");
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"🛑 Error general: {ex.Message}");
                if (ex.InnerException != null)
                    System.Diagnostics.Debug.WriteLine($"➡️ Detalle interno: {ex.InnerException.Message}");

                ModelState.AddModelError("", "Error inesperado al guardar la jornada.");
                return RedirectToAction("Index");
            }
        }


        // GET: Jornadas/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var jornada = db.Jornadas
                .Include(j => j.Empleado)
                .Include(j => j.ProgramacionJornada)
                .FirstOrDefault(j => j.Jornada_id == id);

            if (jornada == null)
                return HttpNotFound();

            return View(jornada);
        }

        // POST: Jornadas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Jornada_id,Hora_ingreso,Hora_retiro,status")] Jornada jornadaEdicion)
        {
            var jornada = db.Jornadas.Find(jornadaEdicion.Jornada_id);

            if (jornada == null)
                return HttpNotFound();

            var ingreso = jornadaEdicion.Hora_ingreso ?? TimeSpan.Zero;
            var retiro = jornadaEdicion.Hora_retiro ?? TimeSpan.Zero;
            var almStart = jornada.InicioAlmuerzo ?? TimeSpan.Zero;
            var almEnd = jornada.FinAlmuerzo ?? TimeSpan.Zero;

            var duracionJornada = retiro - ingreso;
            var duracionAlm = almEnd - almStart;

            jornada.Hora_ingreso = jornadaEdicion.Hora_ingreso;
            jornada.Hora_retiro = jornadaEdicion.Hora_retiro;
            jornada.Status = jornadaEdicion.Status;
            var horas = (decimal)(duracionJornada.TotalHours - duracionAlm.TotalHours);
            jornada.Horas_totales = horas < 0 ? 0 : horas;

            db.Entry(jornada).State = EntityState.Modified;
            db.SaveChanges();

            var empleado = db.Empleados.Find(jornada.Empleado_id);
            var pago = db.PagoTurno.FirstOrDefault(p => p.Jornada.Jornada_id == jornada.Jornada_id);
            var nuevoPago = CalculadoraPagoTurno.CalcularPara(jornada, empleado.SalarioMensual);

            if (pago != null)
            {
                pago.TotalBruto = nuevoPago.TotalBruto;
                pago.TotalDeducciones = nuevoPago.TotalDeducciones;
                pago.TotalNeto = nuevoPago.TotalNeto;
                db.Entry(pago).State = EntityState.Modified;
            }
            else
            {
                nuevoPago.Jornada.Jornada_id = jornada.Jornada_id;
                nuevoPago.Empleado_id = jornada.Empleado_id;
                db.PagoTurno.Add(nuevoPago);
            }

            db.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var jornada = db.Jornadas.Find(id);

            if (jornada != null)
            {
                var pago = db.PagoTurno.FirstOrDefault(p => p.Jornada.Jornada_id == id);
                if (pago != null)
                    db.PagoTurno.Remove(pago);

                db.Jornadas.Remove(jornada);
                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();

            base.Dispose(disposing);
        }
    }
}
