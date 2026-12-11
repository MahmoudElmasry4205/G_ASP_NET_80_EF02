using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using G_ASP_NET_80_EF02.Models;

namespace G_ASP_NET_80_EF02.Configurations
{
    public class OrganizerProfileConfiguration : IEntityTypeConfiguration<OrganizerProfile>
    {
        public void Configure(EntityTypeBuilder<OrganizerProfile> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Biography)
                   .IsRequired();

            builder.Property(p => p.Website)
                   .IsRequired();

            builder.Property(p => p.Logo)
                   .IsRequired();

            builder.HasOne(p => p.Organizer)
                   .WithOne(o => o.OrganizerProfile)
                   .HasForeignKey<OrganizerProfile>(p => p.OrganizerId);
        }
    }
}