using CodeBibliotec.Domains;
using CodeBibliotec.Interfaces;
using CodeBibliotec.ViewModels;

namespace CodeBibliotec.Services
{
   

    namespace CodeBibliotec.Services
    {
        public class CategoriaService : ICategoriaService
        {
            private readonly ICategoriaRepository _categoriaRepository;

            public CategoriaService(ICategoriaRepository categoriaRepository)
            {
                _categoriaRepository = categoriaRepository;
            }

            public async Task<CategoriaResponseDto> CadastrarCategoriaAsync(CategoriaViewModel categoriaViewModel)
            {
                var categoria = new Categorium
                {
                    Nome = categoriaViewModel.Nome
                };

                var response = await _categoriaRepository.CadastrarCategoriaAsync(categoria);

                return MapToCategoriaResponseDto(response);
            }

            public async Task<List<CategoriaResponseDto>> ObterTodasCategoriasAsync()
            {
                var categorias = await _categoriaRepository.ObterTodasCategoriasAsync();

                return categorias.Select(MapToCategoriaResponseDto).ToList();
            }

            public async Task<CategoriaResponseDto> ObterCategoriaPorIdAsync(int id)
            {
                var categoria = await _categoriaRepository.ObterCategoriaPorIdAsync(id);

                return MapToCategoriaResponseDto(categoria);
            }

           
            private CategoriaResponseDto MapToCategoriaResponseDto(Categorium categoria)
            {
                if (categoria == null)
                    return null;

                return new CategoriaResponseDto
                {
                    Id = categoria.Id,
                    Nome = categoria.Nome,

                  
                   
                };
            }

            public async Task<bool> AtualizarCategoriaAsync(int id, CategoriaViewModel categoriaViewModel)
            {
                var categoria = new Categorium
                {
                    Id = id,
                    Nome = categoriaViewModel.Nome
                };

                return await _categoriaRepository.AtualizarCategoriaAsync(id, categoria);
            }

            public async Task<bool> DeletarCategoriaAsync(int id)
            {
                return await _categoriaRepository.DeletarCategoriaAsync(id);
            }
        }
    }
}