using System.Diagnostics;
using System.Reflection.Emit;

namespace gerenciamentoEstoque
{
    class ValEquipamentos
    {
        public Equipamentos? Validacao(string tipo, string marca, string modelo, string serialnumber)
        {
            bool Sairloop = false;
            if (tipo.ToLower() == "monitores")
            {
                while (!Sairloop)
                {
                    Console.WriteLine("Polegadas: ");
                    string? Polegadas = Console.ReadLine();
                    if (Polegadas == null)
                    {
                        Console.WriteLine("Nenhum valor digitado, tente novamente");
                        continue;
                    }
                    Console.WriteLine("Qual é a tecnologia?");
                    string? Tec = Console.ReadLine();
                    if (Tec == null)
                    {
                        Console.WriteLine("Nenhum valor digitado, tente novamente");
                        continue;
                    }
                    Monitores monitor = new(marca, modelo, serialnumber, Polegadas, Tec);
                    return monitor;
                    Sairloop = true;
                }
            }
            if (tipo.ToLower() == "Computadores")
            {
                while (!Sairloop)
                {
                    Console.WriteLine("Processador: ");
                    string? Processador = Console.ReadLine();
                    if (Processador == null)
                    {
                        Console.WriteLine("Nenhum valor digitado, tente novamente");
                        continue;
                    }
                    Console.WriteLine("Memória RAM:");
                    if (!int.TryParse(Console.ReadLine(), out int RAM) == null)
                    {
                        Console.WriteLine("Nenhum valor digitado, tente novamente");
                        continue;
                    }
                    Console.WriteLine("Armazenamento:");
                    if (!int.TryParse(Console.ReadLine(), out int arm) == null)
                    {
                        Console.WriteLine("Nenhum valor digitado, tente novamente");
                        continue;
                    }
                    Console.WriteLine("Sistema operacional:");
                    string? SO = Console.ReadLine();
                    if (SO == null)
                    {
                        Console.WriteLine("Nenhum valor digitado, tente novamente");
                        continue;
                    }
                    Desktops computadores = new(marca, modelo, serialnumber, Processador, RAM, arm, SO);
                    return computadores;
                    Sairloop = true;
                }
            }
        }
    }
}