using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PustokMvcApp.Models;

namespace PustokMvcApp.Data.Configurations;

public sealed class AuthorConfiguration : IEntityTypeConfiguration<Author>
{
    public void Configure(EntityTypeBuilder<Author> builder)
    {
        builder.ToTable("Authors");
        builder.HasKey(author => author.Id);

        builder.Property(author => author.FullName).IsRequired();
        builder.Property(author => author.Description).IsRequired(false);
        builder.Property(author => author.ImageUrl).IsRequired(false);

        builder.HasMany(author => author.Books)
            .WithOne(book => book.Author)
            .HasForeignKey(book => book.AuthorId)
            // Preserve books when an author is removed; the FK blocks deletion until books are reassigned.
            .OnDelete(DeleteBehavior.Restrict);
    }
}
