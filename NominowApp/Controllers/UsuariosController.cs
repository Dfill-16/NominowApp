using NominowApp.Models;
using NominowApp.Permisos;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using System.Web.UI.WebControls;

namespace NominowApp.Controllers
{
    public class UsuariosController : Controller
    {
        private NominowAppContext db = new NominowAppContext();
        // GET: Logins

        [Authorize]
        [PermisosRol(2)]
        public ActionResult Index()
        {
            return View(db.Usuarios.ToList());
        }
        // GET: Logins/Create

        [HttpGet]
        [Authorize]
        [PermisosRol(1)]
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        [PermisosRol(1)]
        public ActionResult Create(Usuario user)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    db.Usuarios.Add(user);
                    db.SaveChanges();
                    return RedirectToAction("Index", "Home");
                }
                catch (Exception ex)
                {
                    if (ex.InnerException != null && ex.InnerException.InnerException != null
                    && ex.InnerException.InnerException.Message.Contains("IndexUsuario"))
                    {
                        ViewBag.ErrorUser = "No es posible registrar usuarios duplicados";
                    }
                    else if (ex.InnerException != null && ex.InnerException.InnerException != null
                    && ex.InnerException.InnerException.Message.Contains("IndexDocumento"))
                    {
                        ViewBag.ErrorDoc = "No es posible usuarios con documento duplicado";
                    }
                    else if (ex.InnerException != null && ex.InnerException.InnerException != null
                    && ex.InnerException.InnerException.Message.Contains("IndexCorreo"))
                    {
                        ViewBag.ErrorEmail = "No es posible usuarios con correo duplicado";
                    }
                    else
                    {
                        ViewBag.ErrorMessage = ex.Message;
                    }
                    return View(user);
                }
            }
            return View(user);
        }

        [Authorize]
        [PermisosRol(2)]
        [HttpGet]
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("Index");
            }
            Usuario user = db.Usuarios.Find(id);
            return View(user);
        }

        [Authorize]
        [PermisosRol(2)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Usuario user)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    db.Entry(user).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    if (ex.InnerException != null && ex.InnerException.InnerException != null
                    && ex.InnerException.InnerException.Message.Contains("IndexUsuario"))
                    {
                        ViewBag.ErrorUser = "No es posible registrar usuarios duplicados";
                    }
                    else if (ex.InnerException != null && ex.InnerException.InnerException != null
                    && ex.InnerException.InnerException.Message.Contains("IndexDocumento"))
                    {
                        ViewBag.ErrorDoc = "No es posible usuarios con documento duplicado";
                    }
                    else if (ex.InnerException != null && ex.InnerException.InnerException != null
                    && ex.InnerException.InnerException.Message.Contains("IndexCorreo"))
                    {
                        ViewBag.ErrorEmail = "No es posible usuarios con correo duplicado";
                    }
                    else
                    {
                        ViewBag.ErrorMessage = ex.Message;
                    }
                    return View(user);
                }
            }
            return View(user);
        }

        [Authorize]
        [PermisosRol(2)]
        [HttpGet]
        public ActionResult Details(int? id)
        {
            if (id.Equals(null))
            {
                return RedirectToAction("Index");
            }
            Usuario user = db.Usuarios.Find(id);
            return View(user);
        }

        [Authorize]
        [PermisosRol(2)]
        public ActionResult Delete(int id)
        {
            Usuario user = db.Usuarios.Find(id);
            if (user != null)
            {
                try
                {
                    db.Usuarios.Remove(user);
                    db.SaveChanges();
                    return RedirectToAction(string.Format("Details/{0}"));
                }
                catch (Exception ex)
                {
                    ViewBag.Errors = ex.Message;
                    return View(user);
                }
            }
            return View(user);
        }

        //Cerrar la conexion con la base de datos
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        [HttpGet]
        public ActionResult IniciarSesion()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult IniciarSesion(UsuarioViewModel userr)
        {
            if (ModelState.IsValid)
            {
                var user = db.Usuarios.FirstOrDefault(u => u.NombreUsuario == userr.NombreUsuario && u.Pass == userr.Pass);
                if (user != null)
                {
                    FormsAuthentication.SetAuthCookie(user.NombreUsuario, false);
                    Session["usuario"] = user;
                    Session["rol"] = user.Permiso;
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ViewBag.Validar = "Error de validación, verifique usuario y/o password";
                    return View(user);
                }
            }
            return View(userr);
        }

        [Authorize]
        public ActionResult Salir()
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            Session.Abandon();
            return this.RedirectToAction("IniciarSesion");
        }
    }
}