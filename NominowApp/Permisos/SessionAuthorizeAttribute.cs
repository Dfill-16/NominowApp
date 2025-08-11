using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NominowApp.Permisos
{
    public class SessionAuthorizeAttribute : AuthorizeAttribute
    {
        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            if (!httpContext.User.Identity.IsAuthenticated || httpContext.Session["usuario"] == null)
            {
                // Si el usuario no está autenticado, redirigir a la página de inicio de sesión

                //httpContext.Response.Redirect("~/Logins/IniciarSesion");

                return false;
            }

            return true;
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            // Redirigir a la página de inicio de sesión si el usuario no está autorizado
            filterContext.Result = new RedirectResult("~/Logins/IniciarSesion");
        }
    }
}