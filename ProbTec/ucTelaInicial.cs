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
    public partial class ucTelaInicial : UserControl
    {
        private string conexao = ConfigurationManager.ConnectionStrings["bd_Db00001"].ConnectionString;

        public ucTelaInicial()
        {
            InitializeComponent();
        }

        private void ucTelaInicial_Load(object sender, EventArgs e)
        {      
            int codChamadoParaContagem = 1;
            AtualizarChamadosContagemAbertos(codChamadoParaContagem, lblNovo);
            AtualizarChamadosContagemEmAndamento(codChamadoParaContagem, lblEmAndamento);
            AtualizarChamadosContagemFinalizados(codChamadoParaContagem, lblFinalizados);
        }


        private void AtualizarChamadosContagemAbertos(int codStatus, Label label)
        {
            string stroredProcedureName = "PPSelChamadoContagemGeralAbertos";

            try
            {
                using (SqlConnection sqlConn = new SqlConnection(conexao))
                {
                    using (SqlCommand command = new SqlCommand(stroredProcedureName, sqlConn))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@CodStatus", codStatus);

                        sqlConn.Open();

                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            int contagemChamados = Convert.ToInt32(result);
                            label.Text = contagemChamados.ToString();
                        }
                        else
                        {
                            label.Text = "Contagem não encontrada";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao obter a contagem de chamados: " + ex.Message);
                label.Text = "Erro ao carregar";
            }
        }

        private void AtualizarChamadosContagemEmAndamento(int codStatus, Label label)
        {
            string stroredProcedureName = "PPSelChamadoContagemGeralEmAndamento";

            try
            {
                using (SqlConnection sqlConn = new SqlConnection(conexao))
                {
                    using (SqlCommand command = new SqlCommand(stroredProcedureName, sqlConn))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@CodStatus", codStatus);

                        sqlConn.Open();

                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            int contagemChamados = Convert.ToInt32(result);
                            label.Text = contagemChamados.ToString();
                        }
                        else
                        {
                            label.Text = "Contagem não encontrada";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao obter a contagem de chamados: " + ex.Message);
                label.Text = "Erro ao carregar";
            }
        }

        private void AtualizarChamadosContagemFinalizados(int codStatus, Label label)
        {
            string stroredProcedureName = "PPSelChamadoContagemGeralFinalizados";

            try
            {
                using (SqlConnection sqlConn = new SqlConnection(conexao))
                {
                    using (SqlCommand command = new SqlCommand(stroredProcedureName, sqlConn))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@CodStatus", codStatus);

                        sqlConn.Open();

                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            int contagemChamados = Convert.ToInt32(result);
                            label.Text = contagemChamados.ToString();
                        }
                        else
                        {
                            label.Text = "Contagem não encontrada";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao obter a contagem de chamados: " + ex.Message);
                label.Text = "Erro ao carregar";
            }
        }

        private void dvgChamados_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
