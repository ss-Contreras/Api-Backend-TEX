using System;
using System.ComponentModel.DataAnnotations;
using EcommerceTEX_APIv01.Models;

namespace EcommerceTEX_APIv01.DTOs
{
    // DTO para crear un nuevo usuario
    public class UserCreateDTO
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

        [MaxLength(600)]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(254)]
        public string Email { get; set; }

        [MaxLength(100)]
        public string UserName { get; set; }

        [Required]
        public string Password { get; set; }

        public string ProfileImageUrl { get; set; }

        public UserRole Role { get; set; } = UserRole.Client;
    }
}