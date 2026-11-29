using System.Web.Mvc;

namespace EduNexus.UI.Models
{
    // Muestra una vista propia cuando una acción devuelve un error (400, 403, 404, 500...)
    public class Error400Attribute : ActionFilterAttribute
    {
        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            var error = filterContext.Result as HttpStatusCodeResult;

            // Las peticiones AJAX conservan su respuesta original
            if (error == null || error.StatusCode < 400 ||
                filterContext.IsChildAction ||
                filterContext.HttpContext.Request.IsAjaxRequest())
            {
                return;
            }

            var datos = new ViewDataDictionary();
            datos["Codigo"] = error.StatusCode;
            datos["Mensaje"] = error.StatusDescription;

            filterContext.HttpContext.Response.StatusCode = error.StatusCode;
            filterContext.HttpContext.Response.TrySkipIisCustomErrors = true;

            filterContext.Result = new ViewResult
            {
                ViewName = "Error400",
                ViewData = datos,
                TempData = filterContext.Controller.TempData
            };
        }
    }
}