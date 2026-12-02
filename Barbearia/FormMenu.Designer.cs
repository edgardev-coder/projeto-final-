namespace Barbearia
{
    partial class FormMenu
    {
        private void InitializeComponent()
        {
            this.btnClientes = new System.Windows.Forms.Button();
            this.btnBarbeiros = new System.Windows.Forms.Button();
            this.btnServicos = new System.Windows.Forms.Button();
            this.btnAgendamentos = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.btnClientes.Name = "btnClientes";
            this.btnClientes.Location = new System.Drawing.Point(50, 20);
            this.btnClientes.Size = new System.Drawing.Size(200, 35);
            this.btnClientes.TabIndex = 1;
            this.btnClientes.Text = "Clientes";
            this.btnClientes.Click += new System.EventHandler(this.btnClientes_Click);
            this.Controls.Add(this.btnClientes);
            this.btnBarbeiros.Name = "btnBarbeiros";
            this.btnBarbeiros.Location = new System.Drawing.Point(50, 70);
            this.btnBarbeiros.Size = new System.Drawing.Size(200, 35);
            this.btnBarbeiros.TabIndex = 2;
            this.btnBarbeiros.Text = "Barbeiros";
            this.btnBarbeiros.Click += new System.EventHandler(this.btnBarbeiros_Click);
            this.Controls.Add(this.btnBarbeiros);
            this.btnServicos.Name = "btnServicos";
            this.btnServicos.Location = new System.Drawing.Point(50, 120);
            this.btnServicos.Size = new System.Drawing.Size(200, 35);
            this.btnServicos.TabIndex = 3;
            this.btnServicos.Text = "Serviços";
            this.btnServicos.Click += new System.EventHandler(this.btnServicos_Click);
            this.Controls.Add(this.btnServicos);
            this.btnAgendamentos.Name = "btnAgendamentos";
            this.btnAgendamentos.Location = new System.Drawing.Point(50, 170);
            this.btnAgendamentos.Size = new System.Drawing.Size(200, 35);
            this.btnAgendamentos.TabIndex = 4;
            this.btnAgendamentos.Text = "Agendamentos";
            this.btnAgendamentos.Click += new System.EventHandler(this.btnAgendamentos_Click);
            this.Controls.Add(this.btnAgendamentos);
            this.ClientSize = new System.Drawing.Size(300, 230);
            this.Name = "FormMenu";
            this.Text = "Barbearia";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Button btnClientes;
        private System.Windows.Forms.Button btnBarbeiros;
        private System.Windows.Forms.Button btnServicos;
        private System.Windows.Forms.Button btnAgendamentos;
    }
}
