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
    public partial class FormEnviarPeriodoQuinzenal : Form
    {
        string conexao = ConfigurationManager.ConnectionStrings["bd_Db00001"].ConnectionString;

        public FormEnviarPeriodoQuinzenal()
        {
            InitializeComponent();
            datFlInicio.Format = DateTimePickerFormat.Short;
            datFlFim.Format = DateTimePickerFormat.Short;
        }


        private void btnGravar_Click(object sender, EventArgs e)
        {
          

            string procedureName = "PPInsChamadoQuinzenal";

            try
            {
                DateTime dataFalhaInicio = datFlInicio.Value.Date;
                DateTime dataFalhalFim = datFlFim.Value.Date;

                using (SqlConnection connection = new SqlConnection(conexao))
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand(procedureName, connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@DatFlInicio", SqlDbType.DateTime).Value = dataFalhaInicio;
                        cmd.Parameters.Add("@DatFlFim", SqlDbType.DateTime).Value = dataFalhalFim;

                        object result = cmd.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            int novoCodChamado = Convert.ToInt32(result);
                            MessageBox.Show($"Chamado #{novoCodChamado} enviado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Chamado enviado, mas o sistema não retornou o número do protocolo.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        }

                    }
                }
            }
            catch (SqlException sqlEx)
            {
                if (sqlEx.Message.Contains("Já existe um chamado em aberto ou em andamento"))
                {
                    MessageBox.Show(sqlEx.Message, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show($"Erro de Banco de Dados:\n{sqlEx.Message}", "Erro SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro inesperado:\n{ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
    }
}
