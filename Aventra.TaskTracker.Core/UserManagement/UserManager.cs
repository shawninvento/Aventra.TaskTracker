using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using Aventra.TaskTracker.Core.Extensions;
using Aventra.TaskTracker.Core.Models;
using Aventra.TaskTracker.Core.UserManagement.Models;
using Aventra.TaskTracker.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Aventra.TaskTracker.Core.UserManagement
{
    public class UserManager : IUserManager
    {
        private const int Pbkdf2Sha512 = 1;
        private const int PasswordIterations = 220_000;
        private readonly TaskTrackerDb _db;

        public UserManager(TaskTrackerDb db)
        {
            _db = db;
        }

        public async Task<CreateUserResponse> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (!request.TryValidate(out IReadOnlyList<ValidationError> errors))
            {
                return new CreateUserResponse
                {
                    Status = CreateUserStatus.ValidationFailed,
                    ValidationErrors = errors
                };
            }

            User user = null;
            try
            {
                byte[] salt = RandomNumberGenerator.GetBytes(64);
                byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                    request.Password, salt, PasswordIterations, HashAlgorithmName.SHA512, 64);

                cancellationToken.ThrowIfCancellationRequested();

                user = new User
                {
                    UserName = request.UserName.Trim(),
                    CreatedDate = DateTime.UtcNow,
                    Password = new UserPassword
                    {
                        PasswordSalt = salt,
                        PasswordHash = hash,
                        Iterations = PasswordIterations,
                        HashAlgorithm = Pbkdf2Sha512
                    }
                };

                _db.Users.Add(user);
                await _db.SaveChangesAsync(cancellationToken);

                return new CreateUserResponse
                {
                    Status = CreateUserStatus.Success,
                    Data = user.UserId
                };
            }
            catch (Exception ex)
            {
                if (user != null)
                {
                    _db.Entry(user.Password).State = EntityState.Detached;
                    _db.Entry(user).State = EntityState.Detached;
                }

                if (ex is OperationCanceledException)
                {
                    throw;
                }

                if (ex is DbUpdateException { InnerException: SqlException sql } &&
                    sql.Number is 2601 or 2627 &&
                    sql.Message.Contains("IX_t_user_user_name", StringComparison.OrdinalIgnoreCase))
                {
                    return new CreateUserResponse { Status = CreateUserStatus.DuplicateUserName };
                }

                return new CreateUserResponse
                {
                    Status = CreateUserStatus.Failed,
                    Exception = ex
                };
            }
        }

        public Task<AuthenticateUserResponse> AuthenticateUserAsync(AuthenticateUserRequest request, CancellationToken cancellationToken = default)
            => throw new NotImplementedException();
    }
}
