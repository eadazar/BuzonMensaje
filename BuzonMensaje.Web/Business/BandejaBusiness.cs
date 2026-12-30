using BuzonMensaje.Web.Entities;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace BuzonMensaje.Web.Business
{
    public class BandejaBusiness
    {
        private ContextBM.Context _context;

        public BandejaBusiness(ContextBM.Context context)
        {
            if (_context == null)
            {
                _context = context;
            }
        }

        ~BandejaBusiness()
        {
            _context.Dispose();
        }

        public int CambiarEstadoMensajeUsuario(long idMensajeUsuario, string destino)
        {
            if (destino == "PA") 
            {
                var oMensajeUsuarioAplicacionPara = _context.MENSAJEUSUARIOPARA.Where(m => m.ID == idMensajeUsuario).FirstOrDefault();
                oMensajeUsuarioAplicacionPara.LEIDO = true;
                _context.MENSAJEUSUARIOPARA.Update(oMensajeUsuarioAplicacionPara);
            } 
            else if (destino == "CC")
            {
                var oMensajeUsuarioAplicacionCC = _context.MENSAJEUSUARIOCC.Where(m => m.ID == idMensajeUsuario).FirstOrDefault();
                oMensajeUsuarioAplicacionCC.LEIDO = true;
                _context.MENSAJEUSUARIOCC.Update(oMensajeUsuarioAplicacionCC);
            }
            else if (destino == "CO")
            {
                var oMensajeUsuarioAplicacionOCU = _context.MENSAJEUSUARIOOCU.Where(m => m.ID == idMensajeUsuario).FirstOrDefault();
                oMensajeUsuarioAplicacionOCU.LEIDO = true;
                _context.MENSAJEUSUARIOOCU.Update(oMensajeUsuarioAplicacionOCU);
            }
            
            return _context.SaveChanges();
        }

        public Task<List<MensajeEntity>> ObtenerMensajes(int idUsuario)
        {
            List<MensajeEntity> lstMensajesPA = ObtenerMensajesPara(idUsuario).Result;
            List<MensajeEntity> lstMensajesCC = ObtenerMensajesCopia(idUsuario).Result;
            List<MensajeEntity> lstMensajesCO = ObtenerMensajesCopiaOculta(idUsuario).Result;

            lstMensajesCC.RemoveAll(mcc => lstMensajesPA.Any(mp => mp.ID == mcc.ID));
            List<MensajeEntity> lstMensajes_PA_CC = lstMensajesPA.Union(lstMensajesCC).ToList();

            lstMensajesCO.RemoveAll(mco => lstMensajes_PA_CC.Any(mpcc => mpcc.ID == mco.ID));
            List<MensajeEntity> lstMensajesUnion = lstMensajes_PA_CC.Union(lstMensajesCO).ToList();

            lstMensajesUnion = lstMensajesUnion.OrderByDescending(m => m.FechaHora).ToList();

            return Task.FromResult(lstMensajesUnion);
        }

        private async Task<List<MensajeEntity>> ObtenerMensajesPara(int idUsuario)
        {
            List<MensajeEntity> lstMensajesPA =
                await (from ua in _context.USUARIOAPLICACION
                       join mup in _context.MENSAJEUSUARIOPARA on ua.ID equals mup.USUARIOAPLICACION_PARA
                       join m in _context.MENSAJE on mup.MENSAJEID equals m.ID
                       where ua.USUARIOID == idUsuario
                       select new MensajeEntity
                       {
                           ID = m.ID,
                           EmailDe = m.USUARIOAPLICACION_DENavigation.USUARIO.EMAIL,
                           Asunto = m.ASUNTO,
                           Contenido = m.CONTENIDO,
                           FechaHora = m.FECHAHORA,
                           Leido = mup.LEIDO,
                           MensajeUsuarioID = mup.ID,
                           Destino = "PA"
                       }).ToListAsync();          

            foreach (var m in lstMensajesPA)
            {
                m.RutasAdjunto = await _context.ADJUNTO.Where(a => a.MENSAJEID == m.ID).Select(a => a.RUTA).ToListAsync();
            }

            return lstMensajesPA;
        }

        private async Task<List<MensajeEntity>> ObtenerMensajesCopia(int idUsuario)
        {
            List<MensajeEntity> lstMensajesCC =
                await (from ua in _context.USUARIOAPLICACION
                       join mucc in _context.MENSAJEUSUARIOCC on ua.ID equals mucc.USUARIOAPLICACION_CC
                       join m in _context.MENSAJE on mucc.MENSAJEID equals m.ID
                       where ua.USUARIOID == idUsuario
                       select new MensajeEntity
                       {
                           ID = m.ID,
                           EmailDe = m.USUARIOAPLICACION_DENavigation.USUARIO.EMAIL,
                           Asunto = m.ASUNTO,
                           Contenido = m.CONTENIDO,
                           FechaHora = m.FECHAHORA,
                           Leido = mucc.LEIDO,
                           MensajeUsuarioID = mucc.ID,
                           Destino = "CC"
                       }).ToListAsync();

            foreach(var m in lstMensajesCC)
            {
                m.RutasAdjunto = await _context.ADJUNTO.Where(a => a.MENSAJEID == m.ID).Select(a => a.RUTA).ToListAsync();
            }

            return lstMensajesCC;
        }

        private async Task<List<MensajeEntity>> ObtenerMensajesCopiaOculta(int idUsuario)
        {
            List<MensajeEntity> lstMensajesCO =
                await (from ua in _context.USUARIOAPLICACION
                       join muco in _context.MENSAJEUSUARIOOCU on ua.ID equals muco.USUARIOAPLICACION_OCU
                       join m in _context.MENSAJE on muco.MENSAJEID equals m.ID
                       where ua.USUARIOID == idUsuario
                       select new MensajeEntity
                       {
                           ID = m.ID,
                           EmailDe = m.USUARIOAPLICACION_DENavigation.USUARIO.EMAIL,
                           Asunto = m.ASUNTO,
                           Contenido = m.CONTENIDO,
                           FechaHora = m.FECHAHORA,
                           Leido = muco.LEIDO,
                           MensajeUsuarioID = muco.ID,
                           Destino = "CO"
                       }).ToListAsync();

            foreach(var m in lstMensajesCO)
            {
                m.RutasAdjunto = await _context.ADJUNTO.Where(a => a.MENSAJEID == m.ID).Select(a => a.RUTA).ToListAsync();
            }

            return lstMensajesCO;
        }

    }
}
