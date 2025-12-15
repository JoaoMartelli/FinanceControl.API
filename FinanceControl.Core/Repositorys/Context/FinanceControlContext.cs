using System.Data;
using FinanceControl.Core.Domain.Dtos;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace FinanceControl.Core.Repositorys.Context
{
    public class FinanceControlContext : DbContext
    {
        public FinanceControlContext()
        {
        }

        public FinanceControlContext(DbContextOptions<FinanceControlContext> options) : base(options)
        {
        }

        public IDbConnection CriarConexao()
        {
            if (string.IsNullOrEmpty(DatabaseConfiguration.ConnectionString))
                throw new InvalidOperationException("ConnectionString não foi configurada. Configure DatabaseConfiguration.ConnectionString no Program.cs");

            return new SqlConnection(DatabaseConfiguration.ConnectionString);
        }

        public DbSet<Pessoa> Pessoas { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Transacao> Transacoes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(FinanceControlContext).Assembly);
        }
    }
}
