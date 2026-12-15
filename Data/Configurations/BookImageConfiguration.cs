using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PustokMvcApp.Models;

namespace PustokMvcApp.Data.Configurations;

public sealed class BookImageConfiguration : IEntityTypeConfiguration<BookImage>
{
    public void Configure(EntityTypeBuilder<BookImage> builder)
    {
        builder.ToTable("BookImages");
        builder.HasKey(image => image.Id);

        builder.Property(image => image.ImageUrl).IsRequired();

        builder.HasOne(image => image.Book)
            .WithMany(book => book.BookImages)
            .HasForeignKey(image => image.BookId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
