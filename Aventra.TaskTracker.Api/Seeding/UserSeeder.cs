using System;
using System.IO;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;
using Aventra.TaskTracker.Core.UserManagement;
using Aventra.TaskTracker.Core.UserManagement.Models;
using Aventra.TaskTracker.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Aventra.TaskTracker.Api.Seeding
{
    public class UserSeeder
    {
        private readonly TaskTrackerDb _db;
        private readonly IUserManager _userManager;
        private readonly UserSeedingOptions _options;
        private readonly ILogger<UserSeeder> _logger;

        public UserSeeder(TaskTrackerDb db, IUserManager userManager, IOptions<UserSeedingOptions> options,
            ILogger<UserSeeder> logger)
        {
            _db = db;
            _userManager = userManager;
            _options = options.Value;
            _logger = logger;
        }

        public async Task SeedAsync(CancellationToken cancellationToken = default)
        {
            if (!_options.Enabled)
            {
                return;
            }

            string userName = _options.UserName?.Trim();
            if (string.IsNullOrEmpty(userName) || userName.Length > 255 || userName.Contains('\r') || userName.Contains('\n'))
            {
                throw new InvalidOperationException("Configure a valid UserSeeding:UserName.");
            }

            if (await _db.Users.AnyAsync(user => user.UserName == userName, cancellationToken))
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(_options.OutputDirectory) || !Path.IsPathFullyQualified(_options.OutputDirectory))
            {
                throw new InvalidOperationException("UserSeeding:OutputDirectory must be an absolute path.");
            }

            string path = Path.Combine(_options.OutputDirectory, "initial-credentials.txt");
            string password = Convert.ToBase64String(RandomNumberGenerator.GetBytes(18));

            // Persist the password before committing a user whose password cannot be recovered from the hash.
            using (FileStream file = CreateCredentialFile(path))
            {
                using StreamWriter writer = new StreamWriter(file);
                writer.WriteLine($"UserName: {userName}");
                writer.WriteLine($"Password: {password}");
                writer.Flush();
                file.Flush(flushToDisk: true);
            }

            CreateUserResponse response = await _userManager.CreateUserAsync(new CreateUserRequest
            {
                UserName = userName,
                Password = password
            }, cancellationToken);

            if (response.IsSuccessful)
            {
                _logger.LogInformation("Initial user created. Retrieve credentials from {Path} and remove the file.", path);
                return;
            }

            if (response.Status is CreateUserStatus.DuplicateUserName or CreateUserStatus.ValidationFailed)
            {
                File.Delete(path);
                if (response.Status == CreateUserStatus.DuplicateUserName)
                {
                    return;
                }
            }

            throw new InvalidOperationException($"Initial user creation failed ({response.Status}). Check the database and {path} before retrying.",
                response.Exception);
        }

        private static FileStream CreateCredentialFile(string path)
        {
            if (!OperatingSystem.IsWindows())
            {
                throw new PlatformNotSupportedException("Credential file permissions currently require Windows.");
            }

            using WindowsIdentity identity = WindowsIdentity.GetCurrent();
            SecurityIdentifier administrators = new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null);
            FileSecurity security = new FileSecurity();
            security.SetAccessRuleProtection(true, false);
            security.AddAccessRule(new FileSystemAccessRule(identity.User, FileSystemRights.FullControl, AccessControlType.Allow));
            security.AddAccessRule(new FileSystemAccessRule(administrators, FileSystemRights.FullControl, AccessControlType.Allow));

            FileInfo file = new FileInfo(path);
            file.Directory.Create();
            return file.Create(FileMode.CreateNew, FileSystemRights.FullControl, FileShare.None, 4096, FileOptions.None, security);
        }
    }
}
