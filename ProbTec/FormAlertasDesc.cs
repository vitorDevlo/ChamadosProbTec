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
    public partial class FormAlertasDesc : Form
    {

        string conexao = ConfigurationManager.ConnectionStrings["bd_Db00001"].ConnectionString;
        private int _idAlerta;

        public FormAlertasDesc(int idAlerta)
        {
            InitializeComponent();
            _idAlerta = idAlerta;
            ConfigurarLayout();
            CarregarDados();
  
        }


        private void ConfigurarLayout()
        {
            this.Size = new Size(655, 750);
            this.Click += (s, e) => this.Close();
            this.FormBorderStyle = FormBorderStyle.FixedSingle; 
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.AutoScroll = true;
            this.Click += (s, e) => this.Close();
        }


        private void CarregarDados()
        {
            try
            {
                using (SqlConnection sqlConn = new SqlConnection(conexao))
                {
                    SqlCommand cmd = new SqlCommand("PPSelChamadoAlertas", sqlConn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@codAlerta", _idAlerta);

                    sqlConn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string contrato = reader["CONTRATO"]?.ToString() ?? "";
                            string equipamento = reader["EQUIPAMENTO"]?.ToString() ?? "";
                            string ocorrencia = reader["OCORRÊNCIA"]?.ToString() ?? "";
                            string dataInicio = reader["DatFlInicio"] != DBNull.Value
                                ? Convert.ToDateTime(reader["DatFlInicio"]).ToString("dd/MM/yyyy")
                                : "N/A";
                            string dataFim = reader["DatFlFim"] != DBNull.Value
                             ? Convert.ToDateTime(reader["DatFlFim"]).ToString("dd/MM/yyyy")
                             : "N/A";

                            string observacao = reader["Observacao"]?.ToString() ?? "";

                            lblTitulo.Text = $"{contrato} - {equipamento}";
                            lblDescricao.Text = $"Ocorrência: {ocorrencia}{Environment.NewLine}" +
                                               $"Início: {dataInicio}{Environment.NewLine}" + $"Fim: {dataFim}{Environment.NewLine}" +
                                               $"Obs: {observacao}";
                        }
                        else
                        {
                            lblTitulo.Text = "Nenhum dado encontrado.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar dados: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        //Botão encerrar o alerta
        private void iconButton1_Click_1(object sender, EventArgs e)
        {
            var confirmacao = MessageBox.Show("Deseja realmente encerrar este alerta?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmacao == DialogResult.No) return;

            string conn = conexao;
            string procedureName = "PPUpdEncerrarAlerta";
            int novoStatus = 2;

            using (SqlConnection sqlConn = new SqlConnection(conn))
            {
                using (SqlCommand comando = new SqlCommand(procedureName, sqlConn))
                {
                    try
                    {
                        comando.CommandType = CommandType.StoredProcedure;
                        comando.Parameters.AddWithValue("@codAlerta", _idAlerta);
                        comando.Parameters.AddWithValue("@NovoStatus", novoStatus);

                        SqlParameter retorno = comando.Parameters.Add("Retorno", SqlDbType.Int);
                        retorno.Direction = ParameterDirection.ReturnValue;

                        sqlConn.Open();
                        comando.ExecuteNonQuery();

                        int resultado = (int)retorno.Value;

                        MessageBox.Show("Alerta encerrado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        this.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erro ao encerrar o chamado: " + ex.Message, "Erro SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void FormAlertasDesc_Load(object sender, EventArgs e)
        {

        }
    }
}

