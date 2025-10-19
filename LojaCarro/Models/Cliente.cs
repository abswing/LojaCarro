using System.ComponentModel.DataAnnotations;

namespace LojaCarro.Models
{
    public class Cliente
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public DateTime DataNacimento { get; set; }

        public string Email { get; set; }
        public string Telefone { get; set; }
        public string Endereco { get; set; }
        public string Cpf { get; set; }

        public ICollection<Nota> Notas { get; set; }

    }
}
