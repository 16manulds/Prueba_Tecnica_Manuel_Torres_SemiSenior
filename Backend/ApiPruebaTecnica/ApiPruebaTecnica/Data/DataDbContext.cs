using Microsoft.AspNetCore.Components.Web;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ApiPruebaTecnica.Data
{
    public class DataDbContext
    {
        private readonly string _cadenaSql;

        public DataDbContext(string cadenaSql)
        {
            _cadenaSql = cadenaSql;
        }


        public async Task<DataTable> EjecutaProcedimientoListarAsync(string procedimiento)
        {
            try
            {
                using(var conectarBd = new SqlConnection(_cadenaSql))
                {
                    using (var comando = new SqlCommand(procedimiento, conectarBd))
                    {
                        comando.CommandType = CommandType.StoredProcedure;
                        var tabla = new DataTable();
                        await conectarBd.OpenAsync();
                        using (var lector = await comando.ExecuteReaderAsync())
                        {
                            tabla.Load(lector);
                        }
                        return tabla;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al ejecutar el procedimiento {procedimiento}: {ex.Message}");
                throw;
            }
        }

        public async Task<T?> EjecutaProcedimientoAsync<T>(string procedimiento, IEnumerable<SqlParameter>? parametros = null, CancellationToken cancellationToken = default)
        {
            try
            {
                await using var connection = new SqlConnection(_cadenaSql);
                await using var command = new SqlCommand(procedimiento, connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                AgregarParametros(command, parametros);
                await connection.OpenAsync(cancellationToken);
                var result = await command.ExecuteScalarAsync(cancellationToken);

                if (result == null || result == DBNull.Value)
                {
                    return default;
                }

                var target = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);
                return (T?)Convert.ChangeType(result, target);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al ejecutar el procedimiento {procedimiento}: {ex.Message}");
                throw;
            }
        }


        public static void AgregarParametros(SqlCommand command, IEnumerable<SqlParameter>? parametros)
        {
            if (parametros != null)
            {
                foreach (var parametro in parametros)
                {
                    command.Parameters.Add(parametro);
                }
            }
        }

    }
}
