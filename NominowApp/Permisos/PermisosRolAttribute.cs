using NominowApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;

namespace NominowApp.Permisos
{
    public class PermisosRolAttribute : ActionFilterAttribute
    {
        private int rolId;

        public PermisosRolAttribute(int _rolId)
        {
            this.rolId = _rolId;
        }

        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            if (HttpContext.Current.Session["Usuario"] !=null)
            {
                Usuario usuario = (Usuario)HttpContext.Current.Session["Usuario"] as Usuario;
                if (usuario != null || usuario.Permiso > this.rolId)
                {
                    filterContext.Result = new RedirectResult("~/Home/ErrorPermiso");
                }
            }
        }
    }
}