using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Microsoft.Ajax.Utilities;
using NominowApp.Models;

namespace NominowApp.Controllers
{
    public class TurnosController : Controller
    {
        private NominowAppContext db = new NominowAppContext();

        // GET: Turnos
        public ActionResult Index()
        {
            return View(db.Turnos.ToList());
        }

        // GET: Turnos/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Turno turno = db.Turnos.Find(id);
            if (turno == null)
            {
                return HttpNotFound();
            }
            return View(turno);
        }

        // GET: Turnos/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Turnos/Create
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Turno_id")] Turno turno)
        {

            // Armado manual de TimeSpan desde los selects
            try
            {
                // HoraEntrada
                int horaEntradaH12 = int.Parse(Request["HoraEntradaHoras"]);
                int horaEntradaM = int.Parse(Request["HoraEntradaMinutos"]);
                string periodoEntrada = Request["HoraEntradaPeriodo"];
                int horaEntradaH24 = ConvertTo24HourFormat(horaEntradaH12, periodoEntrada);
                turno.HoraEntrada = new TimeSpan(horaEntradaH24, horaEntradaM, 0);

                // HoraSalida
                int horaSalidaH12 = int.Parse(Request["HoraSalidaHoras"]);
                int horaSalidaM = int.Parse(Request["HoraSalidaMinutos"]);
                string periodoSalida = Request["HoraSalidaPeriodo"];
                int horaSalidaH24 = ConvertTo24HourFormat(horaSalidaH12, periodoSalida);
                turno.HoraSalida = new TimeSpan(horaSalidaH24, horaSalidaM, 0);

                bool tiempoAlmuerzoChecked = Request.Form.GetValues("TiempoAlmuerzo")?.FirstOrDefault() == "true";
                turno.TiempoAlmuerzo = tiempoAlmuerzoChecked;

                // Si hay tiempo de almuerzo, armar sus campos
                if (turno.TiempoAlmuerzo)
                {
                    int horaInicioAlmuerzoH12 = int.Parse(Request["HoraInicioAlmuerzoHoras"]);
                    int horaInicioAlmuerzoM = int.Parse(Request["HoraInicioAlmuerzoMinutos"]);
                    string periodoInicioAlmuerzo = Request["HoraInicioAlmuerzoMeridiano"];
                    int horaInicioAlmuerzoH24 = ConvertTo24HourFormat(horaInicioAlmuerzoH12, periodoInicioAlmuerzo);
                    turno.HoraInicioAlmuerzo = new TimeSpan(horaInicioAlmuerzoH24, horaInicioAlmuerzoM, 0);

                    int horaFinAlmuerzoH12 = int.Parse(Request["HoraFinAlmuerzoHoras"]);
                    int horaFinAlmuerzoM = int.Parse(Request["HoraFinAlmuerzoMinutos"]);
                    string periodoFinAlmuerzo = Request["HoraFinAlmuerzoMeridiano"];
                    int horaFinAlmuerzoH24 = ConvertTo24HourFormat(horaFinAlmuerzoH12, periodoFinAlmuerzo);
                    turno.HoraFinAlmuerzo = new TimeSpan(horaFinAlmuerzoH24, horaFinAlmuerzoM, 0);
                }
                else
                {
                    turno.HoraInicioAlmuerzo = null;
                    turno.HoraFinAlmuerzo = null;
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al procesar las horas del formulario. Verifique que todos los campos sean válidos.");
                System.Diagnostics.Debug.WriteLine($"[ERROR TIEMPOS] {ex.Message}");
                foreach (var key in Request.Form.AllKeys)
                {
                    System.Diagnostics.Debug.WriteLine($"{key} = {Request[key]}");
                }
                return View(turno);
            }

            // Cálculo de horas
            turno.CalcularHoras();

            if (ModelState.IsValid)
            {
                if (turno.HoraEntrada < TimeSpan.Zero || turno.HoraSalida > new TimeSpan(23, 59, 59))
                {
                    ModelState.AddModelError("", "La hora de entrada debe ser mayor o igual a 00:00 y la hora de salida menor o igual a 23:59.");
                    return View(turno);
                }

                if (turno.HorasTurno < 0 || turno.HorasTurno > 24)
                {
                    ModelState.AddModelError("", "Las horas trabajadas deben ubicarse entre 0 y 24.");
                    return View(turno);
                }
                if (turno.HorasNetas < 0 || turno.HorasNetas > 8)
                {
                    ModelState.AddModelError("", "El tiempo de almuerzo debe ser entre 0 y 8 horas.");
                    return View(turno);
                }

                // Validación de tiempo de almuerzo

                if (turno.TiempoAlmuerzo)
                {
                    if (!turno.HoraInicioAlmuerzo.HasValue || !turno.HoraFinAlmuerzo.HasValue)
                    {
                        ModelState.AddModelError("", "Debe especificar el rango de hora de almuerzo si se marcó como disponible.");
                        return View(turno);
                    }

                    if (turno.HoraFinAlmuerzo > turno.HoraSalida || turno.HoraInicioAlmuerzo < turno.HoraEntrada)
                    {
                        ModelState.AddModelError("", "El tiempo de almuerzo debe estar dentro del turno.");
                        return View(turno);
                    }
                }

                db.Turnos.Add(turno);
                db.SaveChanges();
                TempData["SuccessMensaje"] = "Turno creado exitosamente.";
                return RedirectToAction("Index");
            }

            return View(turno);
        }



        // GET: Turnos/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Turno turno = db.Turnos.Find(id);
            if (turno == null)
            {
                return HttpNotFound();
            }
            return View(turno);
        }

