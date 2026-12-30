using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuzonMensaje.Web.Models
{
    public partial class APLICACION
    {
        public APLICACION()
        {
            USUARIOAPLICACION = new HashSet<USUARIOAPLICACION>();
        }

        [Key]
        public int ID { get; set; }
        public int CODIGO { get; set; }
        [Required]
        [StringLength(100)]
        public string NOMBRE { get; set; }

        [InverseProperty("APLICACION")]
        public virtual ICollection<USUARIOAPLICACION> USUARIOAPLICACION { get; set; }
    }
}
