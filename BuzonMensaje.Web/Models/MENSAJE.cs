using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuzonMensaje.Web.Models
{
    public partial class MENSAJE
    {
        public MENSAJE()
        {
            ADJUNTO = new HashSet<ADJUNTO>();
            MENSAJEUSUARIOCC = new HashSet<MENSAJEUSUARIOCC>();
            MENSAJEUSUARIOOCU = new HashSet<MENSAJEUSUARIOOCU>();
            MENSAJEUSUARIOPARA = new HashSet<MENSAJEUSUARIOPARA>();
        }

        [Key]
        public long ID { get; set; }
        public int USUARIOAPLICACION_DE { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime FECHAHORA { get; set; }
        [Required]
        [StringLength(500)]
        public string ASUNTO { get; set; }
        [Required]
        public string CONTENIDO { get; set; }

        [ForeignKey(nameof(USUARIOAPLICACION_DE))]
        [InverseProperty(nameof(USUARIOAPLICACION.MENSAJE))]
        public virtual USUARIOAPLICACION USUARIOAPLICACION_DENavigation { get; set; }
        [InverseProperty("MENSAJE")]
        public virtual ICollection<ADJUNTO> ADJUNTO { get; set; }
        [InverseProperty("MENSAJE")]
        public virtual ICollection<MENSAJEUSUARIOCC> MENSAJEUSUARIOCC { get; set; }
        [InverseProperty("MENSAJE")]
        public virtual ICollection<MENSAJEUSUARIOOCU> MENSAJEUSUARIOOCU { get; set; }
        [InverseProperty("MENSAJE")]
        public virtual ICollection<MENSAJEUSUARIOPARA> MENSAJEUSUARIOPARA { get; set; }
    }
}
