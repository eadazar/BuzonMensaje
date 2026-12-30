using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuzonMensaje.Web.Models
{
    public partial class ADJUNTO
    {
        [Key]
        public long ID { get; set; }
        public long MENSAJEID { get; set; }
        [Required]
        [StringLength(500)]
        public string RUTA { get; set; }

        [ForeignKey(nameof(MENSAJEID))]
        [InverseProperty("ADJUNTO")]
        public virtual MENSAJE MENSAJE { get; set; }
    }
}
