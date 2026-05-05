using CodeBibliotec.Context;
using CodeBibliotec.Domains;
using CodeBibliotec.Interfaces;
using Microsoft.EntityFrameworkCore;


namespace CodeBibliotec.Repositories
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly BibliotecContext _context;

        public CategoriaRepository(BibliotecContext context)
        {
            _context = context;
        }

        public async Task<Categorium> CadastrarCategoriaAsync(Categorium categoria)
        {
            _context.Categoria.Add(categoria);
            await _context.SaveChangesAsync();
            return categoria;
        }

        public async Task<List<Categorium>> ObterTodasCategoriasAsync()
        {
            return await _context.Categoria.ToListAsync();


        }

        public async Task<Categorium> ObterCategoriaPorIdAsync(int id)
        {
            return await _context.Categoria
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<bool> AtualizarCategoriaAsync(int id, Categorium categoria)
        {
            var categoriaExistente = await _context.Categoria
        .FirstOrDefaultAsync(c => c.Id == id);

            if (categoriaExistente == null)
                return false;

            categoriaExistente.Nome = categoria.Nome;

            _context.Categoria.Update(categoriaExistente);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeletarCategoriaAsync(int id)
        {
            var categoria = await _context.Categoria
        .FirstOrDefaultAsync(c => c.Id == id);

            if (categoria == null)
                return false;

            _context.Categoria.Remove(categoria);
            await _context.SaveChangesAsync();

            return true;
        }
    }

   
}
