namespace ESUR.Web.ViewModels
{
    public class PublicacionVM
    {
        public int Id { get; set; }                 // 0 en alta
        public string TipoPropiedad { get; set; }   // ej. "Departamento"
        public string TipoOperacion { get; set; }   // ej. "Alquiler" / "Venta"
        public string Descripcion { get; set; }
        public int Ambientes { get; set; }
        public decimal M2 { get; set; }
        public int Antiguedad { get; set; }
        public decimal Latitud { get; set; }
        public decimal Longitud { get; set; }
        public bool Activo { get; set; } = true;

        // URLs de imágenes
        public List<string> Imagenes { get; set; } = new();
    }
}
