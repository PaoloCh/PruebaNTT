using PruebaTecnicaBackend.Dtos.Response;
using PruebaTecnicaBackend.Interfaces;
using System.Text.Json;

namespace PruebaTecnicaBackend.Repositories
{
    public class PersonaRepository : IPersonaRepository
    {
        private readonly HttpClient _httpClient;

        public PersonaRepository(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IEnumerable<PersonaResponseDto>> GetPersonasAsync(int cantidad)
        {
            var response = await _httpClient.GetAsync($"https://randomuser.me/api/?results={cantidad}");

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException("Error al invocar la API externa");
            }

            var content = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(content);
            var results = doc.RootElement.GetProperty("results");

            var listaPersonas = new List<PersonaResponseDto>();

            foreach (var user in results.EnumerateArray())
            {
                var nombreCompleto = $"{user.GetProperty("name").GetProperty("first").GetString()} {user.GetProperty("name").GetProperty("last").GetString()}";
                var calle = user.GetProperty("location").GetProperty("street");
                var ubicacionCompleta = $"{calle.GetProperty("name").GetString()} {calle.GetProperty("number")}, {user.GetProperty("location").GetProperty("city").GetString()}, {user.GetProperty("location").GetProperty("country").GetString()}";

                var fechaNacRaw = user.GetProperty("dob").GetProperty("date").GetString();
                var fechaNacimientoFormateada = DateTime.TryParse(fechaNacRaw, out DateTime date)
                    ? date.ToString("dd/MM/yyyy")
                    : string.Empty;

                listaPersonas.Add(new PersonaResponseDto
                {
                    Nombre = nombreCompleto,
                    Genero = user.GetProperty("gender").GetString() == "female" ? "Femenino" : "Masculino",
                    Ubicacion = ubicacionCompleta,
                    CorreoElectronico = user.GetProperty("email").GetString() ?? string.Empty,
                    FechaNacimiento = fechaNacimientoFormateada,
                    Fotografia = user.GetProperty("picture").GetProperty("large").GetString() ?? string.Empty
                });
            }

            return listaPersonas;

        }
    }
}
