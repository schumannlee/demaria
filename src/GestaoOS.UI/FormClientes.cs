using System;
using System.Drawing;
using System.Windows.Forms;
using GestaoOS.Services;
using GestaoOS.Repositories;

namespace GestaoOS.UI
{
    public class FormClientes : Form
    {
        private DataGridView dgvClientes;
        private Button btnNovo;
        private Button btnEditar;
        private Button btnInativar;
        private readonly ClienteService _clienteService;

        public FormClientes()
        {
            // Instanciação manual dos componentes da arquitetura
            var repository = new ClienteRepository();
            _clienteService = new ClienteService(repository);

            ConfigurarComponentes();
        }

        private void ConfigurarComponentes()
        {
            this.Text = "Manutenção de Clientes - Gestão OS";
            this.Size = new Size(750, 450);
            this.StartPosition = FormStartPosition.CenterParent;

            // Tabela de Clientes
            dgvClientes = new DataGridView
            {
                Dock = DockStyle.Top,
                Height = 320,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AllowUserToAddRows = false,
                ReadOnly = true
            };

            // Painel inferior para abrigar botões
            var painelBotoes = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 60,
                Padding = new Padding(10, 10, 0, 0)
            };

            btnNovo = new Button { Text = "Novo Cliente", Width = 120, Height = 30 };
            btnEditar = new Button { Text = "Editar", Width = 100, Height = 30 };
            btnInativar = new Button { Text = "Inativar", Width = 100, Height = 30 };

            painelBotoes.Controls.AddRange(new Control[] { btnNovo, btnEditar, btnInativar });
            
            this.Controls.Add(dgvClientes);
            this.Controls.Add(painelBotoes);

            // Ações temporárias de teste
            btnNovo.Click += (s, e) => MessageBox.Show("Ação: Abrir formulário de cadastro.");
            btnEditar.Click += (s, e) => MessageBox.Show("Ação: Editar cliente selecionado.");
            btnInativar.Click += (s, e) => MessageBox.Show("Ação: Inativar cliente selecionado.");
        }
    }
}