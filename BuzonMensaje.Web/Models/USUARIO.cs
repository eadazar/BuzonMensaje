using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuzonMensaje.Web.Models
{
    public partial class USUARIO
    {
        public USUARIO()
        {
            USUARIOAPLICACION = new HashSet<USUARIOAPLICACION>();
        }

        [Key]
        public int ID { get; set; }
        [Required]
        [StringLength(50)]
        public string LOGIN { get; set; }
        [Required]
        [StringLength(500)]
        public string CLAVE { get; set; }
        [Required]
        [StringLength(100)]
        public string EMAIL { get; set; }
        public bool INTERNO { get; set; }

        [InverseProperty("USUARIO")]
        public virtual ICollection<USUARIOAPLICACION> USUARIOAPLICACION { get; set; }
    }
}
