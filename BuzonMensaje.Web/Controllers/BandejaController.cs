using BuzonMensaje.Web.Business;
using BuzonMensaje.Web.Entities;
using BuzonMensaje.Web.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography.Xml;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace BuzonMensaje.Web.Controllers
{
    public class BandejaController : Controller
    {
        private BandejaBusiness bandejaBusiness;
        private const int PageSize = 10;

        public BandejaController(ContextBM.Context context)
        {
            if (bandejaBusiness == null)
            {                
                bandejaBusiness = new Business.BandejaBusiness(context);
            }
        }

        /*Invocado desde:
            El Inicio de sesión: El usuario al iniciar sesión carga la lista de mensajes desde la Base de Datos.
            El botón Regresar a la bandeja de mensajes: Desde la pantalla de Cambio de Clave al presionar el botón de Regresar se carga la lista de mensajes desde la Base de Datos.
            En cada botón de paginación se carga el la lista de mensajes desde la Base de ddatos.
            La página Index de la Bandeja de mensajes: en un intervalo de tiempo establecido en el script de esta página se recarga automáticamente la lista desde la Base de Datos.
        */
        public IActionResult Index(int page = 1)
        {
            try {
                if (HttpContext.Session.Keys.Count() > 0)
                {
                    var id = HttpContext.Session.GetInt32("id");
                    ViewBag.Email = HttpContext.Session.GetString("email");
                    int idUsuario = id == null ? 0 : int.Parse(id.ToString());

                    List<MensajeEntity> lstMensajes = ObtenerMensajes(idUsuario);
                    HttpContext.Session.SetString("MensajesTotal", JsonConvert.SerializeObject(lstMensajes));
                    ObtenerImagen(lstMensajes);

                    return View(ObtenerMensajesPaginados(lstMensajes, page));
                }
                else {
                    return RedirectToAction("Index", "Login");
                }
            }
            catch (Exception ex) {
                ModelState.AddModelError("", "Ocurrió la siguiente excepción: " + ex.Message);
                return RedirectToAction("Index", "Login");
            }
        }

        /*Invocado desde:
            El botón del buscador de mensajes. Se filtran los mensajes por el email del remitente o el asunto del mensaje. Se busca sobre la lista de mensajes que actualmente está cargada en memoria en el HttpContext.Session (NO se baja a la Base de Datos para hacer la búsqueda)
         */
        public IActionResult FiltrarMensajes(string filtro, int page = 1) 
        {
            try
            {
                if (HttpContext.Session.Keys.Count() > 0)
                {
                    ViewBag.Email = HttpContext.Session.GetString("email");
                    var mensajesTotalString = HttpContext.Session.GetString("MensajesTotal");
                    List<MensajeEntity> lstMensajes = JsonConvert.DeserializeObject<List<MensajeEntity>>(mensajesTotalString);

                    ObtenerImagen(lstMensajes);
                    if (!string.IsNullOrEmpty(filtro))
                    {
                        lstMensajes = lstMensajes.Where(x => x.EmailDe.ToLower().Contains(filtro.ToLower()) || x.Asunto.ToLower().Contains(filtro.ToLower())).ToList();
                    }

                    return View("Index", ObtenerMensajesPaginados(lstMensajes, page));
                }
                else {
                    return RedirectToAction("Index", "Login");
                }
            }
            catch (Exception ex) 
            {
                ModelState.AddModelError("", "Ocurrió la siguiente excepción: " + ex.Message);
                return RedirectToAction("Index", "Login");
            }
        }

        private List<MensajeEntity> ObtenerMensajes(int idUsuario)
        {
            return bandejaBusiness.ObtenerMensajes(idUsuario).Result;
        }

        private void ObtenerImagen(List<MensajeEntity> lstMensajes) 
        {
            if(lstMensajes.Where(m => m.Leido == true).Count() < lstMensajes.Count)
                ViewBag.Imagen = "/images/iconMsjAlert.png";
            else
                ViewBag.Imagen = "/images/iconMsj.png";
        }

        private List<MensajeEntity> ObtenerMensajesPaginados(List<MensajeEntity> lstMensajes, int page)
        {
            var totalMensajes = lstMensajes.Count;
            var totalPages = (int)Math.Ceiling((double)totalMensajes / PageSize);
            ViewBag.TotalPages = totalPages;
            ViewBag.CurrentPage = page;

            lstMensajes = lstMensajes.Skip((page - 1) * PageSize).Take(PageSize).ToList();
            HttpContext.Session.SetString("Mensajes", JsonConvert.SerializeObject(lstMensajes));

            return lstMensajes;
        }

        /*Invocado desde:
            El botón Ver en cada registro de la tabla de mensajes.
         */
        public ActionResult ObtenerDetalleMensaje(string id)
        {
            try {
                if (HttpContext.Session.Keys.Count() > 0)
                {
                    string[] arrId = id.Split(',');
                    long idMensaje = long.Parse(arrId[0]);
                    long idMensajeUsuario = long.Parse(arrId[1]);
                    string destino = arrId[2];
                    string leido = arrId[3];

                    var mensajesString = HttpContext.Session.GetString("Mensajes");
                    List<MensajeEntity> lstMensajes = JsonConvert.DeserializeObject<List<MensajeEntity>>(mensajesString);

                    var mensaje = lstMensajes.Find(x => x.ID == idMensaje); // Obtener el objeto por ID
                    CambiarEstadoMensajeUsuario(idMensajeUsuario, destino, leido);

                    return PartialView("DetalleMensaje", mensaje);
                }
                else 
                {
                    return RedirectToAction("Index", "Login");
                }
            } 
            catch (Exception ex) {
                ModelState.AddModelError("", "Ocurrió la siguiente excepción: " + ex.Message);
                return RedirectToAction("Index", "Login");
            }
        }

        private void CambiarEstadoMensajeUsuario(long idMensajeUsuario, string destino, string leido)
        {
            if (leido == "False")
            {
                int resultado = bandejaBusiness.CambiarEstadoMensajeUsuario(idMensajeUsuario, destino);
            }
        }

        public Task<IActionResult> LanzarCambioClave()
        {
            try
            {
                if (HttpContext.Session.Keys.Count() > 0)
                {
                    return Task.FromResult<IActionResult>(RedirectToAction("Index", "CambioClave"));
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

        public IActionResult DescargarArchivo(string rutaArchivo, string nombreArchivo)
        {
            try {
                var tipoContenido = "application/octet-stream";

                if (!System.IO.File.Exists(rutaArchivo))
                {
                    return NotFound();
                }

                return PhysicalFile(rutaArchivo, tipoContenido, nombreArchivo);
            } 
            catch (Exception ex) 
            {
                ModelState.AddModelError("", "Ocurrió la siguiente excepción: " + ex.Message);
                return RedirectToAction("Index", "Login");
            }
        }

        public async Task<IActionResult> DownloadFiles(string rutaArchivo, string nombreArchivo)
        {
            try
            {
                string[] partesNombreArchivo = nombreArchivo.Split('.');
                string extensionArhivo = partesNombreArchivo[partesNombreArchivo.Length - 1];
                
                string contentType = Utilitarios.HashHelper.ObtenerContentType(extensionArhivo);

                using (var client = new HttpClient())
                {
                    var fileBytes = await client.GetByteArrayAsync(rutaArchivo);
                    return File(fileBytes, contentType, nombreArchivo);
                }
            }
            catch (Exception ex) {
                ModelState.AddModelError("", "Ocurrió la siguiente excepción: " + ex.Message);
                return RedirectToAction("Index", "Bandeja");
            }
        }

    }
}
