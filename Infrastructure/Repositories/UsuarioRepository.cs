using BibliotecaApi.Domain.Entities;
using BibliotecaApi.Infrastructure.Data;
using Dapper;

namespace BibliotecaApi.Infrastructure.Repositories;

public class UsuarioRepository
{
    private readonly DbSession _session;

    public UsuarioRepository()
    {
        _session = new DbSession(ConfigurationHelper.GetConfiguration());
    }

    public async Task<int> Cadastrar(UsuarioEntity usuario)
    {
        const string sql = "INSERT INTO Usuarios (nome, cpf, email, senha) VALUES (@nome, @cpf, @email, @senha) RETURNING id";

        var parameters = new
        {
            nome = usuario.Nome,
            cpf = usuario.CPF,
            email = usuario.Email,
            senha = usuario.Senha
        };

        using (var connection = _session.Connection)
        {
            var result = await _session.Connection.QueryFirstAsync<int>(sql, parameters);
            return result;
        }
    }

    public async Task<UsuarioEntity?> GetByCpf(string cpf)
    {        
        const string sql = "SELECT id, nome, cpf, email FROM usuarios WHERE cpf = @Cpf";
        return await _session.Connection.QueryFirstOrDefaultAsync<UsuarioEntity>(sql, new { Cpf = cpf });
    }

    public async Task UpdateEmprestimoEmAtraso(int id, bool emprestimoEmAtraso)
    {        
        const string sql = "UPDATE usuarios SET emprestimoematraso = @EmprestimoEmAtraso WHERE id = @Id";
        await _session.Connection.ExecuteAsync(sql, new { EmprestimoEmAtraso = emprestimoEmAtraso, Id = id });
    }

    public async Task<UsuarioEntity?> GetByEmail(string email)
    {
        const string sql = "SELECT id, nome, email, senha FROM usuarios WHERE email = LOWER(@Email)";
        return await _session.Connection.QueryFirstOrDefaultAsync<UsuarioEntity>(sql, new { Email = email});
    }
}
