using NominowApp.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Description;

namespace NominowApp.Controllers
{
    public class EmpresasController : Controller
    {
        private NominowAppContext db = new NominowAppContext();

        // GET: Empresas
        public ActionResult Index()
        {
            return View(db.Empresas.ToList());
        }

        // GET: Empresas/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Empresas/Create
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Empresa_id,Razon_social,Sena")] Empresa empresa)
        {
            if (ModelState.IsValid && db.Empresas.Count() < 1)
            {
                db.Empresas.Add(empresa);
                db.SaveChanges();
                TempData["SuccessMensaje"] = "Empresa creada Exitosamente.";
                return RedirectToAction("Index");
            }
            else if (db.Empresas.Count() >= 1)
            {
                TempData["ErrorMensaje"] = "Ya existe una empresa registrada. No se puede crear otra empresa.";
                return RedirectToAction("Index");
            }
            else
            {
                ViewBag.ErrorMessage = "Por favor, complete todos los campos requeridos.";
            }

            return View(empresa);
        }

        // GET: Empresas/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Empresa empresa = db.Empresas.Find(id);
            if (empresa == null)
            {
                return HttpNotFound();
            }
            return View(empresa);
        }

        // POST: Empresas/Edit/5
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Empresa_id,Razon_social,Sena")] Empresa empresa)
        {
            if (ModelState.IsValid)
            {
                db.Entry(empresa).State = EntityState.Modified;
                db.SaveChanges();
                TempData["SuccessMensaje"] = "Empresa editada Exitosamente.";
                return RedirectToAction("Index");
            }
            else
            { 
                ViewBag.ErrorMessage = "Por favor, complete todos los campos requeridos.";
            }
            return View(empresa);
        }

        // GET: Empresas/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Empresa empresa = db.Empresas.Find(id);
            if (empresa == null)
            {
                return HttpNotFound();
            }
            return View(empresa);
        }

        // POST: Empresas/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                Empresa empresa = db.Empresas.Find(id);
                if (empresa != null)
                {
                    db.Empresas.Remove(empresa);
                    db.SaveChanges();
                    TempData["SuccessMensaje"] = "Empresa eliminada correctamente.";
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException?.InnerException?.Message.Contains("REFERENCE constraint") == true)
                {
                    TempData["ErrorMensaje"] = "No se puede modificar/eliminar por tener relaciones dependientes.";
                }
                else
                {
                    TempData["ErrorMensaje"] = "Ocurrió un error inesperado al eliminar la empresa.";
                }
            }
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
