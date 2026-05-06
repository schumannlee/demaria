using System;
using System.Windows.Forms;
using GestaoOS.Repositories;
using GestaoOS.Services;
using GestaoOS.Desktop.Forms;

namespace GestaoOS.Desktop
{
    static class Program
    {
        /// <summary>
        /// Ponto de entrada principal para a aplicação.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // 1. Instanciação dos Repositórios (Infra)
            var clienteRepo = new ClienteRepository();
            var servicoRepo = new ServicoRepository();
            var osRepo = new OrdemServicoRepository();

            // 2. Instanciação dos Serviços (Business)
            // Note que injetamos os repositórios necessários em cada serviço
            var clienteService = new ClienteService(clienteRepo);
            var servicoService = new ServicoService(servicoRepo);
            var osService = new OrdemServicoService(osRepo, clienteRepo, servicoRepo);

            // 3. Inicialização do Formulário Principal (UI)
            // Aqui você deve passar as instâncias dos serviços para o Form principal
            // ou para o Form de Login se houver um.
            Application.Run(new FormPrincipal(clienteService, servicoService, osService));
        }
    }
}