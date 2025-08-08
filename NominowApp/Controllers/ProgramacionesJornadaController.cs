using NominowApp.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Description;

namespace NominowApp.Controllers
{
    public class ProgramacionesJornadaController : Controller
    {
        private NominowAppContext db = new NominowAppContext();

        // GET: ProgramacionesJornada
        public ActionResult Index()
        {
            var programacionesJornada = db.ProgramacionesJornada.Include(p => p.Empleado).Include(p => p.Turno).ToList();
            return View(programacionesJornada);
        }

        // GET: ProgramacionesJornada/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ProgramacionJornada programacionJornada = db.ProgramacionesJornada.Find(id);
            if (programacionJornada == null)
            {
                return HttpNotFound();
            }
            return View(programacionJornada);
        }

        // GET: ProgramacionesJornada/Create
        public ActionResult Create()
        {
            ViewBag.Empleado_id = new SelectList(db.Empleados, "Empleado_id", "FullName");
            ViewBag.Turno_id = new SelectList(db.Turnos, "Turno_id", "InfoTurno");
            return View();
        }

        // POST: ProgramacionesJornada/Create
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ProgramacionJornada_id,Empleado_id,Turno_id,Fecha_programada")] ProgramacionJornada programacionJornada)
        {
            var empleado = db.Empleados.Find(programacionJornada.Empleado_id);

            var turno = db.Turnos.Find(programacionJornada.Turno_id);

            var programacionesEmpleadoMes = db.ProgramacionesJornada.Include(p => p.Turno)
                .Where(p => p.Empleado_id == programacionJornada.Empleado_id && p.Fecha_programada.Month == programacionJornada.Fecha_programada.Month)
                .ToList();

            var HorasNetas = (decimal)0;
            foreach (var item in programacionesEmpleadoMes)
            {
                HorasNetas = item.Turno.HorasNetas;
            }
            Debug.WriteLine(HorasNetas);

            var progEmpleadoHoy = programacionesEmpleadoMes.Find(p => p.Fecha_programada.Date == programacionJornada.Fecha_programada);

            //descanso del empleado entre turnos

            var horasMes = programacionesEmpleadoMes.Sum(p => p.Turno.HorasNetas);

            var horastot = (decimal)0;

            var horasDescanso = 24;

            var esValido = ModelState.IsValid;

            try
            {


                if (esValido)
                {

                    if (progEmpleadoHoy != null)
                    {
                        horasDescanso = (int)Math.Floor((turno.HoraEntrada - progEmpleadoHoy.Turno.HoraSalida).TotalHours);
                        horastot = progEmpleadoHoy.Turno.HorasNetas;

                        if (horastot <= 8 && horasDescanso > 9)
                        {
                            programacionJornada.Cambio = false; // Por defecto, no es un cambio
                            db.ProgramacionesJornada.Add(programacionJornada);
                            db.SaveChanges();
                            return RedirectToAction("Index");
                        }
                        else if (horasDescanso < 9)
                        {
                            ModelState.AddModelError("", "El empleado no ha cumplido su descanso entre turnos de 9 horas.");
                            ViewBag.Empleado_id = new SelectList(db.Empleados, "Empleado_id", "FullName", programacionJornada.Empleado_id);
                            ViewBag.Turno_id = new SelectList(db.Turnos, "Turno_id", "InfoTurno", programacionJornada.Turno_id);
                            return View(programacionJornada);
                        }
                        else if (horasMes > 42)
                        {
                            ModelState.AddModelError("", "El empleado no ha cumplido su descanso enre turnos de 9 horas.");
                            ViewBag.Empleado_id = new SelectList(db.Empleados, "Empleado_id", "FullName", programacionJornada.Empleado_id);
                            ViewBag.Turno_id = new SelectList(db.Turnos, "Turno_id", "InfoTurno", programacionJornada.Turno_id);
                            return View(programacionJornada);
                        }
                        else
                        {
                            ModelState.AddModelError("", "El empleado ya tiene para esta fecha programadas sus 8 horas.");
                            ViewBag.Empleado_id = new SelectList(db.Empleados, "Empleado_id", "FullName", programacionJornada.Empleado_id);
                            ViewBag.Turno_id = new SelectList(db.Turnos, "Turno_id", "InfoTurno", programacionJornada.Turno_id);
                            return View(programacionJornada);
                        }
                    }
                    else
                    {
                        programacionJornada.Cambio = false; // Por defecto, no es un cambio
                        db.ProgramacionesJornada.Add(programacionJornada);
                        db.SaveChanges();
                        return RedirectToAction("Index");
                    }
                }
            }
            catch (Exception ex)
            {
                var mensaje = ex.Message;

                if (ex.InnerException?.InnerException?.Message.Contains("IX_NombreIndice") == true)
                {
                    mensaje = "Ya existe un registro con ese valor único.";
                    ViewBag.Empleado_id = new SelectList(db.Empleados, "Empleado_id", "FullName", programacionJornada.Empleado_id);
                    ViewBag.Turno_id = new SelectList(db.Turnos, "Turno_id", "InfoTurno", programacionJornada.Turno_id);
                    return View(programacionJornada);
                }
                else if (ex.InnerException?.InnerException?.Message.Contains("REFERENCE constraint") == true)
                {
                    mensaje = "No se puede modificar/eliminar por tener relaciones dependientes.";
                    ViewBag.Empleado_id = new SelectList(db.Empleados, "Empleado_id", "FullName", programacionJornada.Empleado_id);
                    ViewBag.Turno_id = new SelectList(db.Turnos, "Turno_id", "InfoTurno", programacionJornada.Turno_id);
                    return View(programacionJornada);
                }

                ModelState.AddModelError("", mensaje);
                ViewBag.Empleado_id = new SelectList(db.Empleados, "Empleado_id", "FullName", programacionJornada.Empleado_id);
                ViewBag.Turno_id = new SelectList(db.Turnos, "Turno_id", "InfoTurno", programacionJornada.Turno_id);
                return View(programacionJornada);
            }
            return View(programacionJornada);

        }