        // POST: Turnos/Edit/5
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Turno_id,HorasTurno,HoraEntrada,HoraSalida")] Turno turno)
        {


            try
            {
                // HoraEntrada
                int horaEntradaH12 = int.Parse(Request["HoraEntradaHoras"]);
                int horaEntradaM = int.Parse(Request["HoraEntradaMinutos"]);
                string periodoEntrada = Request["HoraEntradaPeriodo"];
                int horaEntradaH24 = ConvertTo24HourFormat(horaEntradaH12, periodoEntrada);
                turno.HoraEntrada = new TimeSpan(horaEntradaH24, horaEntradaM, 0);

                // HoraSalida
                int horaSalidaH12 = int.Parse(Request["HoraSalidaHoras"]);
                int horaSalidaM = int.Parse(Request["HoraSalidaMinutos"]);
                string periodoSalida = Request["HoraSalidaPeriodo"];
                int horaSalidaH24 = ConvertTo24HourFormat(horaSalidaH12, periodoSalida);
                turno.HoraSalida = new TimeSpan(horaSalidaH24, horaSalidaM, 0);

                bool tiempoAlmuerzoChecked = Request.Form.GetValues("TiempoAlmuerzo")?.FirstOrDefault() == "true";
                turno.TiempoAlmuerzo = tiempoAlmuerzoChecked;

                // Si hay tiempo de almuerzo, armar sus campos
                if (turno.TiempoAlmuerzo)
                {
                    int horaInicioAlmuerzoH12 = int.Parse(Request["HoraInicioAlmuerzoHoras"]);
                    int horaInicioAlmuerzoM = int.Parse(Request["HoraInicioAlmuerzoMinutos"]);
                    string periodoInicioAlmuerzo = Request["HoraInicioAlmuerzoMeridiano"];
                    int horaInicioAlmuerzoH24 = ConvertTo24HourFormat(horaInicioAlmuerzoH12, periodoInicioAlmuerzo);
                    turno.HoraInicioAlmuerzo = new TimeSpan(horaInicioAlmuerzoH24, horaInicioAlmuerzoM, 0);

                    int horaFinAlmuerzoH12 = int.Parse(Request["HoraFinAlmuerzoHoras"]);
                    int horaFinAlmuerzoM = int.Parse(Request["HoraFinAlmuerzoMinutos"]);
                    string periodoFinAlmuerzo = Request["HoraFinAlmuerzoMeridiano"];
                    int horaFinAlmuerzoH24 = ConvertTo24HourFormat(horaFinAlmuerzoH12, periodoFinAlmuerzo);
                    turno.HoraFinAlmuerzo = new TimeSpan(horaFinAlmuerzoH24, horaFinAlmuerzoM, 0);
                }
                else
                {
                    turno.HoraInicioAlmuerzo = null;
                    turno.HoraFinAlmuerzo = null;
                }
                // Calcular horas trabajadas y tiempo de almuerzo
                turno.CalcularHoras();

                if (ModelState.IsValid)
                {
                    if (turno.HoraEntrada < TimeSpan.Zero || turno.HoraSalida > new TimeSpan(23, 59, 59))
                    {
                        ModelState.AddModelError("", "La hora de entrada debe ser mayor o igual a 00:00 y la hora de salida menor o igual a 23:59.");
                        return View(turno);
                    }

                    if (turno.HorasTurno < 0 || turno.HorasTurno > 24)
                    {
                        ModelState.AddModelError("", "Las horas trabajadas deben ubicarse entre 0 y 24.");
                        return View(turno);
                    }

                    if (turno.TiempoAlmuerzo)
                    {
                        if (!turno.HoraInicioAlmuerzo.HasValue || !turno.HoraFinAlmuerzo.HasValue)
                        {
                            ModelState.AddModelError("", "Debe especificar el rango de hora de almuerzo si se marcó como disponible.");
                            return View(turno);
                        }

                        if (turno.HoraFinAlmuerzo > turno.HoraSalida || turno.HoraInicioAlmuerzo < turno.HoraEntrada)
                        {
                            ModelState.AddModelError("", "El tiempo de almuerzo debe estar dentro del turno.");
                            return View(turno);    
                        }
                        foreach (var key in Request.Form.AllKeys)
                        {
                            System.Diagnostics.Debug.WriteLine($"{key} = {Request[key]}");
                        }

                    }
                    db.Entry(turno).State = EntityState.Modified;
                    db.SaveChanges();
                    TempData["SuccessMensaje"] = "Turno editado exitosamente.";
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al procesar las horas del formulario. Verifique que todos los campos sean válidos.");
                System.Diagnostics.Debug.WriteLine($"[ERROR TIEMPOS] {ex.Message}");
                foreach (var key in Request.Form.AllKeys)
                {
                    System.Diagnostics.Debug.WriteLine($"{key} = {Request[key]}");
                }
                return View(turno);
            }

            return View(turno);
        }

        // GET: Turnos/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Turno turno = db.Turnos.Find(id);
            if (turno == null)
            {
                return HttpNotFound();
            }
            return View(turno);
        }

        // POST: Turnos/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Turno turno = db.Turnos.Find(id);

            try
            {
                db.Turnos.Remove(turno);
                db.SaveChanges();
                TempData["SuccessMensaje"] = "Turno eliminado exitosamente.";
            }
            catch (Exception ex)
            {
                if (ex.InnerException?.InnerException?.Message.Contains("REFERENCE constraint") == true)
                {
                    TempData["ErrorMensaje"] = "No se puede modificar/eliminar por tener relaciones dependientes.";
                }
                else
                {
                    TempData["ErrorMensaje"] = "Ocurrió un error inesperado al eliminar la empleado.";
                }
            }
            return RedirectToAction("Index");
        }

        private int ConvertTo24HourFormat(int hour, string ampm)
        {
            if (ampm == "AM")
            {
                return hour == 12 ? 0 : hour;
            }
            else // PM
            {
                return hour == 12 ? 12 : hour + 12;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
