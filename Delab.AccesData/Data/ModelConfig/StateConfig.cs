using Delab.Shared.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Delab.AccesData.Data.ModelConfig;

internal class StateConfig : IEntityTypeConfiguration<State>
{
    public void Configure(EntityTypeBuilder<State> builder)
    {
        builder.HasKey(e => e.SatateId);
        builder.HasIndex(e => new{ e.Name, e.CountryId} ).IsUnique();
        //protecion de borrado en cascada
        builder.HasOne(e => e.Country)
               .WithMany(e => e.States)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
