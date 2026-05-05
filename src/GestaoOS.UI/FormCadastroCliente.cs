using System;
using System.Drawing;
using System.Windows.Forms;
using GestaoOS.Entities;
using GestaoOS.Services;
using GestaoOS.Repositories;

namespace GestaoOS.UI
{
    public class FormCadastroCliente : Form
    {
        private TextBox txtNome, txtDocumento, txtEmail, txtTelefone;
        private ComboBox cbTipo;
        private Button btnSalvar, btnCancelar;
        private readonly ClienteService _clienteService;
        private Cliente _cliente;

        public FormCadastroCliente(Cliente cliente = null)
        {
            _clienteService = new ClienteService(new ClienteRepository());
            _cliente = cliente ?? new Cliente { Ativo = true, DataCadastro = DateTime.Now };
            
            ConfigurarComponentes();
            if (cliente != null) PreencherCampos();
        }

        private void ConfigurarComponentes()
        {
            this.Text = "Cadastro de Cliente";
            this.Size = new Size(400, 350);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;

            var lblNome = new Label { Text = "Nome:", Left = 20, Top = 20 };
            txtNome = new TextBox { Left = 120, Top = 20, Width = 230 };

            var lblTipo = new Label { Text = "Tipo:", Left = 20, Top = 60 };
            cbTipo = new ComboBox { Left = 120, Top = 60, Width = 230, DropDownStyle = ComboBoxStyle.DropDownList };
            cbTipo.Items.AddRange(new[] { "Fisica", "Juridica" });
            cbTipo.SelectedIndex = 0;

            var lblDoc = new Label { Text = "Documento:", Left = 20, Top = 100 };
            txtDocumento = new TextBox { Left = 120, Top = 100, Width = 230 };

            var lblEmail = new Label { Text = "Email:", Left = 20, Top = 140 };
            txtEmail = new TextBox { Left = 120, Top = 140, Width = 230 };

            btnSalvar = new Button { Text = "Salvar", Left = 150, Top = 250, Width = 100 };
            btnCancelar = new Button { Text = "Cancelar", Left = 260, Top = 250, Width = 100 };

            this.Controls.AddRange(new Control[] { lblNome, txtNome, lblTipo, cbTipo, lblDoc, txtDocumento, lblEmail, txtEmail, btnSalvar, btnCancelar });

            btnSalvar.Click += BtnSalvar_Click;
            btnCancelar.Click += (s, e) => this.Close();
        }

        private void PreencherCampos()
        {
            txtNome.Text = _cliente.Nome;
            txtDocumento.Text = _cliente.Documento;
            txtEmail.Text = _cliente.Email;
            cbTipo.SelectedItem = _cliente.Tipo;
        }

        private void BtnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                _cliente.Nome = txtNome.Text;
                _cliente.Tipo = cbTipo.Text;
                _cliente.Documento = txtDocumento.Text;
                _cliente.Email = txtEmail.Text;

                _clienteService.Salvar(_cliente);
                MessageBox.Show("Cliente salvo com sucesso!");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }
    }
}