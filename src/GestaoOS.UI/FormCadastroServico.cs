using System;
using System.Drawing;
using System.Windows.Forms;
using GestaoOS.Entities;
using GestaoOS.Services;

namespace GestaoOS.UI
{
    public class FormCadastroServico : Form
    {
        private TextBox txtDescricao, txtValorBase;
        private CheckBox chkAtivo;
        private Button btnSalvar, btnCancelar;
        private readonly ServicoService _servicoService;
        private Servico _servico;

        public FormCadastroServico(ServicoService servicoService, Servico? servico = null)
        {
            _servicoService = servicoService;
            // Inicializa uma nova entidade caso seja inclusão
            _servico = servico ?? new Servico 
            { 
                Descricao = string.Empty, 
                ValorBase = 0, 
                Ativo = true 
            };

            ConfigurarComponentes();
            if (servico != null) PreencherCampos();
        }

        private void ConfigurarComponentes()
        {
            this.Text = _servico.Id == 0 ? "Novo Serviço" : "Editar Serviço";
            this.Size = new Size(400, 250);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            var lblDesc = new Label { Text = "Descrição:", Left = 20, Top = 20, AutoSize = true };
            txtDescricao = new TextBox { Left = 120, Top = 20, Width = 230 };

            var lblValor = new Label { Text = "Valor Base (R$):", Left = 20, Top = 60, AutoSize = true };
            txtValorBase = new TextBox { Left = 120, Top = 60, Width = 100 };

            chkAtivo = new CheckBox { Text = "Serviço Ativo", Left = 120, Top = 100, Checked = true, AutoSize = true };

            btnSalvar = new Button { Text = "Salvar", Left = 140, Top = 160, Width = 100 };
            btnCancelar = new Button { Text = "Cancelar", Left = 250, Top = 160, Width = 100 };

            this.Controls.AddRange(new Control[] { 
                lblDesc, txtDescricao, lblValor, txtValorBase, chkAtivo, btnSalvar, btnCancelar 
            });

            btnSalvar.Click += BtnSalvar_Click;
            btnCancelar.Click += (s, e) => this.Close();
            
            this.AcceptButton = btnSalvar;
        }

        private void PreencherCampos()
        {
            txtDescricao.Text = _servico.Descricao;
            txtValorBase.Text = _servico.ValorBase.ToString("N2");
            chkAtivo.Checked = _servico.Ativo;
        }

        private void BtnSalvar_Click(object? sender, EventArgs e)
        {
            try
            {
                // Validação simples de entrada numérica
                if (!decimal.TryParse(txtValorBase.Text, out decimal valor))
                {
                    MessageBox.Show("Por favor, insira um valor numérico válido para o preço.", "Erro de Formatação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _servico.Descricao = txtDescricao.Text.Trim();
                _servico.ValorBase = valor;
                _servico.Ativo = chkAtivo.Checked;

                _servicoService.Salvar(_servico);

                MessageBox.Show("Serviço salvo com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar serviço: " + ex.Message, "Erro Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}