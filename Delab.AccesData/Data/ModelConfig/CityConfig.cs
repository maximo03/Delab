
using Delab.Shared.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Delab.AccesData.Data.ModelConfig;

public class CityConfig : IEntityTypeConfiguration<Delab.Shared.Entities.City>
{
    public void Configure(EntityTypeBuilder<City> builder)
    {
        builder.HasKey(e => e.CityId);
        builder.HasIndex(e => new { e.Name, e.StateId }).IsUnique();
        //protecion de borrado en cascada
        builder.HasOne(e => e.State)
               .WithMany(e => e.Cities)
               .OnDelete(DeleteBehavior.Restrict);
    }
    
}
