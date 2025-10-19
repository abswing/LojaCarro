namespace LojaCarro.Models
{
    public class Vendedor
    {
        public int Id { get; set; }
        public required string Nome { get; set; }
        public int DataAdmissao { get; set; }
        public int Matricula { get; set; }
        public decimal Salario { get; set; }

        
        public decimal CalcularComissao()
            {
                decimal comissaoTotal = 0;
                const decimal percentualComissao = 0.05m; // 5%

                if (Notas != null)
                {
                    foreach (var nota in Notas)
                    {
                        comissaoTotal += nota.ValorVenda * percentualComissao;
                    }
                }

                return comissaoTotal;
            }
        public  ICollection<Nota> Notas { get; set; }
    }
}
