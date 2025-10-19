namespace LojaCarro.Models
{
    public class Nota
    {
        public int Id { get; set; }
        public int NumeroNota { get; set; }
        public DateTime DataEmissao { get; set; }
        public string Garantia { get; set; }
        public decimal ValorVenda { get; set; }

        //FKEYS
        public int ClienteId { get; set; }
        public int VendedorId { get; set; }
        public int CarroId { get; set; }



    }
}
