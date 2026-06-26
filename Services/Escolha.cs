using System.Reflection;

namespace gerenciamentoEstoque
{
    class Escolha
    {
        public void Opcoes4(string titulo, string op1, string op2, string op3, string op4)
        {
            Console.WriteLine($"========={titulo}=========");
            Console.WriteLine($"(1) - {op1}");
            Console.WriteLine($"(2) - {op2}");
            Console.WriteLine($"(3) - {op3}");
            Console.WriteLine($"(4) - {op4}");
        }
        public void Opcoes3(string titulo, string op1, string op2, string op3)
        {
            Console.WriteLine($"========={titulo}=========");
            Console.WriteLine($"(1) - {op1}");
            Console.WriteLine($"(2) - {op2}");
            Console.WriteLine($"(3) - {op3}");
        }
        public void Opcoes2(string titulo, string op1, string op2)
        {
            Console.WriteLine($"========={titulo}=========");
            Console.WriteLine($"(1) - {op1}");
            Console.WriteLine($"(2) - {op2}");
        }
        public bool Retorno()
        {
            bool Sairloop = false;
            while (!Sairloop)
            {
                Console.WriteLine("Deseja continuar?");
                Console.WriteLine("(1) - Continuar processo");
                Console.WriteLine("(2) - Voltar ao Menu Principal");
                if (!int.TryParse(Console.ReadLine(), out int op))
                {
                    Console.WriteLine("Valor digitado incorreto");
                    continue;
                }
                switch (op)
                {
                    case 1:
                        return false;
                    case 2:
                        Sairloop = true;
                        break;
                    default:
                        Console.WriteLine("Valor digitado não correspondente.");
                        break;
                }
            }
            return true;

        }
    }
}