using System.ComponentModel.DataAnnotations;

namespace EcommerceTEX_APIv01.Models.Dtos
{
    public class UserLoginDTO
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        public string EmailOrUserName { get; set; }
    }
}
