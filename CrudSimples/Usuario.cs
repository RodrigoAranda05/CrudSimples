using System;

namespace SistemaCadastro
{
    internal class Usuario
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }

        public override string ToString()
        {
            return $"ID: {Id} | Nome: {Nome} | Email: {Email}";
        }
    }
}
