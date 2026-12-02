namespace Barbearia;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Conexao.CriarBanco();
        Application.Run(new FormMenu());
    }
}
