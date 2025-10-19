namespace LojaCarro.Models
{
    public class Carro
    {
        public int Id { get; set; }
        public required string Marca { get; set; }
        public required string Modelo { get; set; }
        public int AnoFabricacao { get; set; }
        public int AnoModelo { get; set; }
        public decimal Preco { get; set; }
        public int Chassi { get; set; }

        public ICollection<Nota> Notas { get; set; }

    }
}
