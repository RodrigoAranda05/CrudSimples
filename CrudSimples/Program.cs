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
                Console.WriteLine("3 = Atualizar usuário");
                Console.WriteLine("4 = Remover usuário");
                Console.WriteLine("5 = Sair");
                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1": CadastrarUsuario(); break;
                    case "2": ListarUsuarios(); break;
                    case "3": AtualizarUsuario(); break;
                    case "4": RemoverUsuario(); break;
                    case "5": return;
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

        static void AtualizarUsuario()
        {
            Console.Clear();
            Console.WriteLine("ATUALIZAR USUÁRIO");

            if (usuarios.Count == 0)
            {
                Console.WriteLine("Nenhum usuário cadastrado.");
                Console.ReadKey();
                return;
            }

            ListarUsuarios();
            Console.Write("\nDigite o ID do usuário para atualizar: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var usuario = usuarios.FirstOrDefault(u => u.Id == id);
                if (usuario != null)
                {
                    Console.Write("Novo nome: ");
                    usuario.Nome = Console.ReadLine();

                    Console.Write("Novo email: ");
                    string email = Console.ReadLine();

                    // Valida duplicidade (exceto o próprio)
                    if (usuarios.Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase) && u.Id != id))
                    {
                        Console.WriteLine("Erro: Email já cadastrado!");
                        Console.ReadKey();
                        return;
                    }

                    usuario.Email = email;
                    Console.WriteLine("Usuário atualizado com sucesso!");
                }
                else
                {
                    Console.WriteLine("Usuário não encontrado!");
                }
            }
            else
            {
                Console.WriteLine("ID inválido!");
            }

            Console.ReadKey();
        }

        static void RemoverUsuario()
        {
            Console.Clear();
            Console.WriteLine("REMOVER USUÁRIO");

            if (usuarios.Count == 0)
            {
                Console.WriteLine("Nenhum usuário cadastrado");
                Console.ReadKey();
                return;
            }

            ListarUsuarios();
            Console.Write("\nDigite o ID do usuário para remover: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var usuario = usuarios.FirstOrDefault(u => u.Id == id);
                if (usuario != null)
                {
                    usuarios.Remove(usuario);
                    Console.WriteLine("Usuário removido com sucesso!");
                }
                else
                {
                    Console.WriteLine("Usuário não encontrado!");
                }
            }
            else
            {
                Console.WriteLine("ID inválido!");
            }

            Console.ReadKey();
        }
    }
}
