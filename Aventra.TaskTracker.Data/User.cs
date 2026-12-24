using System;

namespace Aventra.TaskTracker.Data
{
    public class User
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public DateTime CreatedDate { get; set; }
        public UserPassword Password { get; set; }
    }
}
