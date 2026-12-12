using BibliotecaApi.Domain.Extensions;
using BibliotecaApi.Infrastructure.Authentication;

namespace BibliotecaApi.Domain.Entities;

public class UsuarioEntity
{
    public int Id { get; set; }
    public string Nome { get; private set; }
    public string CPF { get; private set; }
    public string Email { get; private set; }
    public string Senha { get; private set; }

    public void Cadastrar(string nome, string cpf, string email, string senha)
    {
        cpf = cpf.RemoverMascara().Trim();

        if (string.IsNullOrWhiteSpace(nome))
            throw new Exception("O nome do usuário é obrigatório.");

        if (string.IsNullOrWhiteSpace(cpf))
            throw new Exception("O CPF é obrigatório.");

        if (cpf.Length != 11)
            throw new Exception("CPF deve conter 11 dígitos.");

        if (string.IsNullOrWhiteSpace(senha))
            throw new Exception("A senha é obrigatório.");

        Nome = nome.Trim();
        CPF = cpf;
        Email = email?.ToLower().Trim();
        Senha = PasswordHasher.Hash(senha);
    }
}
