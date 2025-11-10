using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EBook.Models
{
    public class BookConfiguration : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.HasKey(e=>e.Id);
            builder.Property(e=>e.Title).IsRequired().HasMaxLength(200);

            //Relation With Author
            builder.HasOne(e=>e.Author).WithMany(e=>e.Books).HasForeignKey(e=>e.AuthorID);

            //Relation With Category
            builder.HasOne(e => e.Category).WithMany(e => e.Books).HasForeignKey(e => e.CategoryID);
        }
    }
}
