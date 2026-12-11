using BibliotecaApi.Domain.Entities;
using BibliotecaApi.Infrastructure.Repositories;
using BibliotecaApi.UseCases.Emprestimo.DTO;

namespace BibliotecaApi.UseCases.Emprestimo;

public class CadastrarEmprestimoUC
{
    private readonly EmprestimoRepository _emprestimoRepository = new EmprestimoRepository();
    private readonly LivroRepository _livroRepository = new LivroRepository();
    private readonly UsuarioRepository _usuarioRepository = new UsuarioRepository();

    public async Task<int> Execute(CadastrarEmprestimoInputDTO input)
    {
        try
        {
            var emprestimo = new EmprestimoEntity();
            emprestimo.Cadastrar(input.IdUsuario, input.IdLivro, input.DataPrevistaDevolucao);

            var disponivel = await _livroRepository.GetStatus(emprestimo.IdLivro);

            if (!disponivel.HasValue)
                throw new Exception("Livro não encontrado.");

            if (!disponivel.Value)
                throw new Exception("Este livro já está emprestado e ainda não foi devolvido.");

            var emprestimoEmAtraso = await _emprestimoRepository.GetUsuarioComLivroEmAtraso(emprestimo.IdUsuario);

            await _usuarioRepository.UpdateEmprestimoEmAtraso(emprestimo.IdUsuario, emprestimoEmAtraso);

            if (emprestimoEmAtraso)            
                throw new Exception("Usuário com empréstimo em atraso não pode realizar novo empréstimo.");            

            int idEmprestimo = await _emprestimoRepository.Cadastrar(emprestimo);

            // Marca o livro como indisponível
            await _livroRepository.MarcarComoIndisponivel(input.IdLivro);

            return idEmprestimo;
        }
        catch (Exception)
        {
            throw;
        }
    }
}
