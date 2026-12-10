using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.Service.Services;

public class InstrumentoService(IInstrumentoRepository repository) : IInstrumentoService
{
    public IEnumerable<Instrumento> ListarTodos() => repository.ListarTodos();

    public Instrumento? ObterPorId(int id) => repository.ObterPorId(id);

    public Instrumento? ObterPorCodigo(string codigo) => repository.ObterPorCodigo(codigo);

    public Instrumento Cadastrar(Instrumento instrumento)
    {
        var existente = repository.ObterPorCodigo(instrumento.Codigo);
        if (existente is not null)
            throw new InvalidOperationException("Já existe um Instrumento com esse código.");

        instrumento.Id = repository.Cadastrar(instrumento);
        return instrumento;
    }

    public bool Atualizar(int id, Instrumento Instrumento)
    {
        if (repository.ObterPorId(id) is null)
            return false;

        var existente = repository.ObterPorId(Instrumento.Id);
        if (existente is not null && existente.Id != id)
            throw new InvalidOperationException("Já existe outro Instrumento com esse Codigo.");

        Instrumento.Id = id;
        return repository.Atualizar(Instrumento);
    }

    public bool Excluir(int id) => repository.Excluir(id);
}