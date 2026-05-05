using System;
using System.Drawing;
using System.Windows.Forms;
using GestaoOS.Services;
using GestaoOS.Repositories;
using System.Linq;

namespace GestaoOS.UI
{
    public class FormClientes : Form
    {
        private DataGridView dgvClientes;
        private Button btnNovo, btnSair;
        private readonly ClienteService _clienteService;
        private readonly ClienteRepository _clienteRepository;

        public FormClientes()
        {
            _clienteRepository = new ClienteRepository();
            _clienteService = new ClienteService(_clienteRepository);
            ConfigurarTela();
            AtualizarGrid();
        }

        private void ConfigurarTela()
        {
            this.Text = "Cadastro de Clientes";
            this.Size = new Size(800, 450);
            this.StartPosition = FormStartPosition.CenterParent;

            dgvClientes = new DataGridView 
            { 
                Dock = DockStyle.Top, 
                Height = 300, 
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            var painelAcoes = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 60, Padding = new Padding(10) };
            
            btnNovo = new Button { Text = "Novo Cliente", Width = 120, Height = 30 };
            btnSair = new Button { Text = "Sair", Width = 100, Height = 30 };

            painelAcoes.Controls.Add(btnNovo);
            painelAcoes.Controls.Add(btnSair);

            this.Controls.Add(dgvClientes);
            this.Controls.Add(painelAcoes);

            btnSair.Click += (s, e) => this.Close();
            btnNovo.Click += BtnNovo_Click;
        }

        private void AtualizarGrid()
        {
            try
            {
                var clientes = _clienteRepository.ListarTodos();
                dgvClientes.DataSource = clientes.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar clientes: " + ex.Message);
            }
        }

        private void BtnNovo_Click(object sender, EventArgs e)
        {
            using (var frm = new FormCadastroCliente())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    AtualizarGrid();
                }
            }
        }
    }
}