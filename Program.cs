using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImprimindoTextosNoConsole
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Olá mundo, tudo bem com você?");
            Console.WriteLine("Meu nome é Helena!");

            Console.WriteLine("Digite sua cidade");
            string cidade = Console.ReadLine();
            Console.WriteLine("Eu moro na cidade de " + cidade);

            Console.WriteLine("\r\n");
            Console.WriteLine("=== MENU BANCO ===\r\n1 - Iniciar \r\n2 - Configurações \r\n3 - Sair");
            Console.WriteLine("\r\n");
            Console.WriteLine("Pressione qualquer tecla para encerrar...");

            Console.ReadKey();
        }
    }
}
