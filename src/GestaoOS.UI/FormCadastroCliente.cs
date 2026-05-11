using System;
using System.Drawing;
using System.Windows.Forms;
using GestaoOS.Entities;
using GestaoOS.Services;

namespace GestaoOS.UI
{
    public class FormCadastroCliente : Form
    {
        private TextBox txtNome, txtDocumento, txtEmail, txtTelefone;
        private ComboBox cbTipo;
        private Button btnSalvar, btnCancelar;
        private readonly ClienteService _clienteService;
        private Cliente _cliente;

        // O construtor agora recebe o serviço injetado e o cliente (se for edição)
        public FormCadastroCliente(ClienteService clienteService, Cliente? cliente = null)
        {
            _clienteService = clienteService;
            // Se for novo, inicializa com valores padrão para evitar null pointers
            _cliente = cliente ?? new Cliente 
            { 
                Ativo = true, 
                DataCadastro = DateTime.Now,
                Nome = string.Empty,
                Documento = string.Empty,
                Tipo = "Fisica",
                Email = string.Empty,
                Telefone = string.Empty
            };
            
            ConfigurarComponentes();
            if (cliente != null) PreencherCampos();
        }

        private void ConfigurarComponentes()
        {
            this.Text = _cliente.Id == 0 ? "Novo Cliente" : "Editar Cliente";
            this.Size = new Size(400, 380);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            var lblNome = new Label { Text = "Nome:", Left = 20, Top = 20, AutoSize = true };
            txtNome = new TextBox { Left = 120, Top = 20, Width = 230 };

            var lblTipo = new Label { Text = "Tipo:", Left = 20, Top = 60, AutoSize = true };
            cbTipo = new ComboBox { Left = 120, Top = 60, Width = 230, DropDownStyle = ComboBoxStyle.DropDownList };
            cbTipo.Items.AddRange(new[] { "Fisica", "Juridica" });
            cbTipo.SelectedIndex = 0;

            var lblDoc = new Label { Text = "Documento:", Left = 20, Top = 100, AutoSize = true };
            txtDocumento = new TextBox { Left = 120, Top = 100, Width = 230 };

            var lblEmail = new Label { Text = "Email:", Left = 20, Top = 140, AutoSize = true };
            txtEmail = new TextBox { Left = 120, Top = 140, Width = 230 };

            var lblTel = new Label { Text = "Telefone:", Left = 20, Top = 180, AutoSize = true };
            txtTelefone = new TextBox { Left = 120, Top = 180, Width = 230 };

            btnSalvar = new Button { Text = "Salvar", Left = 140, Top = 280, Width = 100, DialogResult = DialogResult.None };
            btnCancelar = new Button { Text = "Cancelar", Left = 250, Top = 280, Width = 100 };

            this.Controls.AddRange(new Control[] { 
                lblNome, txtNome, lblTipo, cbTipo, lblDoc, txtDocumento, 
                lblEmail, txtEmail, lblTel, txtTelefone, btnSalvar, btnCancelar 
            });

            btnSalvar.Click += BtnSalvar_Click;
            btnCancelar.Click += (s, e) => this.Close();
            
            // Define o botão padrão (Enter pressiona Salvar)
            this.AcceptButton = btnSalvar;
        }

        private void PreencherCampos()
        {
            txtNome.Text = _cliente.Nome;
            txtDocumento.Text = _cliente.Documento;
            txtEmail.Text = _cliente.Email;
            txtTelefone.Text = _cliente.Telefone;
            cbTipo.SelectedItem = _cliente.Tipo;
        }

        private void BtnSalvar_Click(object? sender, EventArgs e)
        {
            try
            {
                // Mapeia os dados da tela para a entidade
                _cliente.Nome = txtNome.Text.Trim();
                _cliente.Tipo = cbTipo.Text;
                _cliente.Documento = txtDocumento.Text.Trim();
                _cliente.Email = txtEmail.Text.Trim();
                _cliente.Telefone = txtTelefone.Text.Trim();

                _clienteService.Salvar(_cliente);
                
                MessageBox.Show("Cliente salvo com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar cliente: " + ex.Message, "Erro Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}