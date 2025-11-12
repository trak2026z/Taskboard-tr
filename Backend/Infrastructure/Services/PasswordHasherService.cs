using Application.Common.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Services
{
    public class PasswordHasherService : IPasswordHasher
    {
        private readonly PasswordHasher<User> _hasher = new();

        public string HashPassword(string password)
        {
            User dummyUser = new();
            return _hasher.HashPassword(dummyUser, password);
        }

        public bool VerifyPassword(string hashedPassword, string providedPassword)
        {
            User dummyUser = new();
            PasswordVerificationResult result = _hasher.VerifyHashedPassword(dummyUser, hashedPassword, providedPassword);
            return result == PasswordVerificationResult.Success;
        }
    }
}
