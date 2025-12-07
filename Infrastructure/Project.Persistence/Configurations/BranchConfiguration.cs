using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Project.Domain.Entities;

namespace Project.Persistence.Configurations
{
    public class BranchConfiguration : BaseConfiguration<Branch>
    {
        public override void Configure(EntityTypeBuilder<Branch> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.BranchName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.Address)
                .HasMaxLength(200);

            builder.HasMany(x => x.Customers)
                   .WithOne(x => x.Branch)
                   .HasForeignKey(x => x.BranchId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.Accounts)
                   .WithOne(x => x.Branch)
                   .HasForeignKey(x => x.BranchId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
