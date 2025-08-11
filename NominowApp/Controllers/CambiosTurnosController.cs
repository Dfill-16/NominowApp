using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using NominowApp.Models;

namespace NominowApp.Controllers
{
    public class CambiosTurnosController : Controller
    {
        private NominowAppContext db = new NominowAppContext();

        // GET: CambiosTurnos
        public ActionResult Index()
        {
            var cambiosTurno = db.CambiosTurno.Include(c => c.EmpleadoAnterior).Include(c => c.EmpleadoCambio).Include(c => c.ProgramacionJornadaOrigen).Include(c => c.ProgramacionJornadaDestino);
            return View(cambiosTurno.ToList());
        }

        // GET: CambiosTurnos/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CambioTurno cambioTurno = db.CambiosTurno.Find(id);
            if (cambioTurno == null)
            {
                return HttpNotFound();
            }
            return View(cambioTurno);
        }

        // GET: CambiosTurnos/Create
        public ActionResult Create()
        {
            ViewBag.EmpleadoAnterior_id = new SelectList(db.Empleados, "Empleado_id", "FullName");
            ViewBag.EmpleadoCambio_id = new SelectList(db.Empleados, "Empleado_id", "FullName");
            return View();
        }


        public JsonResult GetProgramacionesByEmpleado(int empleadoId)
        {
            var programaciones = db.ProgramacionesJornada
                .Include(p => p.Turno) // ¡Importante para que Turno no sea null!
                .Where(p => p.Empleado_id == empleadoId && p.Jornada == null && p.Fecha_programada >=  DateTime.Today)
                .ToList() // Aquí EF ejecuta el SQL y pasa a memoria
                .Select(p => new {
                    p.ProgramacionJornada_id,
                    Info = p.Fecha_programada.ToString("yyyy-MM-dd") + " - " +
                           p.Turno.HoraEntrada.ToString(@"hh\:mm") + " a " +
                           p.Turno.HoraSalida.ToString(@"hh\:mm")
                });

            return Json(programaciones, JsonRequestBehavior.AllowGet);
        }

