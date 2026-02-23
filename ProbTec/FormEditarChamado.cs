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
    public partial class FormEditarChamado : Form
    {
        private int _chamadoId;
        string conexao = ConfigurationManager.ConnectionStrings["bd_Db00001"].ConnectionString;

        public FormEditarChamado(int chamadoId)
        {
            InitializeComponent();
            _chamadoId = chamadoId;
            CarregarOcorrencias();
        }
      

        //BOTÃO SALVAR
        private void iconButton2_Click(object sender, EventArgs e)
        {
            int codusuarioEd = SessaoUsuario.CodUsuarioLogado;

            string conn = conexao;
            string procedureName = "PPUpdChamado";
            try
            {
                int CodChamados = _chamadoId;    
                int codOcorrencia = Convert.ToInt32(cmbOcorrencia.SelectedValue);
                string aberturaDescricao = txtObservacao.Text;
  

                DateTime dataFalhaInicio = datFlInicio.Value.Date;
                DateTime dataFalhalFim = datFlFim.Value.Date;
                dataFalhaInicio = datFlInicio.Value.Date;
                dataFalhalFim = datFlFim.Value.Date;

                using (SqlConnection sqlConnection = new SqlConnection(conn))
                {
                    using (SqlCommand sqlCommand = new SqlCommand(procedureName, sqlConnection))
                    {
                        sqlCommand.CommandType = CommandType.StoredProcedure;
                        sqlCommand.Parameters.AddWithValue("@CodChamados", _chamadoId);      
                        sqlCommand.Parameters.AddWithValue("@CodOcorrencia", codOcorrencia);
                        sqlCommand.Parameters.AddWithValue("@DatFlInicio", dataFalhaInicio);
                        sqlCommand.Parameters.AddWithValue("@DatFlFim", dataFalhalFim);
                        sqlCommand.Parameters.AddWithValue("@AberturaDescricao", aberturaDescricao);
                        sqlCommand.Parameters.AddWithValue("@CodUsuarioEd", codusuarioEd);


                        sqlConnection.Open();
                        sqlCommand.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Chamado atualizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao atualizar o chamado: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);


            }
        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

        }


        // CARREGAR OCORRÊNCIAS
        private void CarregarOcorrencias()
        {

            string query = "PPSelChamadoOcorrencias";
            DataTable ocorrencia = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(conexao))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(ocorrencia);
                        }
                    }
                }
                BindingSource bdsOcorrencia = new BindingSource();
                bdsOcorrencia.DataSource = ocorrencia;
                cmbOcorrencia.DataSource = bdsOcorrencia;
                cmbOcorrencia.DisplayMember = "DescOcorrencia";
                cmbOcorrencia.ValueMember = "CodOcorrencia";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar contratos:\n{ex.Message}", "Erro de Banco de Dados", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

