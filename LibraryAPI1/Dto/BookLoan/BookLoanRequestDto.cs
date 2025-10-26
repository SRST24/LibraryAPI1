using System.ComponentModel.DataAnnotations;

namespace LibraryAPI1.Dto.BookLoan;

public class BookLoanRequestDto
{
    [Required]
    public int BookId { get; set; }
}