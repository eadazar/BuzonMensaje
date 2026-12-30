using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuzonMensaje.Web.Models
{
    public partial class MENSAJEUSUARIOPARA
    {
        [Key]
        public long ID { get; set; }
        public int USUARIOAPLICACION_PARA { get; set; }
        public long MENSAJEID { get; set; }
        public bool LEIDO { get; set; }

        [ForeignKey(nameof(MENSAJEID))]
        [InverseProperty("MENSAJEUSUARIOPARA")]
        public virtual MENSAJE MENSAJE { get; set; }
        [ForeignKey(nameof(USUARIOAPLICACION_PARA))]
        [InverseProperty(nameof(USUARIOAPLICACION.MENSAJEUSUARIOPARA))]
        public virtual USUARIOAPLICACION USUARIOAPLICACION_PARANavigation { get; set; }
    }
}
