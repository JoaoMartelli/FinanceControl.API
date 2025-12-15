using FinanceControl.Core.Domain.Dtos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinanceControl.Core.Repositorys.Mappings
{
    public class PessoaConfiguration : IEntityTypeConfiguration<Pessoa>
    {
        public void Configure(EntityTypeBuilder<Pessoa> builder)
        {
            builder.ToTable("Pessoas");

            builder.HasKey(p => p.PessoaId);

            builder.Property(p => p.PessoaId)
                .HasColumnName("PessoaId")
                .UseIdentityColumn();

            builder.Property(p => p.Nome)
                .HasColumnName("Nome")
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(p => p.Idade)
                .HasColumnName("Idade")
                .IsRequired();
        }
    }
}
