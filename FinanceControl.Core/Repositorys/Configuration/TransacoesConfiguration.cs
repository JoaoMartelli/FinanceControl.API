using FinanceControl.Core.Domain.Dtos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinanceControl.Core.Repositorys.Mappings
{
    public class TransacoesConfiguration : IEntityTypeConfiguration<Transacao>
    {
        public void Configure(EntityTypeBuilder<Transacao> builder)
        {
            builder.ToTable("Transacoes");

            builder.HasKey(t => t.TransacaoId);

            builder.Property(t => t.TransacaoId)
                .HasColumnName("TransacaoId")
                .UseIdentityColumn();

            builder.Property(t => t.Descricao)
                .HasColumnName("Descricao")
                .HasMaxLength(500)
                .IsRequired();

            builder.Property(t => t.Valor)
                .HasColumnName("Valor")
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(t => t.Tipo)
                .HasColumnName("Tipo")
                .IsRequired()
                .HasConversion<int>();

            builder.Property(t => t.CategoriaId)
                .HasColumnName("CategoriaId")
                .IsRequired();

            builder.Property(t => t.PessoaId)
                .HasColumnName("PessoaId")
                .IsRequired();

            builder.HasOne(t => t.Categoria)
                .WithMany(c => c.Transacoes)
                .HasForeignKey(t => t.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.Pessoa)
                .WithMany(p => p.Transacoes)
                .HasForeignKey(t => t.PessoaId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
