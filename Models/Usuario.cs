namespace gerenciamentoEstoque
{
    class Usuario
    {
        private string? _nome;
        private string? _senha;
        private string? _permissoes = "Agente";
        public List<Usuario> Usuarios = new(10);
        public string? Nome { get => _nome; set => _nome = value; }
        public string? Senha { get => _senha; set => _senha = value; }
        public string? Permissoes { get => _permissoes; set => _permissoes = value; }

        public bool AdicionarUsuario(string? Nome, string? Senha, string? Permissoes)
        {
            if (Usuarios.Count() >= 10) { Console.WriteLine("Usuários cadastrados cheios"); }
            foreach (var u in Usuarios)
            {
                if (u != null && u.Nome == Nome)
                {
                    Console.WriteLine("Usuário já está cadastrado no sistema!");
                    return false;
                }
            }
            Usuarios.Add(new Usuario
            {
                _nome = Nome,
                _senha = Senha,
                _permissoes = Permissoes,
            });
            return true;
        }
        public void RemoverUsuario(string Nome)
        {
            foreach (var u in Usuarios)
            {
                if (u.Nome == Nome)
                {
                    u.Nome = "";
                    u.Senha = "";
                    u.Permissoes = "";
                }
            }
        }
        public Usuario? ConsultarUsuario(string NomedoUsuario)
        {
            foreach (var u in Usuarios)
            {
                if (NomedoUsuario == u.Nome)
                {
                    return u;
                }
            }
            return null;
        }

        public void ListaUsuarios()
        {
            int Index = 0;
            foreach (var u in Usuarios)
            {
                Index++;
                if (u.Nome != "" || u.Nome != null)
                {
                    Console.WriteLine($"({Index}) - Usuário: {u.Nome} Permissões: {u.Permissoes}");
                }
            }
        }

    }
}