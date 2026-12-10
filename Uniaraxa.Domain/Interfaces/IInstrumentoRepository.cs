using Uniaraxa.Domain.Entities;

namespace Uniaraxa.Domain.Interfaces;

public interface IInstrumentoRepository
{
    IEnumerable<Instrumento> ListarTodos();
    Instrumento? ObterPorId(int id);
    Instrumento? ObterPorCodigo(string codigo);

    int Cadastrar(Instrumento instrumento);
    bool Atualizar(Instrumento instrumento);
    bool Excluir(int id);
}