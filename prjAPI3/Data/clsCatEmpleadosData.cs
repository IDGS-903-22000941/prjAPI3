using System.Data;
using System.Data.SqlClient;
using prjAPI3.Models.catEmpleados;

namespace prjAPI3.Data
{
    public class clsCatEmpleadosData
    {
        private readonly string conexion;

        public clsCatEmpleadosData(IConfiguration configuration)
        {
            conexion = configuration.GetConnectionString("CadenaSQL")
                         ?? throw new InvalidOperationException("La cadena de conexión 'CadenaSQL' no fue encontrada.");
        }

        public async Task<List<clsCatEmpleados>> ListaEmpleados()
        {
            List<clsCatEmpleados> lista = new List<clsCatEmpleados>();

            using (var con = new SqlConnection(conexion))
            {
                await con.OpenAsync();

                SqlCommand cmd = new SqlCommand("sp_listaEmpleados", con);
                cmd.CommandType = CommandType.StoredProcedure;

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        lista.Add(new clsCatEmpleados
                        {
                            intIdEmpleado = Convert.ToInt32(reader["IDEMPLEADO"]),
                            strNombreCompleto = reader["NOMBRECOMPLETO"].ToString()!,
                            strCorreo = reader["CORREO"].ToString()!,
                            dblSueldo = Convert.ToDouble(reader["SUELDO"]),
                            strFechaContratacion = reader["FECHACONTRATO"].ToString()!,
                            strEstatus = reader["ESTATUS"].ToString()!
                        });
                    }
                }
            }
            return lista;
        }

        public async Task<clsCatEmpleados?> ObtenerEmpleado(int pintIdEmpleado)
        {
            clsCatEmpleados? objEmpleado = null;

            using (var con = new SqlConnection(conexion))
            {
                await con.OpenAsync();

                SqlCommand cmd = new SqlCommand("sp_obtenerEmpleados", con);
                cmd.Parameters.AddWithValue("@IdEmpleado", pintIdEmpleado);
                cmd.CommandType = CommandType.StoredProcedure;

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        objEmpleado = new clsCatEmpleados
                        {
                            intIdEmpleado = Convert.ToInt32(reader["IDEMPLEADO"]),
                            strNombreCompleto = reader["NOMBRECOMPLETO"].ToString()!,
                            strCorreo = reader["CORREO"].ToString()!,
                            dblSueldo = Convert.ToDouble(reader["SUELDO"]),
                            strFechaContratacion = reader["FECHACONTRATO"].ToString()!,
                            strEstatus = reader["ESTATUS"].ToString()!
                        };
                    }
                }
            }
            return objEmpleado;
        }

        public async Task<bool> CrearEmpleado(clsCatEmpleados pobjCatEmpleado)
        {
            using (var con = new SqlConnection(conexion))
            {
                await con.OpenAsync();

                SqlCommand cmd = new SqlCommand("sp_crearEmpleado", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@NombreCompleto", pobjCatEmpleado.strNombreCompleto);
                cmd.Parameters.AddWithValue("@Correo", pobjCatEmpleado.strCorreo);
                cmd.Parameters.Add("@Sueldo", SqlDbType.Money).Value = pobjCatEmpleado.dblSueldo;
                cmd.Parameters.AddWithValue("@FechaContrato", pobjCatEmpleado.strFechaContratacion);
                cmd.Parameters.AddWithValue("@Estatus", pobjCatEmpleado.strEstatus);

                try
                {
                    int filasAfectadas = await cmd.ExecuteNonQueryAsync();
                    return filasAfectadas > 0;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error al crear empleado: {ex.Message}");
                    return false;
                }
            }
        }

        public async Task<bool> EditarEmpleado(clsCatEmpleados pobjCatEmpleado)
        {
            using (var con = new SqlConnection(conexion))
            {
                await con.OpenAsync();

                SqlCommand cmd = new SqlCommand("sp_editarEmpleado", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@IdEmpleado", pobjCatEmpleado.intIdEmpleado);
                cmd.Parameters.AddWithValue("@NombreCompleto", pobjCatEmpleado.strNombreCompleto);
                cmd.Parameters.AddWithValue("@Correo", pobjCatEmpleado.strCorreo);
                cmd.Parameters.Add("@Sueldo", SqlDbType.Money).Value = pobjCatEmpleado.dblSueldo;
                cmd.Parameters.AddWithValue("@FechaContrato", pobjCatEmpleado.strFechaContratacion);
                cmd.Parameters.AddWithValue("@Estatus", pobjCatEmpleado.strEstatus);

                try
                {
                    int filasAfectadas = await cmd.ExecuteNonQueryAsync();
                    return filasAfectadas > 0;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error al editar empleado: {ex.Message}");
                    return false;
                }
            }
        }

        public async Task<bool> EliminarEmpleado(int pintIdEmpleado)
        {
            using (var con = new SqlConnection(conexion))
            {
                await con.OpenAsync();

                SqlCommand cmd = new SqlCommand("sp_eliminarEmpleado", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@IdEmpleado", pintIdEmpleado);

                try
                {
                    int filasAfectadas = await cmd.ExecuteNonQueryAsync();
                    return filasAfectadas > 0;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error al eliminar empleado: {ex.Message}");
                    return false;
                }
            }
        }
    }
}