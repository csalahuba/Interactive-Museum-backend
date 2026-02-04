namespace Museum.Models.DtoModels
{
    public class AuthResponseDto
    {
        public required string Username { get; set; }
        public required string Role { get; set; }
        public required string Message { get; set; }
    }
}
