using System;
using System.Drawing;
using System.Windows.Forms;

namespace GestaoOS.UI
{
    public class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            this.Text = "Sistema de Gestão de OS - DeMaria";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            var menu = new MenuStrip();

            // Menu de Cadastros
            var mnuCadastros = new ToolStripMenuItem("Cadastros");
            var mnuClientes = new ToolStripMenuItem("Clientes", null, (s, e) => 
            {
                using (var frm = new FormClientes())
                {
                    frm.ShowDialog();
                }
            });
            mnuCadastros.DropDownItems.Add(mnuClientes);

            // Menu de Operações (Nova Seção)
            var mnuOperacoes = new ToolStripMenuItem("Operações");
            var mnuOS = new ToolStripMenuItem("Ordens de Serviço", null, (s, e) => 
            {
                using (var frm = new FormOrdemServico()) 
                {
                    frm.ShowDialog();
                }
            });
            mnuOperacoes.DropDownItems.Add(mnuOS);

            // Adicionando itens ao menu principal
            menu.Items.Add(mnuCadastros);
            menu.Items.Add(mnuOperacoes);

            this.MainMenuStrip = menu;
            this.Controls.Add(menu);
        }
    }
}