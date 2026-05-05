
using CodeBibliotec.Interfaces;
using CodeBibliotec.ViewModels;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class CategoriaController : ControllerBase
{
    private readonly ICategoriaService _categoriaService;

    public CategoriaController(ICategoriaService categoriaService)
    {
        _categoriaService = categoriaService;
    }
    [HttpGet]
    public async Task<IActionResult> ListarTodasCategorias()
    {
        try
        {
            var categorias = await _categoriaService.ObterTodasCategoriasAsync();
            return Ok(categorias);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensagem = "Erro ao listar categorias", erro = ex.Message });
        }

    }

    [HttpGet("{id}")]
    public async Task<IActionResult> ObterCategoriaPorId(int id)
    {
        try
        {
            var categoria = await _categoriaService.ObterCategoriaPorIdAsync(id);
            if (categoria == null)
                return NotFound(new { mensagem = "Categoria não encontrada" });

            return Ok(categoria);

        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensagem = "Erro ao obter o categoria", erro = ex.Message });
        }
    }
    [HttpPost("cadastrar")]
    public async Task<IActionResult> CadastrarLivro(CategoriaViewModel categoriaViewModel)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var categoria = await _categoriaService.CadastrarCategoriaAsync(categoriaViewModel);

            return CreatedAtAction(nameof(ObterCategoriaPorId), new { id = categoria.Id }, categoria);

        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensagem = "Erro ao cadastrar o livro", erro = ex.Message });
        }

    }

    [HttpPut("{id}")]
    public async Task<IActionResult> AtualizarCategoria(int id, CategoriaViewModel categoriaViewModel)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var resultado = await _categoriaService.AtualizarCategoriaAsync(id, categoriaViewModel);

            if (!resultado)
                return NotFound(new { mensagem = " Categoria não encontrada" });

            return Ok(new { mensagem = "Categoria atualizada com sucesso" });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensagem = "Erro ao atualizar categoria", erro = ex.Message });
        }


    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletarLivro(int id)
    {

        try
        {
            var resultado = await _categoriaService.DeletarCategoriaAsync(id);

            if (!resultado != true) // equivale a utilizar (!resultado)
                return NotFound(new { mensagem = "Categoria não foi encontrada" });

            return Ok(new { mensagem = " Categoria deletada com sucesso" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensagem = "Erro ao deletar categoria", erro = ex.Message });
        }

    }

}