        // POST: CambiosTurnos/Create
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "EmpleadoAnterior_id,EmpleadoCambio_id,ProgramacionJornadaOrigen_id,ProgramacionJornadaDestino_id,Motivo")] CambioTurno cambioTurno)
        {
            if (ModelState.IsValid)
            {
                cambioTurno.FechaCambio = DateTime.Now;

                var programacionesOrigen = db.ProgramacionesJornada.Include(p => p.Turno).Include(p => p.Empleado).Include(p => p.Jornada).Include(p => p.CambioTurnosDestino).Include(p => p.CambioTurnosOrigen)
                    .Where(p => p.Empleado_id == cambioTurno.EmpleadoAnterior_id && p.Fecha_programada < DateTime.Today).ToList();

                var programacionesDestino = db.ProgramacionesJornada.Include(p => p.Turno).Include(p => p.Empleado).Include(p => p.Jornada).Include(p => p.CambioTurnosDestino).Include(p => p.CambioTurnosOrigen)
                    .Where(p => p.Empleado_id == cambioTurno.EmpleadoCambio_id && p.Fecha_programada < DateTime.Today).ToList();

                var progOrigen = db.ProgramacionesJornada.Include("Turno").FirstOrDefault(p => p.ProgramacionJornada_id == cambioTurno.ProgramacionJornadaOrigen_id);
                var progDestino = db.ProgramacionesJornada.Include("Turno").FirstOrDefault(p => p.ProgramacionJornada_id == cambioTurno.ProgramacionJornadaDestino_id);

                if (progOrigen == null || progDestino == null)
                {
                    ModelState.AddModelError("", "No se encontraron las programaciones seleccionadas.");
                    return View(cambioTurno);
                }

                if (progOrigen.Fecha_programada == progDestino.Fecha_programada &&
                    progOrigen.Turno.HoraEntrada == progDestino.Turno.HoraEntrada &&
                    progOrigen.Turno.HoraSalida == progDestino.Turno.HoraSalida)
                {
                    ModelState.AddModelError("", "No puedes registrar un cambio entre programaciones con misma fecha y mismo turno.");
                }

                if (programacionesOrigen.Contains(progOrigen)) 
                {
                    ModelState.AddModelError("", "No puedes registrar un cambio, el empleado a ser reemplazado tiene programación para ese día.");
                }
                else
                {
                    try
                    {
                        int temp = progOrigen.Empleado_id;
                        progOrigen.Empleado_id = progDestino.Empleado_id;
                        progDestino.Empleado_id = temp;
                        progDestino.Cambio = true;
                        progOrigen.Cambio = true;

                        db.CambiosTurno.Add(cambioTurno);
                        db.SaveChanges();
                        return RedirectToAction("Index");
                    }
                    catch (System.Data.Entity.Validation.DbEntityValidationException ex)
                    {
                        foreach (var validationErrors in ex.EntityValidationErrors)
                        {
                            foreach (var error in validationErrors.ValidationErrors)
                            {
                                System.Diagnostics.Debug.WriteLine(
                                    $"Entidad: {validationErrors.Entry.Entity.GetType().Name}, Propiedad: {error.PropertyName}, Error: {error.ErrorMessage}"
                                );

                                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                            }
                        }
                        return View(cambioTurno);
                    }
                }
            }

            ViewBag.EmpleadoAnterior_id = new SelectList(db.Empleados, "Empleado_id", "FullName", cambioTurno.EmpleadoAnterior_id);
            ViewBag.EmpleadoCambio_id = new SelectList(db.Empleados, "Empleado_id", "FullName", cambioTurno.EmpleadoCambio_id);
            ViewBag.ProgramacionJornadaOrigen_id = new SelectList(db.ProgramacionesJornada, "ProgramacionJornada_id", "InfoProgramacion", cambioTurno.ProgramacionJornadaOrigen_id);
            ViewBag.ProgramacionJornadaDestino_id = new SelectList(db.ProgramacionesJornada, "ProgramacionJornada_id", "InfoProgramacion", cambioTurno.ProgramacionJornadaDestino_id);
            return View(cambioTurno);
        }

        // GET: CambiosTurnos/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CambioTurno cambioTurno = db.CambiosTurno.Find(id);
            if (cambioTurno == null)
            {
                return HttpNotFound();
            }
            ViewBag.EmpleadoAnterior_id = new SelectList(db.Empleados, "Empleado_id", "FullName", cambioTurno.EmpleadoAnterior_id);
            ViewBag.EmpleadoCambio_id = new SelectList(db.Empleados, "Empleado_id", "FullName", cambioTurno.EmpleadoCambio_id);
            ViewBag.ProgramacionJornadaOrigen_id = new SelectList(db.ProgramacionesJornada, "ProgramacionJornada_id", "InfoProgramacion", cambioTurno.ProgramacionJornadaOrigen_id);
            ViewBag.ProgramacionJornadaDestino_id = new SelectList(db.ProgramacionesJornada, "ProgramacionJornada_id", "InfoProgramacion", cambioTurno.ProgramacionJornadaDestino_id);
            return View(cambioTurno);
        }

        // POST: CambiosTurnos/Edit/5
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "CambioTurno_id,EmpleadoAnterior_id,EmpleadoCambio_id,ProgramacionJornadaOrigen_id,ProgramacionJornadaDestino_id,Motivo")] CambioTurno cambioTurno)
        {
            if (ModelState.IsValid)
            {
                // 1. Validar que no se edite a sí mismo ni se crucen mismos turnos
                if (cambioTurno.EmpleadoAnterior_id == cambioTurno.EmpleadoCambio_id)
                {
                    ModelState.AddModelError("", "Los empleados no pueden ser el mismo.");
                }

                var progOrigen = db.ProgramacionesJornada.Find(cambioTurno.ProgramacionJornadaOrigen_id);
                var progDestino = db.ProgramacionesJornada.Find(cambioTurno.ProgramacionJornadaDestino_id);

                if (progOrigen == null || progDestino == null)
                {
                    ModelState.AddModelError("", "No se encontraron las programaciones seleccionadas.");
                }

                if (progOrigen.Fecha_programada == progDestino.Fecha_programada &&
                    progOrigen.Turno_id == progDestino.Turno_id)
                {
                    ModelState.AddModelError("", "Las programaciones no pueden tener la misma fecha y turno.");
                }

                if (!ModelState.IsValid)
                {
                    // Si hubo errores hasta aquí, volver a preparar los SelectList
                    ViewBag.EmpleadoAnterior_id = new SelectList(db.Empleados, "Empleado_id", "FullName", cambioTurno.EmpleadoAnterior_id);
                    ViewBag.EmpleadoCambio_id = new SelectList(db.Empleados, "Empleado_id", "FullName", cambioTurno.EmpleadoCambio_id);
                    ViewBag.ProgramacionJornadaOrigen_id = new SelectList(db.ProgramacionesJornada, "ProgramacionJornada_id", "InfoProgramacion", cambioTurno.ProgramacionJornadaOrigen_id);
                    ViewBag.ProgramacionJornadaDestino_id = new SelectList(db.ProgramacionesJornada, "ProgramacionJornada_id", "InfoProgramacion", cambioTurno.ProgramacionJornadaDestino_id);
                    return View(cambioTurno);
                }

                // 2. Revertir programación anterior
                var cambioOriginal = db.CambiosTurno
                    .Include(c => c.ProgramacionJornadaOrigen)
                    .Include(c => c.ProgramacionJornadaDestino)
                    .FirstOrDefault(c => c.CambioTurno_id == cambioTurno.CambioTurno_id);

                if (cambioOriginal != null)
                {
                    // Restaurar programación original
                    var progAntiguaOrigen = db.ProgramacionesJornada.Find(cambioOriginal.ProgramacionJornadaOrigen_id);
                    var progAntiguaDestino = db.ProgramacionesJornada.Find(cambioOriginal.ProgramacionJornadaDestino_id);

                    if (progAntiguaOrigen != null) progAntiguaOrigen.Empleado_id = cambioOriginal.EmpleadoAnterior_id;
                    if (progAntiguaDestino != null) progAntiguaDestino.Empleado_id = cambioOriginal.EmpleadoCambio_id;
                }

                // 3. Aplicar nueva reasignación
                progOrigen.Empleado_id = cambioTurno.EmpleadoCambio_id;
                progDestino.Empleado_id = cambioTurno.EmpleadoAnterior_id;

                // 4. Actualizar cambio
                var cambioExistente = db.CambiosTurno.Find(cambioTurno.CambioTurno_id);
                if (cambioExistente != null)
                {
                    cambioExistente.EmpleadoAnterior_id = cambioTurno.EmpleadoAnterior_id;
                    cambioExistente.EmpleadoCambio_id = cambioTurno.EmpleadoCambio_id;
                    cambioExistente.ProgramacionJornadaOrigen_id = cambioTurno.ProgramacionJornadaOrigen_id;
                    cambioExistente.ProgramacionJornadaDestino_id = cambioTurno.ProgramacionJornadaDestino_id;
                    cambioExistente.Motivo = cambioTurno.Motivo;
                    cambioExistente.FechaCambio = DateTime.Now;
                }

                db.SaveChanges();
                return RedirectToAction("Index");
            }

            // Si algo falla, recargar selectores
            ViewBag.EmpleadoAnterior_id = new SelectList(db.Empleados, "Empleado_id", "FullName", cambioTurno.EmpleadoAnterior_id);
            ViewBag.EmpleadoCambio_id = new SelectList(db.Empleados, "Empleado_id", "FullName", cambioTurno.EmpleadoCambio_id);
            ViewBag.ProgramacionJornadaOrigen_id = new SelectList(db.ProgramacionesJornada, "ProgramacionJornada_id", "InfoProgramacion", cambioTurno.ProgramacionJornadaOrigen_id);
            ViewBag.ProgramacionJornadaDestino_id = new SelectList(db.ProgramacionesJornada, "ProgramacionJornada_id", "InfoProgramacion", cambioTurno.ProgramacionJornadaDestino_id);
            return View(cambioTurno);
        }


        // GET: CambiosTurnos/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CambioTurno cambioTurno = db.CambiosTurno.Find(id);
            if (cambioTurno == null)
            {
                return HttpNotFound();
            }
            return View(cambioTurno);
        }

        // POST: CambiosTurnos/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var cambioTurno = db.CambiosTurno
                .Include(c => c.ProgramacionJornadaOrigen)
                .Include(c => c.ProgramacionJornadaDestino)
                .FirstOrDefault(c => c.CambioTurno_id == id);

            if (cambioTurno == null)
            {
                return HttpNotFound();
            }

            // Reversión: devolver a cada empleado su programación original
            var progOrigen = db.ProgramacionesJornada.Find(cambioTurno.ProgramacionJornadaOrigen_id);
            var progDestino = db.ProgramacionesJornada.Find(cambioTurno.ProgramacionJornadaDestino_id);

            if (progOrigen != null)
            {
                progOrigen.Empleado_id = cambioTurno.EmpleadoAnterior_id;
            }

            if (progDestino != null)
            {
                progDestino.Empleado_id = cambioTurno.EmpleadoCambio_id;
            }

            db.CambiosTurno.Remove(cambioTurno);
            db.SaveChanges();

            return RedirectToAction("Index");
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
