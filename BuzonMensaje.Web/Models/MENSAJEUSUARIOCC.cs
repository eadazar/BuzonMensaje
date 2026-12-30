using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuzonMensaje.Web.Models
{
    public partial class MENSAJEUSUARIOCC
    {
        [Key]
        public long ID { get; set; }
        public int USUARIOAPLICACION_CC { get; set; }
        public long MENSAJEID { get; set; }
        public bool LEIDO { get; set; }

        [ForeignKey(nameof(MENSAJEID))]
        [InverseProperty("MENSAJEUSUARIOCC")]
        public virtual MENSAJE MENSAJE { get; set; }
        [ForeignKey(nameof(USUARIOAPLICACION_CC))]
        [InverseProperty(nameof(USUARIOAPLICACION.MENSAJEUSUARIOCC))]
        public virtual USUARIOAPLICACION USUARIOAPLICACION_CCNavigation { get; set; }
    }
}
