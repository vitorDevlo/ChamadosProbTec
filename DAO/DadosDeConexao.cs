using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DAO
{
    public class DadosDeConexao
    {
        public static string servidor = "192.168.0.22";
        public static string banco = "Db00001";
        public static string usuario = "vox41";
        public static string senha = "vox41";
        public static string stringDeConexao
        {

            get
            {
               return $"Data Source={servidor};Initial Catalog={banco};User ID={usuario};Password={senha};";
            }
        }
    }
}



