using NominowApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Data.Entity;
using System.Web.Mvc;

namespace NominowApp.Controllers
{
    public class PagoturnoController : Controller
    {
        private NominowAppContext db = new NominowAppContext();

        public ActionResult Index()
        {
            var pagos = db.PagoTurno
                .Include(p => p.Empleado)
                .Include(p => p.Jornada);
            return View(pagos.ToList().OrderBy(i => i.Jornada.fechaJornada));
        }

        // GET: PagoTurno/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            PagoTurno pagoTurno = db.PagoTurno
                .Include(p => p.Empleado)
                .Include(p => p.Jornada)
                .FirstOrDefault(p => p.PagoTurno_id == id);

            if (pagoTurno == null)
                return HttpNotFound();

            return View(pagoTurno);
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