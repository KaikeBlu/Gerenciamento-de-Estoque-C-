using System.Runtime.InteropServices.Marshalling;

namespace gerenciamentoEstoque
{
    class ProcessEscolha
    {
        public string? Validacao(int NumeroDeAlternativas, string opcaoUser)
        {
            if (!int.TryParse(opcaoUser, out int op))
            {
                Console.WriteLine("O valor digitado não é um número!");
                return null;
            }
            for (int i = 1; i <= NumeroDeAlternativas; i++)
            {
                if (op == i)
                {
                    return opcaoUser;
                }
            }
            Console.Clear();
            Console.WriteLine("Opção inválida. Tente novamente...");
            return null;
        }
    }
}