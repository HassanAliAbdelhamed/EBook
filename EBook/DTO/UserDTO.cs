using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace EBook.DTO
{
    public class UserDTO
    {
        [Required(ErrorMessage ="You Must Enter Email")]
        [MaxLength(50, ErrorMessage="Email Must Be Less Than 50")]
        [MinLength(5,ErrorMessage ="Email Must Be More Than 5")]
        [EmailAddress(ErrorMessage ="Must Be As @examble.com")]
        public string Email { get; set; }
        [Display(Name = "User Name")]
        [Required(ErrorMessage = "You Must Enter User Name")]
        public string UserName { get; set; }
        [Display(Name = "Password")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Display(Name = "Password")]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }
    }
}
