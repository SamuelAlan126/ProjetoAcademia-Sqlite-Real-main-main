
using System.Text.Json.Serialization;

namespace AcademiaAPI.Models
{
    public class Aluno
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;

        // Chave estrangeira para Plano
        public int PlanoId { get; set; }

        // Propriedade de navegação opcional
        [JsonIgnore] // Ignora na serialização para evitar erro no Swagger
        public Plano? Plano { get; set; }
    }
}
