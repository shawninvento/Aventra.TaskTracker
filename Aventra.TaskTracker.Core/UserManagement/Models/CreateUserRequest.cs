using System.ComponentModel.DataAnnotations;

namespace Aventra.TaskTracker.Core.UserManagement.Models
{
    public class CreateUserRequest
    {
        [Required(ErrorMessage = UserValidationCodes.UserNameRequired)]
        [MaxLength(255, ErrorMessage = UserValidationCodes.UserNameTooLong)]
        public string UserName { get; init; }

        [Required(ErrorMessage = UserValidationCodes.PasswordRequired)]
        public string Password { get; init; }
    }
}
