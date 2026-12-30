using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuzonMensaje.Web.Models
{
    public partial class USUARIOAPLICACION
    {
        public USUARIOAPLICACION()
        {
            CONTACTOUSUARIOAPLICACION_CONNavigation = new HashSet<CONTACTO>();
            CONTACTOUSUARIOAPLICACION_USUNavigation = new HashSet<CONTACTO>();
            MENSAJE = new HashSet<MENSAJE>();
            MENSAJEUSUARIOCC = new HashSet<MENSAJEUSUARIOCC>();
            MENSAJEUSUARIOOCU = new HashSet<MENSAJEUSUARIOOCU>();
            MENSAJEUSUARIOPARA = new HashSet<MENSAJEUSUARIOPARA>();
        }

        [Key]
        public int ID { get; set; }
        public int USUARIOID { get; set; }
        public int APLICACIONID { get; set; }

        [ForeignKey(nameof(APLICACIONID))]
        [InverseProperty("USUARIOAPLICACION")]
        public virtual APLICACION APLICACION { get; set; }
        [ForeignKey(nameof(USUARIOID))]
        [InverseProperty("USUARIOAPLICACION")]
        public virtual USUARIO USUARIO { get; set; }
        [InverseProperty(nameof(CONTACTO.USUARIOAPLICACION_CONNavigation))]
        public virtual ICollection<CONTACTO> CONTACTOUSUARIOAPLICACION_CONNavigation { get; set; }
        [InverseProperty(nameof(CONTACTO.USUARIOAPLICACION_USUNavigation))]
        public virtual ICollection<CONTACTO> CONTACTOUSUARIOAPLICACION_USUNavigation { get; set; }
        [InverseProperty("USUARIOAPLICACION_DENavigation")]
        public virtual ICollection<MENSAJE> MENSAJE { get; set; }
        [InverseProperty("USUARIOAPLICACION_CCNavigation")]
        public virtual ICollection<MENSAJEUSUARIOCC> MENSAJEUSUARIOCC { get; set; }
        [InverseProperty("USUARIOAPLICACION_OCUNavigation")]
        public virtual ICollection<MENSAJEUSUARIOOCU> MENSAJEUSUARIOOCU { get; set; }
        [InverseProperty("USUARIOAPLICACION_PARANavigation")]
        public virtual ICollection<MENSAJEUSUARIOPARA> MENSAJEUSUARIOPARA { get; set; }
    }
}
