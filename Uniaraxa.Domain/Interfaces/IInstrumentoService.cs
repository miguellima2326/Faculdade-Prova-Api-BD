using Uniaraxa.Domain.Entities;

namespace Uniaraxa.Domain.Interfaces;

public interface IInstrumentoService
{
    IEnumerable<Instrumento> ListarTodos();
    Instrumento? ObterPorId(int id);
    Instrumento? ObterPorCodigo(string codigo);
    Instrumento Cadastrar(Instrumento instrumento);
    bool Atualizar(int id, Instrumento instrumento);
    bool Excluir(int id);
}
