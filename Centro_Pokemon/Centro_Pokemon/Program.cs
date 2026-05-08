using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Centro_Pokemon
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int opcao = 0;
            while (opcao != 6) // != diferente
            {

                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine(@"
██████╗░░█████╗░██╗░░██╗███████╗███╗░░░███╗░█████╗░███╗░░██╗
██╔══██╗██╔══██╗██║░██╔╝██╔════╝████╗░████║██╔══██╗████╗░██║
██████╔╝██║░░██║█████═╝░█████╗░░██╔████╔██║██║░░██║██╔██╗██║
██╔═══╝░██║░░██║██╔═██╗░██╔══╝░░██║╚██╔╝██║██║░░██║██║╚████║
██║░░░░░╚█████╔╝██║░╚██╗███████╗██║░╚═╝░██║╚█████╔╝██║░╚███║
╚═╝░░░░░░╚════╝░╚═╝░░╚═╝╚══════╝╚═╝░░░░░╚═╝░╚════╝░╚═╝░░╚══╝");
                Console.ResetColor();
                Console.WriteLine("\n 1 - Cadastro de Pokemon");
                Console.WriteLine("\n 2 - Cadastro de Pokebolas");
                Console.WriteLine("\n 3 - Cadastro de Treinadores");
                Console.WriteLine("\n 4 - Cadastro de Cidade");
                Console.WriteLine("\n 5 - Cadastro de Ginásios");
                Console.WriteLine("\n 6 - Sair");
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine("Digite a opcão escolhida: ");
                Console.ResetColor();
                opcao = int.Parse(Console.ReadLine());

                switch (opcao)
                {
                    case 1:
                        CadastroPokemon();
                        break;
                    case 2:
                        break;
                    case 3:
                        break;
                    case 4:
                        break;
                    case 5:
                        break;
                    case 6:
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.DarkBlue;
                        Console.WriteLine("Opção Invalida!!");
                        Console.ResetColor();
                        Thread.Sleep(2000); // pausa na programação por 2s

                        break;





                }

            }

        }

        static void CadastroPokemon()
        {
            Console.Clear();
            Console.ForegroundColor= ConsoleColor.Magenta;
            Console.WriteLine(@"
░█████╗░░█████╗░██████╗░░█████╗░░██████╗████████╗██████╗░░█████╗░
██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔════╝╚══██╔══╝██╔══██╗██╔══██╗
██║░░╚═╝███████║██║░░██║███████║╚█████╗░░░░██║░░░██████╔╝██║░░██║
██║░░██╗██╔══██║██║░░██║██╔══██║░╚═══██╗░░░██║░░░██╔══██╗██║░░██║
╚█████╔╝██║░░██║██████╔╝██║░░██║██████╔╝░░░██║░░░██║░░██║╚█████╔╝
░╚════╝░╚═╝░░╚═╝╚═════╝░╚═╝░░╚═╝╚═════╝░░░░╚═╝░░░╚═╝░░╚═╝░╚════╝░");
            Console.ResetColor();

            Console.WriteLine("\n Nome do Pokémon: ");
            string nomePokemon = Console.ReadLine();
            Console.WriteLine("\n Status do Pokémon: ");
            string statusPokemon = Console.ReadLine();
            Console.WriteLine("\n QTD de Golpes do Pokémon: ");
            int qtdGolpes = int.Parse(Console.ReadLine());
            for (int i = 1; i <= qtdGolpes; i++)
            {
                Console.WriteLine($"\n Golpe do {i} Pokémon: ");
                string golpePokemon = Console.ReadLine();
            }

            {
                Console.WriteLine("\n QTD Evolução do Pokémon:");
                int qtdEvolucaoPokemon = int.Parse(Console.ReadLine());
                for (int i = 1; i <= qtdEvolucaoPokemon; i++)
                {
                    Console.WriteLine($"\n Evolução do {i} Pokemon: ");
                    string evolucaoPokemon = Console.ReadLine();
                }
                Console.WriteLine("\n Qual o Elemento do Pokémon?: ");
                string elementoPokemon = Console.ReadLine();

                Console.WriteLine("\n QTD Fraqueza do seu Pokémon?: ");
                int qtdFraquezaPokemon = int.Parse(Console.ReadLine());
                for (int i = 1; i <= qtdFraquezaPokemon; i++)
                {
                    Console.WriteLine($"\n Fraqueza do {i} Pokemon:");
                    string fraquezaPokemon = Console.ReadLine();
                } 
                Console.WriteLine("\n Qual a raridade do seu Pokémon?: ");
                string raridadePokemon = Console.ReadLine();

                Console.WriteLine("\n Qual o peso do seu Pokémon?: ");
                double pesoPokemon = double.Parse(Console.ReadLine());
                Console.WriteLine("\n Cadastro Finalizado!!!");
                Thread.Sleep(2000); 





            }








        }



    }
}
