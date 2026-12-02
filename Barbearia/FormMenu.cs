namespace Barbearia;

public partial class FormMenu : Form
{
    public FormMenu() => InitializeComponent();

    private void btnClientes_Click(object sender, EventArgs e)
    {
        using var tela = new FormClientes();
        tela.ShowDialog();
    }

    private void btnBarbeiros_Click(object sender, EventArgs e)
    {
        using var tela = new FormBarbeiros();
        tela.ShowDialog();
    }

    private void btnServicos_Click(object sender, EventArgs e)
    {
        using var tela = new FormServicos();
        tela.ShowDialog();
    }

    private void btnAgendamentos_Click(object sender, EventArgs e)
    {
        using var tela = new FormAgendamentos();
        tela.ShowDialog();
    }
}
