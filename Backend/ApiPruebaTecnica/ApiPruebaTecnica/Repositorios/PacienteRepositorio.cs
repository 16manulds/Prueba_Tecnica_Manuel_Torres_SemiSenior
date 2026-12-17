using ApiPruebaTecnica.Data;
using ApiPruebaTecnica.Modelos;
using ApiPruebaTecnica.Repositorios.IRepositorios;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ApiPruebaTecnica.Repositorios
{
    public class PacienteRepositorio : IPacienteRepositorio
    {
        private readonly DataDbContext _context;

        public PacienteRepositorio(DataDbContext context)
        {
            _context = context;
        }


        public async Task<List<Paciente>> ListarPacientesAsync()
        {
            var procedimiento = "sp_ListarPacientes";
            try
            {
                var tabla = await _context.EjecutaProcedimientoListarAsync(procedimiento);
                var pacientes = new List<Paciente>();
                foreach (DataRow fila in tabla.Rows)
                {
                    var paciente = new Paciente
                    {
                        IdPaciente = Convert.ToInt32(fila["IdPaciente"]),
                        TipoDocumento = fila["TipoDocumento"].ToString(),
                        Documento = fila["Documento"].ToString(),
                        NombrePaciente = fila["NombrePaciente"].ToString(),
                        FechaNacimiento = Convert.ToDateTime(fila["FechaNacimiento"]),
                        Correo = fila["Correo"].ToString(),
                        Genero = fila["Genero"].ToString(),
                        Direccion = fila["Direccion"].ToString(),
                        Telefono = fila["Telefono"].ToString(),
                        Activo = Convert.ToInt32(fila["Activo"])
                    };
                    pacientes.Add(paciente);
                }
                return pacientes;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message + ". al llamar alprocedimiento: " + procedimiento);
                throw;
            }
        }

        public async Task<int> CrearPacienteAsync(Paciente model, CancellationToken cancellationToken = default)
        {
            var procedimiento = "sp_CrearPaciente";
            try
            {
                var parametros = new List<SqlParameter>
                {
                    new SqlParameter("@TipoDocumento", model.TipoDocumento ?? (object)DBNull.Value),
                    new SqlParameter("@Documento", model.Documento ?? (object)DBNull.Value),
                    new SqlParameter("@NombrePaciente", model.NombrePaciente ?? (object)DBNull.Value),
                    new SqlParameter("@FechaNacimiento", model.FechaNacimiento),
                    new SqlParameter("@Correo", model.Correo ?? (object)DBNull.Value),
                    new SqlParameter("@Genero", model.Genero ?? (object)DBNull.Value),
                    new SqlParameter("@Direccion", model.Direccion ?? (object)DBNull.Value),
                    new SqlParameter("@Telefono", model.Telefono),
                    new SqlParameter("@Activo", model.Activo)
                };

                var resultado = await _context.EjecutaProcedimientoAsync<int>(procedimiento, parametros, cancellationToken);

                if (resultado <= 0)
                {
                    return 0;
                }

                return resultado;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message + ". al llamar alprocedimiento: " + procedimiento);
                throw;
            }
        }

    }
}
