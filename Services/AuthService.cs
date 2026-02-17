

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Modulo.Data;
using Modulo.DTOs;
using Modulo.Models;

namespace Modulo.Services
{
    public class AuthService
    {
        private readonly AppDbContext _context;
        private readonly PasswordHasher<User> _hasher;

        public AuthService(AppDbContext context)
        {
            _context = context;
            _hasher = new PasswordHasher<User>();
        }

        public async Task RegistroAsync(RegistroDto dto)
        {
            if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
                throw new Exception("Email ja cadastrado");

            var user = new User
            {
                Email = dto.Email
            };

            user.PasswordHash = _hasher.HashPassword(user, dto.Password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }

        public async Task<User> LoginAsync(LoginDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null)
                throw new Exception("Credencias Invalidas");

            var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);

            if (result == PasswordVerificationResult.Failed)
                throw new Exception("Credencias invalidas");

            return user;
        }

        public async Task ChangePasswordAsync(Guid userId, TrocarSenhaDto dto)
        {
            var user = await _context.Users.FindAsync(userId);

            if (user == null)
                throw new Exception("Usuário não encontrado");

            var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, dto.SenhaAtual);

            if (result == PasswordVerificationResult.Failed)
                throw new Exception("Senha atual incorreta");

            user.PasswordHash = _hasher.HashPassword(user, dto.NovaSenha);

            await _context.SaveChangesAsync();
        }

        public async Task<string> GenerateResetTokenAsync(string email)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

            if (user == null)
                throw new Exception("Usuário não encontrado");

            var token = Guid.NewGuid().ToString();

            var reset = new SenhaResetToken
            {
                UserId = user.Id,
                Token = token,
                Expiration = DateTime.UtcNow.AddMinutes(30),
                Used = false
            };

            _context.senhaResetTokens.Add(reset);
            await _context.SaveChangesAsync();

            return token;
        }

        public async Task ResetPasswordAsync(ResetSenhaDto dto)
        {
            var reset = await _context.senhaResetTokens
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Token == dto.Token && !r.Used);

            if (reset == null || reset.Expiration < DateTime.UtcNow)
                throw new Exception("Token inválido ou expirado");

            reset.User.PasswordHash = _hasher.HashPassword(reset.User, dto.NewPassword);

            reset.Used = true;

            await _context.SaveChangesAsync();
        }



    }
}