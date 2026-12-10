using Microsoft.AspNetCore.Mvc;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InstrumentoController(IInstrumentoService service) : ControllerBase
{
    [HttpGet]
    public IActionResult ListarTodos() => Ok(service.ListarTodos());


    [HttpGet("codigo/{codigo}")]
    public IActionResult ObterPorCodigo(string codigo) => Ok(service.ObterPorCodigo(codigo));

    [HttpGet("{id:int}")]
    public IActionResult ObterPorId(int id)
    {
        var instrumento = service.ObterPorId(id);
        return instrumento is null ? NotFound() : Ok(instrumento);
    }

    [HttpPost]
    public IActionResult Cadastrar(Instrumento instrumento)
    {
        try
        {
            var criado = service.Cadastrar(instrumento);
            return CreatedAtAction(nameof(ObterPorId), new { id = criado.Id }, criado);
        }

        catch (InvalidOperationException ex)
        {
            return Conflict(new { erro = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public IActionResult Atualizar(int id, Instrumento instrumento)
    {
        try
        {
            return service.Atualizar(id, instrumento) ? NoContent() : NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { erro = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public IActionResult Excluir(int id) => service.Excluir(id) ? NoContent() : NotFound();
}