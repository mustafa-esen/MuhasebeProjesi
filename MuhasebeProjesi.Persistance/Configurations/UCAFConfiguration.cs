using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuhasebeProjesi.Domain.CompanyEntities;
using MuhasebeProjesi.Persistance.Constants;

namespace MuhasebeProjesi.Persistance.Configurations
{
    public sealed class UCAFConfiguration : IEntityTypeConfiguration<UniformChartOfAccount>
    {
        public void Configure(EntityTypeBuilder<UniformChartOfAccount> builder)
        {
            builder.ToTable(TableNames.UniformChartOfAccount);
            builder.HasKey(p => p.Id);
        }
    }
}
