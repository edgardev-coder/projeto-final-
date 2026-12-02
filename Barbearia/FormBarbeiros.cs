using Microsoft.Data.Sqlite;

namespace Barbearia;

public partial class FormBarbeiros : Form
{
    public FormBarbeiros() => InitializeComponent();

    private void FormBarbeiros_Load(object sender, EventArgs e)
    {
        Listar();
        Limpar();
    }

    private void Listar()
    {
        grid.DataSource = Conexao.Consultar("SELECT * FROM Barbeiros");
    }

    private void Limpar()
    {
        txtId.Clear();
        txtNome.Clear();
        txtEspecialidade.Clear();
        txtTelefone.Clear();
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
        cmd.CommandText = "INSERT INTO Barbeiros (Nome, Especialidade, Telefone) VALUES (@Nome, @Especialidade, @Telefone)";
        cmd.Parameters.AddWithValue("@Nome", txtNome.Text.Trim());
        cmd.Parameters.AddWithValue("@Especialidade", txtEspecialidade.Text.Trim());
        cmd.Parameters.AddWithValue("@Telefone", txtTelefone.Text.Trim());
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
        cmd.CommandText = "UPDATE Barbeiros SET Nome = @Nome, Especialidade = @Especialidade, Telefone = @Telefone WHERE Id = @Id";
        cmd.Parameters.AddWithValue("@Nome", txtNome.Text.Trim());
        cmd.Parameters.AddWithValue("@Especialidade", txtEspecialidade.Text.Trim());
        cmd.Parameters.AddWithValue("@Telefone", txtTelefone.Text.Trim());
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
        cmd.CommandText = "DELETE FROM Barbeiros WHERE Id = @Id";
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
        txtEspecialidade.Text = linha.Cells["Especialidade"].Value.ToString();
        txtTelefone.Text = linha.Cells["Telefone"].Value.ToString();
    }
}
