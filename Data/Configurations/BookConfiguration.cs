using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PustokMvcApp.Models;

namespace PustokMvcApp.Data.Configurations;

public sealed class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.ToTable("Books");
        builder.HasKey(book => book.Id);

        builder.Property(book => book.Name).IsRequired();
        builder.Property(book => book.Description).IsRequired();
        builder.Property(book => book.Code).IsRequired();
        builder.Property(book => book.DiscountPrice).HasPrecision(18, 2);
        builder.Property(book => book.Price).HasPrecision(18, 2);
        builder.Property(book => book.MainImageUrl).IsRequired(false);
        builder.Property(book => book.HoverImageUrl).IsRequired(false);

        builder.HasOne(book => book.Author)
            .WithMany(author => author.Books)
            .HasForeignKey(book => book.AuthorId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(book => book.BookImages)
            .WithOne(image => image.Book)
            .HasForeignKey(image => image.BookId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(book => book.BookTags)
            .WithMany(bookTag => bookTag.Books)
            .UsingEntity<Dictionary<string, object>>(
                "BookBookTag",
                right => right.HasOne<BookTag>()
                    .WithMany()
                    .HasForeignKey("BookTagsId")
                    .OnDelete(DeleteBehavior.Cascade),
                left => left.HasOne<Book>()
                    .WithMany()
                    .HasForeignKey("BooksId")
                    .OnDelete(DeleteBehavior.Cascade),
                join =>
                {
                    join.ToTable("BookBookTag");
                    join.HasKey("BookTagsId", "BooksId");
                    join.HasIndex("BooksId");
                });
    }
}
