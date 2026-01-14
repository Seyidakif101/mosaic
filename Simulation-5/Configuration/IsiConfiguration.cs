using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Simulation_5.Models;

namespace Simulation_5.Configuration
{
    public class IsiConfiguration : IEntityTypeConfiguration<Isi>
    {
        public void Configure(EntityTypeBuilder<Isi> builder)
        {
            builder.Property(x => x.Name).IsRequired().HasMaxLength(256);
        }
    }
}
