using System.ComponentModel.DataAnnotations.Schema;

namespace ESUR.Entidades
{
    public class EntidadBase
    {
        [Column("ACTIVO")]
        public bool Activo { get; set; } = true;
    }
}