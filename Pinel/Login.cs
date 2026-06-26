namespace gerenciamentoEstoque
{
    class Login
    {
        private EstoqueInicio _estoqueLogado;
        private CadastroVal _validacaoLogin;
        private Usuario _usuarios;
        private Escolha _escolhas;
        public Login(Usuario User)
        {
            _usuarios = User;
            _escolhas = new();
            _validacaoLogin = new(_usuarios);
        }
        public void Inicio()
        {
            bool Sairloop = false;
            while (!Sairloop)
            {
                Console.WriteLine("==========LOGN==========");
                Console.WriteLine("Digite o seu usuário: \n Digite 0 para retornar ao menu principal");
                string? user = Console.ReadLine();
                if (user == null) { Console.WriteLine("Digite!"); continue; }
                if (user == "0")
                {
                    Console.WriteLine("Retornando");
                    Sairloop = false;
                    return;
                }
                Console.WriteLine("Digite a senha do usuário: ");
                string? senha = Console.ReadLine();
                if (user == null) { Console.WriteLine("Digite!"); continue; }
                _usuarios = _validacaoLogin.ValidarLogin(user, senha);
                if (_usuarios?.Nome == null) { Console.WriteLine("erro, tente novamente"); continue; }
                _estoqueLogado = new(_usuarios);
                _estoqueLogado.TelaInicio();
                Sairloop = true;
            }
        }
    }
}