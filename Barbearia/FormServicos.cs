using Microsoft.Data.Sqlite;

namespace Barbearia;

public partial class FormServicos : Form
{
    public FormServicos() => InitializeComponent();

    private void FormServicos_Load(object sender, EventArgs e)
    {
        Listar();
        Limpar();
    }

    private void Listar()
    {
        grid.DataSource = Conexao.Consultar("SELECT * FROM Servicos");
    }

    private void Limpar()
    {
        txtId.Clear();
        txtNomeServico.Clear();
        txtPreco.Clear();
        txtDuracaoMinutos.Clear();
        grid.ClearSelection();
    }

    private void btnSalvar_Click(object sender, EventArgs e)
    {
        if (txtId.Text != "")
        {
            MessageBox.Show("Registro já existe. Use Editar ou Limpar.");
            return;
        }
        if (string.IsNullOrWhiteSpace(txtNomeServico.Text) || !decimal.TryParse(txtPreco.Text, out var preco) || preco < 0 || !int.TryParse(txtDuracaoMinutos.Text, out var minutos) || minutos <= 0)
        {
            MessageBox.Show("Informe nome, preço e duração válidos.");
            return;
        }
        using var con = Conexao.Abrir();
        using var cmd = con.CreateCommand();
        cmd.CommandText = "INSERT INTO Servicos (NomeServico, Preco, DuracaoMinutos) VALUES (@NomeServico, @Preco, @DuracaoMinutos)";
        cmd.Parameters.AddWithValue("@NomeServico", txtNomeServico.Text.Trim());
        cmd.Parameters.AddWithValue("@Preco", decimal.Parse(txtPreco.Text));
        cmd.Parameters.AddWithValue("@DuracaoMinutos", int.Parse(txtDuracaoMinutos.Text));
        cmd.ExecuteNonQuery();
        MessageBox.Show("Salvo com sucesso!");
        Listar();
        Limpar();
    }

    private void btnEditar_Click(object sender, EventArgs e)
    {
        if (txtId.Text == "")
        {
            MessageBox.Show("Clique em um registro na lista.");
            return;
        }
        if (string.IsNullOrWhiteSpace(txtNomeServico.Text) || !decimal.TryParse(txtPreco.Text, out var preco) || preco < 0 || !int.TryParse(txtDuracaoMinutos.Text, out var minutos) || minutos <= 0)
        {
            MessageBox.Show("Informe nome, preço e duração válidos.");
            return;
        }
        using var con = Conexao.Abrir();
        using var cmd = con.CreateCommand();
        cmd.CommandText = "UPDATE Servicos SET NomeServico = @NomeServico, Preco = @Preco, DuracaoMinutos = @DuracaoMinutos WHERE Id = @Id";
        cmd.Parameters.AddWithValue("@NomeServico", txtNomeServico.Text.Trim());
        cmd.Parameters.AddWithValue("@Preco", decimal.Parse(txtPreco.Text));
        cmd.Parameters.AddWithValue("@DuracaoMinutos", int.Parse(txtDuracaoMinutos.Text));
        cmd.Parameters.AddWithValue("@Id", txtId.Text);
        cmd.ExecuteNonQuery();
        MessageBox.Show("Atualizado com sucesso!");
        Listar();
        Limpar();
    }

    private void btnExcluir_Click(object sender, EventArgs e)
    {
        if (txtId.Text == "")
        {
            MessageBox.Show("Clique em um registro na lista.");
            return;
        }
        using var con = Conexao.Abrir();
        using var cmd = con.CreateCommand();
        cmd.CommandText = "DELETE FROM Servicos WHERE Id = @Id";
        cmd.Parameters.AddWithValue("@Id", txtId.Text);
        try
        {
            cmd.ExecuteNonQuery();
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            MessageBox.Show("Não é possível excluir: há agendamentos vinculados.");
            return;
        }
        MessageBox.Show("Excluído com sucesso!");
        Listar();
        Limpar();
    }

    private void btnLimpar_Click(object sender, EventArgs e) => Limpar();

    private void grid_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        var linha = grid.Rows[e.RowIndex];
        txtId.Text = linha.Cells["Id"].Value.ToString();
        txtNomeServico.Text = linha.Cells["NomeServico"].Value.ToString();
        txtPreco.Text = linha.Cells["Preco"].Value.ToString();
        txtDuracaoMinutos.Text = linha.Cells["DuracaoMinutos"].Value.ToString();
    }
}
