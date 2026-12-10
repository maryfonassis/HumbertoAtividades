using Biblioteca.Application;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.API.Controllers;

[ApiController]
[Route("api/livros")]
public sealed class LivrosController(LivroService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<LivroOutputDto>), StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<LivroOutputDto>> Listar()
    {
        var result = service.Listar();
        return Ok(result.Value);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(LivroOutputDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<LivroOutputDto> Obter(int id)
    {
        var result = service.Obter(id);
        return result.Status switch
        {
            OperationStatus.Sucesso => Ok(result.Value),
            _ => NotFound()
        };
    }

    [HttpPost]
    [ProducesResponseType(typeof(LivroOutputDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<LivroOutputDto> Criar([FromBody] LivroInputDto? input)
    {
        if (input is null)
        {
            return BadRequest(new { errors = new[] { "O corpo da requisição é obrigatório." } });
        }

        var result = service.Criar(input);
        return result.Status switch
        {
            OperationStatus.Sucesso => CreatedAtAction(
                nameof(Obter),
                new { id = result.Value!.Id },
                result.Value),
            OperationStatus.Conflito => Conflict(new { errors = result.Errors }),
            _ => BadRequest(new { errors = result.Errors })
        };
    }

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Atualizar(int id, [FromBody] LivroInputDto? input)
    {
        if (input is null)
        {
            return BadRequest(new { errors = new[] { "O corpo da requisição é obrigatório." } });
        }

        var result = service.Atualizar(id, input);
        return result.Status switch
        {
            OperationStatus.Sucesso => NoContent(),
            OperationStatus.NaoEncontrado => NotFound(),
            OperationStatus.Conflito => Conflict(new { errors = result.Errors }),
            _ => BadRequest(new { errors = result.Errors })
        };
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Excluir(int id)
    {
        var result = service.Excluir(id);
        return result.Status == OperationStatus.Sucesso
            ? NoContent()
            : NotFound();
    }
}
