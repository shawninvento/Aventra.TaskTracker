namespace Aventra.TaskTracker.Data
{
    public class UserPassword
    {
        public int UserId { get; set; }
        public byte[] PasswordSalt { get; set; }
        public byte[] PasswordHash { get; set; }
        public int Iterations { get; set; }
        public int HashAlgorithm { get; set; }
        public User User { get; set; }
    }
}
