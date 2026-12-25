using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PustokMvcApp.Models;
namespace PustokMvcApp.Data.Configurations;
public sealed class BookCommentConfiguration : IEntityTypeConfiguration<BookComment>
{
    public void Configure(EntityTypeBuilder<BookComment> b)
    {
        b.ToTable("BookComments"); b.HasKey(x => x.Id);
        b.Property(x => x.Content).IsRequired().HasMaxLength(2000);
        b.HasOne(x => x.Book).WithMany(x => x.Comments).HasForeignKey(x => x.BookId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.User).WithMany(x => x.Comments).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}
