using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.API.Controllers;

[ApiController]
[Route("api/jogos")]
public sealed class JogosController(IJogoService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Jogo>>> Listar() => Ok(await service.ListarAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Jogo>> Buscar(int id)
    {
        var jogo = await service.BuscarAsync(id);
        return jogo is null ? NotFound() : Ok(jogo);
    }

    [HttpPost]
    public async Task<ActionResult<Jogo>> Cadastrar(Jogo jogo)
    {
        try
        {
            var cadastrado = await service.CadastrarAsync(jogo);
            return CreatedAtAction(nameof(Buscar), new { id = cadastrado.Id }, cadastrado);
        }
        catch (TituloDuplicadoException ex)
        {
            return Conflict(new { mensagem = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, Jogo jogo)
    {
        try
        {
            return await service.AtualizarAsync(id, jogo) ? NoContent() : NotFound();
        }
        catch (TituloDuplicadoException ex)
        {
            return Conflict(new { mensagem = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id) =>
        await service.ExcluirAsync(id) ? NoContent() : NotFound();

    [HttpGet("genero/{genero}")]
    public async Task<ActionResult<IEnumerable<Jogo>>> BuscarPorGenero(string genero) =>
        Ok(await service.BuscarPorGeneroAsync(genero));

    [HttpGet("ativos")]
    public async Task<ActionResult<IEnumerable<Jogo>>> ListarAtivos() =>
        Ok(await service.ListarAtivosAsync());

    [HttpGet("preco")]
    public async Task<ActionResult<IEnumerable<Jogo>>> BuscarPorFaixaDePreco(
        [FromQuery, BindRequired] decimal minimo, [FromQuery, BindRequired] decimal maximo)
    {
        try
        {
            return Ok(await service.BuscarPorFaixaDePrecoAsync(minimo, maximo));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}
