using Microsoft.Data.Sqlite;

namespace Barbearia;

public partial class FormClientes : Form
{
    public FormClientes() => InitializeComponent();

    private void FormClientes_Load(object sender, EventArgs e)
    {
        Listar();
        Limpar();
    }

    private void Listar()
    {
        grid.DataSource = Conexao.Consultar("SELECT * FROM Clientes");
    }

    private void Limpar()
    {
        txtId.Clear();
        txtNome.Clear();
        txtTelefone.Clear();
        txtObservacao.Clear();
        grid.ClearSelection();
    }

    private void btnSalvar_Click(object sender, EventArgs e)
    {
        if (txtId.Text != "")
        {
            MessageBox.Show("Registro já existe. Use Editar ou Limpar.");
            return;
        }
        if (string.IsNullOrWhiteSpace(txtNome.Text))
        {
            MessageBox.Show("Informe o nome.");
            return;
        }
        using var con = Conexao.Abrir();
        using var cmd = con.CreateCommand();
        cmd.CommandText = "INSERT INTO Clientes (Nome, Telefone, Observacao) VALUES (@Nome, @Telefone, @Observacao)";
        cmd.Parameters.AddWithValue("@Nome", txtNome.Text.Trim());
        cmd.Parameters.AddWithValue("@Telefone", txtTelefone.Text.Trim());
        cmd.Parameters.AddWithValue("@Observacao", txtObservacao.Text.Trim());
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
        if (string.IsNullOrWhiteSpace(txtNome.Text))
        {
            MessageBox.Show("Informe o nome.");
            return;
        }
        using var con = Conexao.Abrir();
        using var cmd = con.CreateCommand();
        cmd.CommandText = "UPDATE Clientes SET Nome = @Nome, Telefone = @Telefone, Observacao = @Observacao WHERE Id = @Id";
        cmd.Parameters.AddWithValue("@Nome", txtNome.Text.Trim());
        cmd.Parameters.AddWithValue("@Telefone", txtTelefone.Text.Trim());
        cmd.Parameters.AddWithValue("@Observacao", txtObservacao.Text.Trim());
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
        cmd.CommandText = "DELETE FROM Clientes WHERE Id = @Id";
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
        txtNome.Text = linha.Cells["Nome"].Value.ToString();
        txtTelefone.Text = linha.Cells["Telefone"].Value.ToString();
        txtObservacao.Text = linha.Cells["Observacao"].Value.ToString();
    }
}
