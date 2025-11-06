namespace EcommerceTEX_APIv01.Models.Dtos
{
    public class UserLoginResponseDTO
    {
        public int Id { get; set; }

        public string FullName { get; set; }

        public string Email { get; set; }

        public string ProfileImageUrl { get; set; }

        public UserRole Role { get; set; }

        public string Token { get; set; }
    }
}
