using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System;
using Microsoft.AspNetCore.Mvc.Rendering;
using BuzonMensaje.Web.Models;

namespace BuzonMensaje.Web.Controllers
{
    public class RegistroController : Controller
    {
        private Business.UsuarioBusiness usuarioBusiness;
        private Business.AplicacionBusiness aplicacionBusiness;

        public RegistroController(ContextBM.Context context)
        {
            if (usuarioBusiness == null)
            {
                usuarioBusiness = new Business.UsuarioBusiness(context);
            }
            if (aplicacionBusiness == null)
            {
                aplicacionBusiness = new Business.AplicacionBusiness(context);
            }
        }

        public async Task<IActionResult> Registrar(string username, string encryptedPassword, string email, bool interno, int aplicacionId)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    bool guardado = await usuarioBusiness.CrearUsuario(username, encryptedPassword, email.ToLower(), interno, aplicacionId);

                    if (guardado)
                    {
                        TempData["Mensaje"] = "Usuario guardado correctamente";
                    }
                    else 
                    {
                        TempData["Mensaje"] = "El usuario ya se encuentra registrado previamente o pudo ocurrir un error, por favor revise los datos ingresados";
                    }
                }
                return RedirectToAction("Index", "Registro");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Ocurrió la siguiente excepción: " + ex.Message);
                return RedirectToAction("Index", "Registro");
            }
        }

        public IActionResult Index()
        {
            ViewBag.Imagen = "/images/iconMsj.png";
            ViewBag.Email = HttpContext.Session.GetString("email");
            var lstAplicaciones = aplicacionBusiness.ObtenerAplicaciones().Result;
            return View(lstAplicaciones);
        }
    }
}
