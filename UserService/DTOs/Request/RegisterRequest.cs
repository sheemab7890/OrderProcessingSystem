namespace UserService.DTOs.Request
{
    public class RegisterRequest
    {
        public string Name { get; set; } = "";

        public string Email { get; set; } = "";

        public string Password { get; set; } = "";
    }
}
