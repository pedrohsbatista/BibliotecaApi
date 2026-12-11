using BibliotecaApi.Infrastructure.Repositories;
using BibliotecaApi.UseCases.Livro.DTO;

namespace BibliotecaApi.UseCases.Livro
{
    public class ListarLivroUC
    {
        private LivroRepository _livroRepository = new LivroRepository();

        public async Task<IEnumerable<ListarLivroDTO>> Execute()
        {
            try
            {
               var livros = await _livroRepository.GetAll();
               return livros.Select(x => new ListarLivroDTO(x));
            }
            catch(Exception)
            {
                throw;
            }
        }
    }
}