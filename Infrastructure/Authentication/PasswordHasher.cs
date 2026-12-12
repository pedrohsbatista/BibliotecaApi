using Microsoft.AspNetCore.Identity;

namespace BibliotecaApi.Infrastructure.Authentication
{
    public static class PasswordHasher
    {
        private static readonly PasswordHasher<string> _hasher = new PasswordHasher<string>();

        public static string Hash(string senha)
        {
            return _hasher.HashPassword("user", senha);
        }

        public static bool Verify(string senha, string senhaHash)
        {
            if (string.IsNullOrEmpty(senha) || string.IsNullOrEmpty(senhaHash))
                return false;

            var result = _hasher.VerifyHashedPassword("user", senhaHash, senha);

            return result == PasswordVerificationResult.Success
                    || result == PasswordVerificationResult.SuccessRehashNeeded;
        }
    }
}