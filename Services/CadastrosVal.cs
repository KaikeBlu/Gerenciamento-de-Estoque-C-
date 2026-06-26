using System.Reflection.Metadata.Ecma335;

namespace gerenciamentoEstoque
{
    class CadastroVal
    {
        private Usuario _users;
        public CadastroVal(Usuario usuarios)
        {
            _users = usuarios;
        }
        public bool ValidarUsuario(string? Usuario)
        {
            if (Usuario == null || Usuario == "")
            {
                Console.WriteLine("Não possui valor nenhum");
                return false;
            }
            foreach (var u in _users.Usuarios)
            {
                if (u.Nome == Usuario)
                {
                    Console.WriteLine("Usuário já está cadastrado no sistema");
                    return false;
                }
            }
            return true;
        }
        public bool ValidarSenha(string? Senha)
        {
            if (Senha == null) { Console.WriteLine("Não possuir valor"); return false; }
            if (Senha.Count() <= 7)
            {
                Console.WriteLine("Senha muito curta, pelo menos 8 caracteres!");
                return false;
            }
            return true;
        }
        public string ValidarPermissao(string? perm)
        {
            if (perm == null || perm == "")
            {
                Console.WriteLine("Nenhum valor digitado");
                return "";
            }
            if (perm.ToLower() == "administrador")
            {
                return "administrador";
            }
            else if (perm.ToLower() == "agente") { return "agente"; }
            Console.WriteLine("Valor Digitado é incorreto");
            return "";
        }

        public Usuario? ValidarLogin(string? nome, string? senha)
        {
            if (nome == null || senha == null)
            {
                Console.WriteLine("Nenhum valor digitado entre senha e nome");
                return null;
            }
            foreach (var u in _users.Usuarios)
            {
                if (u.Nome == nome) { u.Nome = nome; }
                if (u.Senha == senha) { u.Senha = senha; return u; }
            }
            Console.WriteLine("Login inválido, tente novamente");
            return null;
        }
    }
}