using FinanceControl.Core.Domain.Dtos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinanceControl.Core.Repositorys.Mappings
{
    public class CategoriaConfiguration : IEntityTypeConfiguration<Categoria>
    {
        public void Configure(EntityTypeBuilder<Categoria> builder)
        {
            builder.ToTable("Categorias");

            builder.HasKey(c => c.CategoriaId);

            builder.Property(c => c.CategoriaId)
                .HasColumnName("CategoriaId")
                .UseIdentityColumn();

            builder.Property(c => c.Descricao)
                .HasColumnName("Descricao")
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(c => c.Finalidade)
                .HasColumnName("Finalidade")
                .IsRequired()
                .HasConversion<int>();
        }
    }
}
