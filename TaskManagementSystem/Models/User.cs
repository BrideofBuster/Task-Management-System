namespace TaskManagementSystem.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }="User"; // Default role is User
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
       
      
    }
}
