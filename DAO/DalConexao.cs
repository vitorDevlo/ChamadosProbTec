using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO
{
    public class DalConexao
    {
        private string _stringDeConexao;
        private SqlConnection _conexao;

        public DalConexao(string dadosConexao)
        {
            this._conexao = new SqlConnection();
            this._stringDeConexao = dadosConexao;
            this._conexao.ConnectionString = dadosConexao;
        }

        public string StringDeConexao
        {
            get { return this._stringDeConexao; }
            set { this._stringDeConexao = value; }
        }
        public SqlConnection ObjetoConexao
        {
            get { return this._conexao; }
            set { this._conexao = value; }
        }

        public void Conectar()
        {
            this._conexao.Open();
        }
        public void Desconectar()
        {
            this._conexao.Close();
        }
    }
}
