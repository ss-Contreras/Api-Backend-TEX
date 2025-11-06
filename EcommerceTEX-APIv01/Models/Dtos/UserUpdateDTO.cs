using System.ComponentModel.DataAnnotations;

namespace EcommerceTEX_APIv01.Models.Dtos
{
    // DTO para actualizar usuario
    public class UserUpdateDTO
    {
        [Required]
        [MaxLength(150)]
        public string FirstName { get; set; }

        [Required]
        [MaxLength(150)]
        public string SecondName { get; set; }

        [MaxLength(150)]
        public string LastName { get; set; }

        [MaxLength(150)]
        public string SecondLastName { get; set; }

        [EmailAddress]
        [MaxLength(254)]
        public string Email { get; set; }

        [MaxLength(100)]
        public string UserName { get; set; }

        public string ProfileImageUrl { get; set; }

        public UserRole Role { get; set; }

        public bool IsActive { get; set; }
        public string FullName { get; set; }
    }

}
