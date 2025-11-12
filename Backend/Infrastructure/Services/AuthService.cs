using Application.Common.Interfaces;
using Application.Dto.Auth;
using Domain.Entities;

namespace Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        public AuthService(IUserRepository userRepository, IPasswordHasher passwordHasher, IJwtTokenGenerator jwtTokenGenerator)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
        {
            // TODO: change throw exception to result pattern
            User? existingUser = await _userRepository.GetByEmailAsync(request.Email);
            if (existingUser != null)
                throw new InvalidOperationException("Email is already in use.");

            User user = new()
            {
                Username = request.Username,
                Email = request.Email,
                PasswordHash = _passwordHasher.HashPassword(request.Password),
                CreatedAt = DateTime.UtcNow
            };

            await _userRepository.AddAsync(user);
            string token = _jwtTokenGenerator.GenerateToken(user);

            return new AuthResponse { Token = token };
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request)
        {
            // TODO: change throw exception to result pattern
            User? user = await _userRepository.GetByEmailAsync(request.Email);

            if (user == null)
                throw new InvalidOperationException("Invalid email or password.");

            if (!_passwordHasher.VerifyPassword(user.PasswordHash, request.Password))
                throw new InvalidOperationException("Invalid email or password.");

            string token = _jwtTokenGenerator.GenerateToken(user);
            return new AuthResponse { Token = token };
        }
    }
}
