using System.Text.Json.Serialization;

namespace AcademiaAPI.Models;

public class Checkin
{
    public int Id { get; set; }
    public int AlunoId { get; set; }
    public DateTime DataHora { get; set; }

    [JsonIgnore]
    public Aluno? Aluno { get; set; } // Navegação
}
