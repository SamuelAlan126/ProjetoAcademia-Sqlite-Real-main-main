namespace AcademiaAPI.Models
{
    public class Plano
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public decimal ValorMensal { get; set; }
        public int DuracaoMeses { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
    }
}