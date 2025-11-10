using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EBook.Models
{
    public class LoanConfiguration : IEntityTypeConfiguration<Loan>
    {
        public void Configure(EntityTypeBuilder<Loan> builder)
        {
            builder.HasKey(e=>e.Id);
            builder.Property(e => e.BorrowName).IsRequired().HasMaxLength(100);

            //Relation With Books
            builder.HasOne(e=>e.Book).WithMany(e=>e.loans).HasForeignKey(e=>e.BookID);
        }
    }
}