        // GET: ProgramacionesJornada/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ProgramacionJornada programacionJornada = db.ProgramacionesJornada.Find(id);
            if (programacionJornada == null)
            {
                return HttpNotFound();
            }
            ViewBag.Empleado_id = new SelectList(db.Empleados, "Empleado_id", "FullName", programacionJornada.Empleado_id);
            ViewBag.Turno_id = new SelectList(db.Turnos, "Turno_id", "InfoTurno", programacionJornada.Turno_id);
            return View(programacionJornada);
        }

        // POST: ProgramacionesJornada/Edit/5
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ProgramacionJornada_id,Empleado_id,Turno_id,Fecha_programada")] ProgramacionJornada programacionJornada)
        {
            if (ModelState.IsValid)
            {
                // Obtener el registro original desde la BD
                var original = db.ProgramacionesJornada.AsNoTracking()
                                  .FirstOrDefault(p => p.ProgramacionJornada_id == programacionJornada.ProgramacionJornada_id);

                if (original == null)
                {
                    return HttpNotFound();
                }

                // Comparar campos clave para detectar cambios
                bool hayCambios =
                    original.Empleado_id != programacionJornada.Empleado_id ||
                    original.Turno_id != programacionJornada.Turno_id ||
                    original.Fecha_programada.Date != programacionJornada.Fecha_programada.Date;

                if (!hayCambios)
                {
                    // No hubo modificaciones
                    ModelState.AddModelError("", "No se realizaron cambios sobre la programación.");
                }
                else
                {
                    programacionJornada.Cambio = true; // Si hubo modificación, se marca como cambio
                    db.Entry(programacionJornada).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
            }

            // Volver a cargar combos con datos
            ViewBag.Empleado_id = new SelectList(db.Empleados, "Empleado_id", "FullName", programacionJornada.Empleado_id);
            ViewBag.Turno_id = new SelectList(db.Turnos, "Turno_id", "InfoTurno", programacionJornada.Turno_id);
            return View(programacionJornada);
        }


        // GET: ProgramacionesJornada/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ProgramacionJornada programacionJornada = db.ProgramacionesJornada.Find(id);
            if (programacionJornada == null)
            {
                return HttpNotFound();
            }
            return View(programacionJornada);
        }

        // POST: ProgramacionesJornada/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                ProgramacionJornada programacionJornada = db.ProgramacionesJornada.Find(id);
                db.ProgramacionesJornada.Remove(programacionJornada);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                var mensaje = ex.Message;
                if (ex.InnerException?.InnerException?.Message.Contains("REFERENCE constraint") == true)
                {
                    mensaje = "No se puede eliminar por tener relaciones dependientes.";
                }
                ModelState.AddModelError("", mensaje);
                return RedirectToAction("Index");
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
