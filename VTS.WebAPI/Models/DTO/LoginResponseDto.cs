namespace VTS.WebAPI.Models.DTO
{
    public class LoginResponseDto
    {
        public int UserID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
    }
}
