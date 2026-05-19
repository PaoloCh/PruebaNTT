using PruebaTecnicaBackend.Dtos.Response;

namespace PruebaTecnicaBackend.Interfaces
{
    public interface IPersonaRepository
    {
        Task<IEnumerable<PersonaResponseDto>> GetPersonasAsync(int cantidad);
    }
}
