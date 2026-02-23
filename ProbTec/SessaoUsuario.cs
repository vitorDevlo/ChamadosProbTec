using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProbTec
{
    public static class SessaoUsuario
    {
        public static int CodUsuarioLogado { get; private set; }
        public static string NomeUsuario { get; private set; }
        public static List<int> ContratosList { get; private set; }

   
        /// <param name="codUsuario">O código único do usuário logado.</param>
        /// <param name="nome">O nome de exibição do usuário.</param>
        public static void IniciarSessao(int codUsuario, string nome, List<int> contratosList)
        {
            // Define o ID do usuário (este valor persiste em toda a aplicação)
            CodUsuarioLogado = codUsuario;

            // Define o nome do usuário
            NomeUsuario = nome;

            ContratosList = contratosList;
        }

        /// <summary>
        /// Limpa a sessão (útil para logout).
        /// </summary>
        public static void EncerrarSessao()
        {
            CodUsuarioLogado = 0;
            NomeUsuario = null;
        }

    }
}
