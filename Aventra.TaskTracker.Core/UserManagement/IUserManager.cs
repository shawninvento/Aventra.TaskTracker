using System.Threading;
using System.Threading.Tasks;
using Aventra.TaskTracker.Core.UserManagement.Models;

namespace Aventra.TaskTracker.Core.UserManagement
{
    public interface IUserManager
    {
        Task<CreateUserResponse> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken = default);

        Task<AuthenticateUserResponse> AuthenticateUserAsync(AuthenticateUserRequest request, CancellationToken cancellationToken = default);
    }
}
