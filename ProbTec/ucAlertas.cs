using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProbTec
{
    public partial class ucAlertas : UserControl
    {
        string conexao = ConfigurationManager.ConnectionStrings["bd_Db00001"].ConnectionString;

        public ucAlertas()
        {
            InitializeComponent();
          
        }
      
        private void ucAlertas_Load(object sender, EventArgs e)
        {
         
        }

        private void dvgChamados_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }
 
    }
}
