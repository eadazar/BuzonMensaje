using BuzonMensaje.Web.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using Utilitarios;

namespace BuzonMensaje.Web.Controllers
{
    public class LoginController : Controller
    {
        private Business.UsuarioBusiness usuarioBusiness;

        public LoginController(ContextBM.Context context)
        {
            if (usuarioBusiness == null) {
                usuarioBusiness = new Business.UsuarioBusiness(context);
            }
        }

        public Task<IActionResult> Registrar() 
        {
            try
            {
                return Task.FromResult<IActionResult>(RedirectToAction("Index", "Registro"));
            }
            catch (Exception ex) 
            {
                ModelState.AddModelError("", "Ocurrió la siguiente excepción: " + ex.Message);
                return Task.FromResult<IActionResult>(RedirectToAction("Index", "Login"));
            }
        }

        public async Task<IActionResult> Entrar(string email, string encryptedPassword)
        {
            try {
                if (ModelState.IsValid)
                {
                    var usuario = await usuarioBusiness.ObtenerUsuario(email, encryptedPassword);

                    if (usuario != null)
                    {
                        HttpContext.Session.SetInt32("id", usuario.ID);
                        HttpContext.Session.SetString("email", usuario.EMAIL);
                        
                        return RedirectToAction("Index", "Bandeja");
                    }

                    //ModelState.AddModelError(string.Empty, "Usuario o contraseña incorrectos");
                    TempData["Error"] = "Email o Clave incorrectos";
                }

                return RedirectToAction("Index", "Login");
            }
            catch (Exception ex) {
                ModelState.AddModelError("", "Ocurrió la siguiente excepción: " + ex.Message);
                return RedirectToAction("Index", "Login");
            }
        }

        public Task<IActionResult> Salir()
        {
            try
            {
                HttpContext.Session.Clear();
                return Task.FromResult<IActionResult>(RedirectToAction("Index", "Login"));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Ocurrió la siguiente excepción: " + ex.Message);
                return Task.FromResult<IActionResult>(RedirectToAction("Index", "Login"));
            }
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
