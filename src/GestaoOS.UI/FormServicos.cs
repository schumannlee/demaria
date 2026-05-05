using System;
using System.Drawing;
using System.Windows.Forms;
using GestaoOS.Entities;
using GestaoOS.Repositories;
using System.Linq;

namespace GestaoOS.UI
{
    public class FormServicos : Form
    {
        private DataGridView dgvServicos;
        private Button btnNovo, btnSair;
        private readonly ServicoRepository _servicoRepo;

        public FormServicos()
        {
            _servicoRepo = new ServicoRepository();
            ConfigurarTela();
            CarregarDados();
        }

        private void ConfigurarTela()
        {
            this.Text = "Manutenção de Catálogo de Serviços";
            this.Size = new Size(700, 400);
            this.StartPosition = FormStartPosition.CenterParent;

            dgvServicos = new DataGridView 
            { 
                Dock = DockStyle.Top, 
                Height = 280, 
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            var painelAcoes = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 60, Padding = new Padding(10) };
            btnNovo = new Button { Text = "Novo Serviço", Width = 120, Height = 30 };
            btnSair = new Button { Text = "Sair", Width = 100, Height = 30 };

            painelAcoes.Controls.Add(btnNovo);
            painelAcoes.Controls.Add(btnSair);

            this.Controls.Add(dgvServicos);
            this.Controls.Add(painelAcoes);

            btnSair.Click += (s, e) => this.Close();
            btnNovo.Click += BtnNovo_Click;
        }

        private void CarregarDados()
        {
            dgvServicos.DataSource = _servicoRepo.ListarAtivos().ToList();
        }

        private void BtnNovo_Click(object sender, EventArgs e)
        {
            // Para simplificar o teste, usaremos um InputBox ou simularemos a entrada
            // Em um cenário real, criaríamos o FormCadastroServico.cs
            MessageBox.Show("Funcionalidade de cadastro rápido disparada. (Simulação)");
            CarregarDados();
        }
    }
}