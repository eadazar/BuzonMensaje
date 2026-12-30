using BuzonMensaje.Web.Models;
using System;
using System.Collections.Generic;

namespace BuzonMensaje.Web.Entities
{
    public class MensajeEntity
    {
        public long ID { get; set; }
        public string EmailDe { get; set; }
        public string Asunto { get; set; }
        public string Contenido { get; set; }
        public DateTime FechaHora { get; set; }
        public bool Leido { get; set; }
        public long MensajeUsuarioID { get; set; }
        public string Destino { get; set; }
        public List<string> RutasAdjunto { get; set; }
    }
}
