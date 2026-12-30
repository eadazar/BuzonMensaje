using BuzonMensaje.Web.Business;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace BuzonMensaje.Web.Controllers
{
    public class CambioClaveController : Controller
    {
        private UsuarioBusiness usuarioBusiness;

        public CambioClaveController(ContextBM.Context context)
        {
            if (usuarioBusiness == null)
            {
                usuarioBusiness = new UsuarioBusiness(context);
            }
        }

        public async Task<IActionResult> CambiarClave(string encryptedPasswordActual, string encryptedPasswordNuevo1, string encryptedPasswordNuevo2)
        {
            try
            {
                if (HttpContext.Session.Keys.Count() > 0)
                {
                    if (ModelState.IsValid)
                    {
                        string email = HttpContext.Session.GetString("email");
                        var usuario = await usuarioBusiness.ObtenerUsuario(email, encryptedPasswordActual);

                        if (usuario != null)
                        {
                            if (encryptedPasswordNuevo1 == encryptedPasswordNuevo2)
                            {
                                bool actualizado = await usuarioBusiness.ModificarClaveUsuario(usuario, encryptedPasswordNuevo2);
                                if (actualizado)
                                {
                                    TempData["MsjCambioClave"] = "Clave actualizada correctamente.";
                                }
                                else
                                {
                                    TempData["MsjCambioClave"] = "No se pudo actualizar la clave, por favor revise los datos.";
                                }
                            }
                            else
                            {
                                TempData["MsjCambioClave"] = "La clave nueva no coincide con su repetición.";
                            }
                        }
                        else
                        {
                            TempData["MsjCambioClave"] = "La clave actual es incorrecta.";
                        }
                    }
                    return RedirectToAction("Index", "CambioClave");
                }
                else {
                    return RedirectToAction("Index", "Login");
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Ocurrió la siguiente excepción: " + ex.Message);
                TempData["MsjCambioClave"] = "Ocurrió la siguiente excepción: " + ex.Message;
                return RedirectToAction("Index", "Login");
            }
        }

        public Task<IActionResult> RegresarBandeja()
        {
            try
            {
                if (HttpContext.Session.Keys.Count() > 0)
                {
                    return Task.FromResult<IActionResult>(RedirectToAction("Index", "Bandeja"));
                }
                else {
                    return Task.FromResult<IActionResult>(RedirectToAction("Index", "Login"));
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Ocurrió la siguiente excepción: " + ex.Message);
                return Task.FromResult<IActionResult>(RedirectToAction("Index", "Login"));
            }
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.Keys.Count() > 0)
            {
                ViewBag.Email = HttpContext.Session.GetString("email");
                ViewBag.Imagen = "/images/iconMsj.png";
                return View();
            }
            else {
                return RedirectToAction("Index", "Login");
            }
        }
    }
}
