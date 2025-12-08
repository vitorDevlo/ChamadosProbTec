using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public class ModeloUsuario
    {  
        private int IdUsuario;
        public int idUsuario
        {
            get { return this.IdUsuario; }
            set { IdUsuario = value; }
        }

        private string Nome;
        public string nome
        {
            get { return this.Nome; }
            set { Nome = value; }
        }

        private string Senha;
        public string senha
        {
            get { return this.Senha; }
            set { Senha = value; }
        }

        private string Setor;
        public string setor
        {
            get { return this.Setor; }
            set { Setor = value; }
        }

        private string Funcao;
        public string funcao
        {
            get { return this.Funcao; }
            set { Funcao = value; }
        }


        public ModeloUsuario()
        {
            this.IdUsuario = 0;
            this.Nome = "";
            this.Senha = "";
            this.Setor = "";
            this.Funcao = "";
        }

        public ModeloUsuario(int idUsuario, string nome, string senha, string setor, string funcao)
        {
            this.IdUsuario = idUsuario;
            this.Nome = nome;
            this.Senha = senha;
            this.Setor = setor;
            this.Funcao = funcao;
        }
    }
}
