using ApiPruebaTecnica.Modelos;

namespace ApiPruebaTecnica.Repositorios.IRepositorios
{
    public interface IPacienteRepositorio
    {
        Task<List<Paciente>> ListarPacientesAsync();

        Task<int> CrearPacienteAsync(Paciente paciente, CancellationToken cancellationToken = default);
    }
}
