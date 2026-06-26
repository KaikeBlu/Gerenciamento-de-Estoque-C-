using System.Net;

namespace gerenciamentoEstoque
{
    class Equipamentos
    {
        public string Marca { get; set; }
        public string Modelo { get; set; }

        public string SerialNumber { get; set; }

        public Equipamentos(string marca, string modelo, string serialnumber)
        {
            Marca = marca;
            Modelo = modelo;
            SerialNumber = serialnumber;
        }
        public Equipamentos() { }
    }
}