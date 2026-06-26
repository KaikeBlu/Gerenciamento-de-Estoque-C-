namespace gerenciamentoEstoque
{
    class CadastradoUser
    {
        private Usuario _usuarios;
        private CadastroVal _processCadastro;
        private Escolha _processEscolha;

        public CadastradoUser(Usuario user)
        {
            _usuarios = user;
            _processCadastro = new(_usuarios);
            _processEscolha = new();
        }
        public Usuario IniciarCadastro()
        {
            bool Sairloop = false;
            while (!Sairloop)
            {
                Console.WriteLine("==========Cadastramentos==========");
                Console.WriteLine("Digite o nome de usuário");
                string? usuario = Console.ReadLine();
                if (_processCadastro.ValidarUsuario(usuario) == false) { continue; }
                Console.WriteLine("Digite a senha de usuário");
                string? senha = Console.ReadLine();
                if (_processCadastro.ValidarSenha(senha) == false) { continue; }
                Console.WriteLine("Digite as permissões 'Administrador' 'Agente'");
                string? permissoes = Console.ReadLine();
                if (_processCadastro.ValidarPermissao(permissoes) == "")
                {
                    Console.WriteLine("Erro, tente novamente.");
                    continue;
                }
                _usuarios.AdicionarUsuario(usuario, senha, permissoes);
                Console.WriteLine("Usuário Cadastrado com sucesso! Segue a lista: ");
                _usuarios.ListaUsuarios();
                Sairloop = _processEscolha.Retorno();
            }
            return _usuarios;
        }
    }
}