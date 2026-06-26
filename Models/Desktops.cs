namespace gerenciamentoEstoque
{
    class Desktops : Equipamentos
    {
        // Propriedades (Alinhadas como obrigatórias, já que o construtor exige que sejam informadas)
        public string Processador { get; set; }
        public int MemoriaRam { get; set; }
        public int Armazenamento { get; set; }
        public string SistemaOperacional { get; set; }

        // Construtor recebendo os dados do Desktop E os dados que pertencem à classe pai (Equipamentos)
        public Desktops(string marca, string modelo, string serialnumber, string processador, int memoriaRam, int armazenamento, string sistemaOperacional)
            : base(marca, modelo, serialnumber) // Envia a marca e modelo para a classe Equipamentos
        {
            Processador = processador;
            MemoriaRam = memoriaRam;
            Armazenamento = armazenamento;
            SistemaOperacional = sistemaOperacional;
        }
    }
}