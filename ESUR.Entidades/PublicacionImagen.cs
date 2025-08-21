using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ESUR.Entidades
{
    [Table(name: "TBL_PUBLICACION_IMAGENES")]
    public class PublicacionImagen : EntidadBase
    {
        [Column(name: "ID_IMAGEN"), DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Column(name: "URL"), MaxLength(1024)]
        public string Url { get; set; }

        [Column(name: "ID_PUBLICACION")]
        public int IdPublicacion { get; set; }

        [ForeignKey("IdPublicacion")]
        public virtual Publicacion Publicacion { get; set; }
    }
}
