using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuzonMensaje.Web.Models
{
    public partial class MENSAJEUSUARIOOCU
    {
        [Key]
        public long ID { get; set; }
        public int USUARIOAPLICACION_OCU { get; set; }
        public long MENSAJEID { get; set; }
        public bool LEIDO { get; set; }

        [ForeignKey(nameof(MENSAJEID))]
        [InverseProperty("MENSAJEUSUARIOOCU")]
        public virtual MENSAJE MENSAJE { get; set; }
        [ForeignKey(nameof(USUARIOAPLICACION_OCU))]
        [InverseProperty(nameof(USUARIOAPLICACION.MENSAJEUSUARIOOCU))]
        public virtual USUARIOAPLICACION USUARIOAPLICACION_OCUNavigation { get; set; }
    }
}
