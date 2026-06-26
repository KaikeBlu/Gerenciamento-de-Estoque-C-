using System.Runtime.InteropServices.Java;

namespace gerenciamentoEstoque
{
    class Impressoras : Equipamentos
    {
        public string? MACAdress { get; set; }
        public bool? Colorida { get; set; }

        public Impressoras(string marca, string modelo, string serialnumber, string macadress, bool colorida)
            : base(marca, modelo, serialnumber)
        {
            MACAdress = macadress;
            Colorida = colorida;
        }

    }
}