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

            // Adicionaremos a chamada para Serviços futuramente aqui
            mnuCadastros.DropDownItems.Add(mnuClientes);

            // Menu de Operações
            var mnuOperacoes = new ToolStripMenuItem("Operações");
            var mnuOS = new ToolStripMenuItem("Ordens de Serviço", null, (s, e) => 
            {
                // Agora aponta para a Listagem, que por sua vez chama o lançamento
                using (var frm = new FormListagemOS()) 
                {
                    frm.ShowDialog();
                }
            });
            mnuOperacoes.DropDownItems.Add(mnuOS);

            menu.Items.Add(mnuCadastros);
            menu.Items.Add(mnuOperacoes);

            this.MainMenuStrip = menu;
            this.Controls.Add(menu);
        }
    }
}