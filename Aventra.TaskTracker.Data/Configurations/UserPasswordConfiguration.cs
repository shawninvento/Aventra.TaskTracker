using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Aventra.TaskTracker.Data.Configurations
{
    public class UserPasswordConfiguration : IEntityTypeConfiguration<UserPassword>
    {
        public void Configure(EntityTypeBuilder<UserPassword> builder)
        {
            builder.ToTable("t_user_password");

            builder.HasKey(x => x.UserId);

            builder.Property(x => x.UserId)
                .HasColumnName("user_id")
                .ValueGeneratedNever();

            builder.Property(x => x.PasswordSalt)
                .HasColumnName("password_salt")
                .HasMaxLength(64)
                .IsRequired();

            builder.Property(x => x.PasswordHash)
                .HasColumnName("password_hash")
                .HasMaxLength(64)
                .IsRequired();

            builder.Property(x => x.Iterations)
                .HasColumnName("iterations")
                .IsRequired();

            builder.Property(x => x.HashAlgorithm)
                .HasColumnName("hash_algorithm")
                .IsRequired();

            builder.HasOne(x => x.User)
                .WithOne(x => x.Password)
                .HasForeignKey<UserPassword>(x => x.UserId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
