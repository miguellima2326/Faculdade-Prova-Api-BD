using Dapper;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;
using Uniaraxa.Infra.Context;

namespace Uniaraxa.Infra.Repositories;

public class InstrumentoRepository(DbContext context) : IInstrumentoRepository
{
    public IEnumerable<Instrumento> ListarTodos()
    {
        using var con = context.CreateConnection();
        return con.Query<Instrumento>("SELECT * FROM Instrumento").ToList();
    }

    public Instrumento? ObterPorId(int id)
    {
        using var con = context.CreateConnection();
        return con.QueryFirstOrDefault<Instrumento>(
            "SELECT * FROM Instrumento WHERE Id = @id", new { id });
    }

    public Instrumento? ObterPorCodigo(string codigo)
    {
        using var con = context.CreateConnection();
        return con.QueryFirstOrDefault<Instrumento>(
            "SELECT * FROM Instrumento WHERE Codigo = @codigo", new { codigo });
    }
    
    public int Cadastrar(Instrumento Instrumento)
    {
        using var con = context.CreateConnection();
        return con.QuerySingle<int> (@"
            INSERT INTO Instrumento (Codigo, Categoria, Nome, AnoFabricacao, Valor, Disponivel)
            VALUES (@Codigo, @Categoria, @Nome, @AnoFabricacao, @Valor, @Disponivel);
            SELECT last_insert_rowid()", Instrumento);
    }
    
    public bool Atualizar (Instrumento Instrumento)
    {
        using var con = context.CreateConnection();
        return con.Execute(@"
            UPDATE Instrumento
            SET Titulo = @Codigo = Codigo, @Categoria = Categoria, @Nome = Nome, @AnoFabricacao = AnoFabricacao, @Valor = Valor, @Disponivel =  Disponivel
            WHERE Id = @Id", Instrumento) > 0;
    }

    public bool Excluir (int id)
    {
        using var con = context.CreateConnection();
        return con.Execute(@"DELETE FROM Instrumento WHERE Id = @id", new { id }) > 0;
    }
}