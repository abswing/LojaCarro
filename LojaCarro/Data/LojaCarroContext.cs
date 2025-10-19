using Microsoft.EntityFrameworkCore;

namespace LojaCarro.Data
{
    public class LojaCarroContext : DbContext
    {
        public LojaCarroContext(DbContextOptions<LojaCarroContext> options)
            : base(options)
        {
        }

        public DbSet<LojaCarro.Models.Carro> Carro { get; set; } = default!;
        public DbSet<LojaCarro.Models.Cliente> Cliente { get; set; } = default!;
        public DbSet<LojaCarro.Models.Nota> Nota { get; set; } = default!;
        public DbSet<LojaCarro.Models.Vendedor> Vendedor { get; set; } = default!;
    }
}
