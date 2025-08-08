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
    public class EmpleadosController : Controller
    {
        private NominowAppContext db = new NominowAppContext();

        // GET: Empleados
        public ActionResult Index()
        {
            var empleados = db.Empleados.Include(e => e.Empresa);
            return View(empleados.ToList());
        }

        // GET: Empleados/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Empleado empleado = db.Empleados.Find(id);
            if (empleado == null)
            {
                return HttpNotFound();
            }
            return View(empleado);
        }

        // GET: Empleados/Create
        public ActionResult Create()
        {
            ViewBag.Empresa_id = new SelectList(db.Empresas, "Empresa_id", "Razon_social");
            return View();
        }

        // POST: Empleados/Create
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Empleado_id,Nombre,Apellido,Cedula,Celular,TipoRiesgoArl,SalarioMensual,PorcentajeBonificacion,FondoPensiones,Empresa_id")] Empleado empleado)
        {
            if (ModelState.IsValid)
            {
                if (empleado.SalarioMensual <= 2847000)
                {
                    empleado.AuxilioTransporte = true;
                    empleado.AuxilioTransporteValor = 200000; // Valor del auxilio de transporte
                }
                else { 
                    empleado.AuxilioTransporte = false;
                    empleado.AuxilioTransporteValor = 0; // No aplica auxilio de transporte
                }

                empleado.PorcentajeDeducciones = 8; // Porcentaje de deducciones por defecto

                if (empleado.SalarioMensual >= 5694000 && empleado.SalarioMensual < 22776000)
                {
                    empleado.PorcentajeDeducciones += 1;
                }
                else if (empleado.SalarioMensual >= 22776000 && empleado.SalarioMensual < 24199500) 
                {
                    empleado.PorcentajeDeducciones += 1.2m;
                }
                else if (empleado.SalarioMensual >= 24199500) 
                {
                    empleado.PorcentajeDeducciones += 2;
                }

                db.Empleados.Add(empleado);
                var empresa = db.Empresas.Find(empleado.Empresa_id);
                if (empresa != null)
                {
                    empresa.CantidadEmpleados += 1; 
                }
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.Empresa_id = new SelectList(db.Empresas, "Empresa_id", "Razon_social", empleado.Empresa_id);
            return View(empleado);
        }

        // GET: Empleados/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Empleado empleado = db.Empleados.Find(id);
            if (empleado == null)
            {
                return HttpNotFound();
            }
            ViewBag.Empresa_id = new SelectList(db.Empresas, "Empresa_id", "Razon_social", empleado.Empresa_id);
            return View(empleado);
        }

        // POST: Empleados/Edit/5
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Empleado_id,Nombre,Apellido,Cedula,Celular,TipoRiesgoArl,SalarioMensual,PorcentajeBonificacion,PorcentajeDeducciones,FondoPensiones,Empresa_id")] Empleado empleado)
        {
            if (ModelState.IsValid)
            {
                if (empleado.SalarioMensual <= 2847000)
                {
                    empleado.AuxilioTransporte = true;
                    empleado.AuxilioTransporteValor = 200000; // Valor del auxilio de transporte (2025)
                }
                else
                {
                    empleado.AuxilioTransporte = false;
                    empleado.AuxilioTransporteValor = 0; // No aplica auxilio de transporte
                }

                empleado.PorcentajeDeducciones = 8; // Porcentaje de deducciones por defecto

                if (empleado.SalarioMensual >= 5694000 && empleado.SalarioMensual < 22776000)
                {
                    empleado.PorcentajeDeducciones += 1;
                }
                else if (empleado.SalarioMensual >= 22776000 && empleado.SalarioMensual < 24199500)
                {
                    empleado.PorcentajeDeducciones += 1.2m;
                }
                else if (empleado.SalarioMensual >= 24199500)
                {
                    empleado.PorcentajeDeducciones += 2;
                }

                db.Entry(empleado).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Empresa_id = new SelectList(db.Empresas, "Empresa_id", "Razon_social", empleado.Empresa_id);
            return View(empleado);
        }

        // GET: Empleados/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Empleado empleado = db.Empleados.Find(id);
            if (empleado == null)
            {
                return HttpNotFound();
            }
            return View(empleado);
        }

        // POST: Empleados/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Empleado empleado = db.Empleados.Find(id);
            db.Empleados.Remove(empleado);
            var empresa = db.Empresas.Find(empleado.Empresa_id);
            if (empresa != null)
            {
                empresa.CantidadEmpleados -= 1; 
            }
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
