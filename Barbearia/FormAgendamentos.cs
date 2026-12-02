using System.Globalization;

namespace Barbearia;

public partial class FormAgendamentos : Form
{
    public FormAgendamentos() => InitializeComponent();

    private void FormAgendamentos_Load(object sender, EventArgs e)
    {
        cboClienteId.DisplayMember = "Nome";
        cboClienteId.ValueMember = "Id";
        cboClienteId.DataSource = Conexao.Consultar("SELECT Id, Nome FROM Clientes ORDER BY Nome");
        cboBarbeiroId.DisplayMember = "Nome";
        cboBarbeiroId.ValueMember = "Id";
        cboBarbeiroId.DataSource = Conexao.Consultar("SELECT Id, Nome FROM Barbeiros ORDER BY Nome");
        cboServicoId.DisplayMember = "NomeServico";
        cboServicoId.ValueMember = "Id";
        cboServicoId.DataSource = Conexao.Consultar("SELECT Id, NomeServico FROM Servicos ORDER BY NomeServico");
        Listar();
        Limpar();
    }

    private void Listar()
    {
        grid.DataSource = Conexao.Consultar("SELECT a.Id, a.ClienteId, a.BarbeiroId, a.ServicoId, c.Nome AS Cliente, b.Nome AS Barbeiro, s.NomeServico AS Servico, a.DataHora FROM Agendamentos a JOIN Clientes c ON c.Id = a.ClienteId JOIN Barbeiros b ON b.Id = a.BarbeiroId JOIN Servicos s ON s.Id = a.ServicoId ORDER BY a.DataHora");
        grid.Columns["ClienteId"].Visible = false;
        grid.Columns["BarbeiroId"].Visible = false;
        grid.Columns["ServicoId"].Visible = false;
    }

    private void Limpar()
    {
        txtId.Clear();
        cboClienteId.SelectedIndex = -1;
        cboBarbeiroId.SelectedIndex = -1;
        cboServicoId.SelectedIndex = -1;
        dtpDataHora.Value = DateTime.Now;
        grid.ClearSelection();
    }

    private void btnSalvar_Click(object sender, EventArgs e)
    {
        if (txtId.Text != "")
        {
            MessageBox.Show("Registro já existe. Use Editar ou Limpar.");
            return;
        }
        if (cboClienteId.SelectedValue == null || cboBarbeiroId.SelectedValue == null || cboServicoId.SelectedValue == null)
        {
            MessageBox.Show("Selecione cliente, barbeiro e serviço.");
            return;
        }
        using var con = Conexao.Abrir();
        using var cmd = con.CreateCommand();
        cmd.CommandText = "INSERT INTO Agendamentos (ClienteId, BarbeiroId, ServicoId, DataHora) VALUES (@ClienteId, @BarbeiroId, @ServicoId, @DataHora)";
        cmd.Parameters.AddWithValue("@ClienteId", cboClienteId.SelectedValue);
        cmd.Parameters.AddWithValue("@BarbeiroId", cboBarbeiroId.SelectedValue);
        cmd.Parameters.AddWithValue("@ServicoId", cboServicoId.SelectedValue);
        cmd.Parameters.AddWithValue("@DataHora", dtpDataHora.Value.ToString("yyyy-MM-dd HH:mm"));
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
        if (cboClienteId.SelectedValue == null || cboBarbeiroId.SelectedValue == null || cboServicoId.SelectedValue == null)
        {
            MessageBox.Show("Selecione cliente, barbeiro e serviço.");
            return;
        }
        using var con = Conexao.Abrir();
        using var cmd = con.CreateCommand();
        cmd.CommandText = "UPDATE Agendamentos SET ClienteId = @ClienteId, BarbeiroId = @BarbeiroId, ServicoId = @ServicoId, DataHora = @DataHora WHERE Id = @Id";
        cmd.Parameters.AddWithValue("@ClienteId", cboClienteId.SelectedValue);
        cmd.Parameters.AddWithValue("@BarbeiroId", cboBarbeiroId.SelectedValue);
        cmd.Parameters.AddWithValue("@ServicoId", cboServicoId.SelectedValue);
        cmd.Parameters.AddWithValue("@DataHora", dtpDataHora.Value.ToString("yyyy-MM-dd HH:mm"));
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
        cmd.CommandText = "DELETE FROM Agendamentos WHERE Id = @Id";
        cmd.Parameters.AddWithValue("@Id", txtId.Text);
        cmd.ExecuteNonQuery();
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
        cboClienteId.SelectedValue = linha.Cells["ClienteId"].Value;
        cboBarbeiroId.SelectedValue = linha.Cells["BarbeiroId"].Value;
        cboServicoId.SelectedValue = linha.Cells["ServicoId"].Value;
        dtpDataHora.Value = DateTime.ParseExact(linha.Cells["DataHora"].Value.ToString(), "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
    }
}
