using System;
using System.Collections.Generic;
using System.Linq;

namespace SistemaCadastro
{
    internal class Program
    {
        static List<Usuario> usuarios = new List<Usuario>();
        static int proximoId = 1;

        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("SISTEMA DE CADASTRO");
                Console.WriteLine("1 = Cadastrar usuário");
                Console.WriteLine("2 = Listar usuários");
                Console.WriteLine("3 = Sair");
                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1": CadastrarUsuario(); break;
                    case "2": ListarUsuarios(); break;
                    case "3": return;
                    default:
                        Console.WriteLine("Opção inválida!");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void CadastrarUsuario()
        {
            Console.Clear();
            Console.WriteLine("CADASTRAR USUÁRIO");

            Console.Write("Nome: ");
            string nome = Console.ReadLine();

            Console.Write("Email: ");
            string email = Console.ReadLine();

            if (usuarios.Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("Erro: Email já cadastrado!");
                Console.ReadKey();
                return;
            }

            Usuario novo = new Usuario
            {
                Id = proximoId++,
                Nome = nome,
                Email = email
            };

            usuarios.Add(novo);
            Console.WriteLine("Usuário cadastrado com sucesso!");
            Console.ReadKey();
        }

        static void ListarUsuarios()
        {
            Console.Clear();
            Console.WriteLine("=== LISTA DE USUÁRIOS ===");

            if (usuarios.Count == 0)
            {
                Console.WriteLine("Nenhum usuário cadastrado.");
            }
            else
            {
                foreach (var u in usuarios)
                {
                    Console.WriteLine(u);
                }
            }

            Console.ReadKey();
        }
    }
}
