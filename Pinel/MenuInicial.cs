namespace gerenciamentoEstoque
{
    class MenuInicial
    {
        private Login _login;
        private Escolha _escolha = new();
        private Usuario _usuario = new();
        ProcessEscolha processodeescolha = new();
        Cadastro Cadastramento = new();
        public void Exibicao()
        {
            bool Sairloop = false;
            while (!Sairloop)
            {
                _escolha.Opcoes3("Menu Principal", "Cadastramento", "Login", "SAIR");
                string? op = Console.ReadLine();
                if (op == null) { Console.WriteLine("Sem digitos..."); continue; }
                string? Validado = processodeescolha.Validacao(4, op);
                if (Validado == null) { Console.WriteLine("Opção inválida"); continue; }
                if (Validado == "3") { Sairloop = true; }
                switch (op)
                {
                    case "1":
                        _usuario = Cadastramento.Cadastramentos();
                        break;
                    case "2":
                        foreach (var u in _usuario.Usuarios)
                        {
                            if (u.Nome != null)
                            {
                                Console.WriteLine("Há usuarios no sistema");
                                _login = new(_usuario);
                                _login.Inicio();
                                break;
                            }
                        }
                        Console.WriteLine("Não há usuários no sistema");
                        break;
                }
            }
        }
    }
}