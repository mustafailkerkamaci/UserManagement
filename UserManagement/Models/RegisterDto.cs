using System.ComponentModel.DataAnnotations;

namespace UserManagement.Models
{
    public class RegisterDto
    {

        [Required]
        [EmailAddress] // alanin e posta formatinda olmasini saglar.
        public string Email { get; set; }


        [Required]
        [StringLength(100, MinimumLength = 6)]
        public string Password { get; set; }





    }
}
