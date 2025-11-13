namespace E_VotingSystem.Infrastructure.Entities
{
    public enum Role { Admin, Student }

    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public Role Role { get; set; }
    }
}
