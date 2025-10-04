namespace prjAPI3.Models.catEmpleados
{
    public class clsCatEmpleados
    {
        public int intIdEmpleado { get; set; }
        public string strNombreCompleto { get; set; } = string.Empty;
        public string strCorreo { get; set; } = string.Empty;
        public double dblSueldo { get; set; }
        public string strFechaContratacion { get; set; } = string.Empty;
        public string strEstatus { get; set; } = string.Empty;
    }
}