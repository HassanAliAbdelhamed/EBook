namespace EBook.Models
{
    public class Loan
    {
        public int Id { get; set; }
        public string BorrowName { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public int BookID { get; set; }
        public Book? Book { get; set; }
    }
}
