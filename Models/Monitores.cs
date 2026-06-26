namespace gerenciamentoEstoque
{
    class Monitores : Equipamentos
    {
        public string Polegadas { get; set; }
        public string Tecnologia { get; set; }

        public Monitores(string marca, string modelo, string serialnumber, string polegadas, string tecnologia)
            : base(marca, modelo, serialnumber)
        {
            Polegadas = polegadas;
            Tecnologia = tecnologia;
        }

    }
}