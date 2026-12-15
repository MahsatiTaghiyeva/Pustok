using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PustokMvcApp.Models;

namespace PustokMvcApp.Data.Configurations;

public sealed class SliderConfiguration : IEntityTypeConfiguration<Slider>
{
    public void Configure(EntityTypeBuilder<Slider> builder)
    {
        builder.ToTable("Sliders");
        builder.HasKey(slider => slider.Id);

        builder.Property(slider => slider.Title).IsRequired();
        builder.Property(slider => slider.Description).IsRequired();
        builder.Property(slider => slider.ImageUrl).IsRequired(false);
        builder.Property(slider => slider.ButtonText).IsRequired();
        builder.Property(slider => slider.ButtonUrl).IsRequired();
    }
}
