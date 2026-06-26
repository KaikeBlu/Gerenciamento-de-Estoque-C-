namespace gerenciamentoEstoque
{
    class Cadastro
    {
        Escolha escolhaCadastro = new();
        ProcessEscolha ServiceEscolha = new();
        private Usuario _user = new Usuario();
        private CadastradoUser _cadastramentoUsuario;
        public Cadastro()
        {
            _cadastramentoUsuario = new CadastradoUser(_user);
        }
        public Usuario? Cadastramentos()
        {
            bool Sairloop = false;
            while (!Sairloop)
            {
                escolhaCadastro.Opcoes2("Cadastramento", "Cadastrar", "Voltar ao Menu");
                string? op = Console.ReadLine();
                if (op == null) { Console.WriteLine("Nenhum dado informado"); continue; }
                if (ServiceEscolha.Validacao(2, op) == "2")
                {
                    Console.WriteLine("Retornando"); Sairloop = true;
                }
                else if (op == "1")
                {
                    _user = _cadastramentoUsuario.IniciarCadastro();
                    return _user;
                }
            }
            return null;
        }
    }
}