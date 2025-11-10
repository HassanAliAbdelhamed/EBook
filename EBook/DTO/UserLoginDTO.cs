using System.ComponentModel.DataAnnotations;

namespace EBook.DTO
{
    public class UserLoginDTO
    {
        [Required(ErrorMessage = "Email is required.")]
        [Display(Name = "Email")]
        public string Email { get; set; }
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Email is required.")]
        public string Password { get; set; }
        public bool RememberMe { get; set; }
    }
}
