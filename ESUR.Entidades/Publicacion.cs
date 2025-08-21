using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ESUR.Entidades
{
    [Table(name: "TBL_PUBLICACIONES")]
    public class Publicacion : EntidadBase
    {
        [Column(name: "ID_PUBLICACION"), DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Column(name: "TIPO_PROPIEDAD"), MaxLength(50)]
        public string TipoPropiedad { get; set; }

        [Column(name: "TIPO_OPERACION"), MaxLength(50)]
        public string TipoOperacion { get; set; }

        [Column(name: "DESCRIPCION"), MaxLength(1000)]
        public string Descripcion { get; set; }

        [Column(name: "AMBIENTES")]
        public int Ambientes { get; set; }

        // Usamos TypeName para el decimal, como en tu estilo
        [Column(name: "M2", TypeName = "decimal(10,2)")]
        public decimal M2 { get; set; }

        [Column(name: "ANTIGUEDAD")]
        public int Antiguedad { get; set; }

        [Column(name: "LATITUD", TypeName = "decimal(9,6)")]
        public decimal Latitud { get; set; }

        [Column(name: "LONGITUD", TypeName = "decimal(9,6)")]
        public decimal Longitud { get; set; }

        // Colección sin anotaciones extra, EF la resuelve por convención
        public virtual List<PublicacionImagen> Imagenes { get; set; }
    }
}
