using CodeBibliotec.Domains;
using CodeBibliotec.ViewModels;

namespace CodeBibliotec.Interfaces
{
    public interface ILivroService
    {
        Task<LivroResponseDto> CadastrarLivroAsync(LivroViewModel LivroViewModel);
        Task<LivroResponseDto> ObterLivroPorIdAsync(int id);
        Task<List<LivroResponseDto>> ObterTodosLivroAsync();
        Task<bool> AtualizarLivroAsync(int id, LivroViewModel LivroViewModel);
        Task<bool> DeletarLivroAsync(int id);
    }
}
