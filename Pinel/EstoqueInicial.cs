namespace gerenciamentoEstoque
{
    class EstoqueInicio
    {
        private ProcessEscolha _escolhas;
        private Usuario _user;
        private Escolha _menuEscolha = new();
        public EstoqueInicio(Usuario user)
        {
            _user = user;
            _escolhas = new();
        }

        public void TelaInicio()
        {
            bool Sairloop = false;
            while (!Sairloop)
            {
                if (_user?.Permissoes?.ToLower() == "administrador")
                {
                    _menuEscolha.Opcoes4("Estoque TI", "Vincular Equipamento", "Histórico de Equipamento", "Sair", "Gerenciar Usuários");
                }
                if (_user?.Permissoes?.ToLower() == "agente")
                {
                    _menuEscolha.Opcoes3("Estoque TI", "Vincular Equipamento", "Histórico de Equipamento", "Sair");
                }

                Console.WriteLine($"Seja bem vindo(a) {_user!.Nome} sua permissão é de: {_user!.Permissoes}. O que deseja?");
                string? op = Console.ReadLine();

                if (op == null) { Console.WriteLine("Nenhum valor digitado"); continue; }
                string? Val = _escolhas.Validacao(4, op);
                if (Val == null) { Console.WriteLine("Error...."); continue; }
                switch (op)
                {
                    case "1":
                        // Criar parte de inventário
                        break;
                    case "2":
                        // Parte de histórico de dispositivos
                        break;
                    case "3":
                        Sairloop = true;
                        break;
                    case "4":
                        // Parte de manipulação de usuário
                        break;
                }

            }
        }
    }
}