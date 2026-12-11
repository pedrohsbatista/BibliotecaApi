using BibliotecaApi.Domain.Entities;

namespace BibliotecaApi.UseCases.Livro.DTO
{
    public class ListarLivroDTO
    {
        public ListarLivroDTO()
        {
        }

        public ListarLivroDTO(LivroEntity livro)
        {
            Id = livro.Id;
            Titulo = livro.Titulo;
            Autor = livro.Autor;
            ISBN = livro.ISBN;
        }

        public int? Id { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public string ISBN { get; set; }
    }
}