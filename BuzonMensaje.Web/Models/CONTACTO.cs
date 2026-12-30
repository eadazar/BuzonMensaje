using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuzonMensaje.Web.Models
{
    public partial class CONTACTO
    {
        [Key]
        public int ID { get; set; }
        public int USUARIOAPLICACION_USU { get; set; }
        public int USUARIOAPLICACION_CON { get; set; }

        [ForeignKey(nameof(USUARIOAPLICACION_CON))]
        [InverseProperty(nameof(USUARIOAPLICACION.CONTACTOUSUARIOAPLICACION_CONNavigation))]
        public virtual USUARIOAPLICACION USUARIOAPLICACION_CONNavigation { get; set; }
        [ForeignKey(nameof(USUARIOAPLICACION_USU))]
        [InverseProperty(nameof(USUARIOAPLICACION.CONTACTOUSUARIOAPLICACION_USUNavigation))]
        public virtual USUARIOAPLICACION USUARIOAPLICACION_USUNavigation { get; set; }
    }
}
