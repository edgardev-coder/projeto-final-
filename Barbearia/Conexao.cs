using System.Data;
using Microsoft.Data.Sqlite;

namespace Barbearia;

public static class Conexao
{
    private static readonly string Texto =
        $"Data Source={Path.Combine(AppContext.BaseDirectory, "barbearia.db")};Foreign Keys=True";

    public static SqliteConnection Abrir()
    {
        var con = new SqliteConnection(Texto);
        con.Open();
        return con;
    }

    public static void CriarBanco()
    {
        using var con = Abrir();
        using var cmd = con.CreateCommand();
        cmd.CommandText = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "banco.sql"));
        cmd.ExecuteNonQuery();
    }

    public static DataTable Consultar(string sql)
    {
        using var con = Abrir();
        using var cmd = con.CreateCommand();
        cmd.CommandText = sql;
        using var leitor = cmd.ExecuteReader();
        var tabela = new DataTable();
        tabela.Load(leitor);
        return tabela;
    }
}
