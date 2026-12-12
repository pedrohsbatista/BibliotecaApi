using BibliotecaApi.Infrastructure.Authentication;
using BibliotecaApi.Infrastructure.Repositories;
using Microsoft.AspNetCore.Identity.Data;

namespace BibliotecaApi.UseCases.Login
{
    public class LoginUC
    {
        private UsuarioRepository _usuarioRepository = new UsuarioRepository();

        public async Task<string> Login(LoginRequest loginRequest, string secretKey)
        {
            var usuario = await _usuarioRepository.GetByEmail(loginRequest.Email);

            if (usuario == null || !PasswordHasher.Verify(loginRequest.Password, usuario.Senha))
                throw new Exception("Email/Senha inválidos");

            return JwtTokenGenerator.GenerateToken(secretKey, usuario.Id.ToString(), usuario.Email);
        }
    }
}