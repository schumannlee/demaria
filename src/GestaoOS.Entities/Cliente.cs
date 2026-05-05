using System;

namespace GestaoOS.Entities
{
    public class Cliente
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Documento { get; set; }
        public string Tipo { get; set; } // Fisica ou Juridica
        public string Email { get; set; }
        public string Telefone { get; set; }
        public DateTime DataCadastro { get; set; }
        public bool Ativo { get; set; }

        public Cliente()
        {
            DataCadastro = DateTime.Now;
            Ativo = true;
        }
    }
}