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
    public partial class ucChamadosFinalizados : UserControl
    {
        string conexao = ConfigurationManager.ConnectionStrings["bd_Db00001"].ConnectionString;


        public ucChamadosFinalizados()
        {
            InitializeComponent();
            datAbertura.Format = DateTimePickerFormat.Short;
            datFechamento.Format = DateTimePickerFormat.Short;
         
        }


        // GRID CHAMADOS FINALIZADOS
        private void dvgChamadosFinalizados_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }
 
        //BOTÃO FILTRAR
        private void iconButton2_Click(object sender, EventArgs e)
        {
         
        }

        //TEXT ID
        private void txtId_TextChanged(object sender, EventArgs e)
        {

        }
      
        //CMB CONTRATOS
        private void cmbContratos_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        //CMB EQUIPAMENTOS
        private void cmbEquipamentos_SelectedIndexChanged_1(object sender, EventArgs e)
        {
           
        }

        //CMB OCORRENCIAS
        private void cmbOcorrencia_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        //DAT 1
        private void datAbertura_ValueChanged(object sender, EventArgs e)
        {

        }

        //DAT 2
        private void datFechamento_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
