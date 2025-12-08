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
    public partial class ucVisualizarFinalizados : UserControl
    {
        private string conexao = ConfigurationManager.ConnectionStrings["bd_Db00001"].ConnectionString;
        private int _codChamadoAtual;
        private int idChamado;


        public ucVisualizarFinalizados(int idChamado)
        {
            InitializeComponent();
            this._codChamadoAtual = idChamado;


        }
        private void ucVisualizarFinalizados_Load_1(object sender, EventArgs e)
        {
            int codigoAtual = ObterCodigoChamado();
            if (codigoAtual > 0)
            {
                CarregarHistoricoChamado(codigoAtual);
            }
        }
        private int ObterCodigoChamado()
        {
            return this._codChamadoAtual;
        }

        private int ObterSetorUsuarioLogado()
        {
            return 1;
        }

        private void CarregarHistoricoChamado(int codChamados)
        {
            string conn = conexao;
            string procedureName = "PPSelChamadosMsg";

            using (SqlConnection conexao = new SqlConnection(conn))
            using (SqlCommand comando = new SqlCommand(procedureName, conexao))
            {
                comando.CommandType = CommandType.StoredProcedure;
                comando.Parameters.AddWithValue("@CodChamados", codChamados);

                try
                {
                    conexao.Open();

                    SqlDataAdapter da = new SqlDataAdapter(comando);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // limpa o painel de mensagens
                    flpChat.SuspendLayout();
                    flpChat.Controls.Clear();

                    foreach (DataRow row in dt.Rows)
                    {
                        string texto = row["MENSAGEM"].ToString();
                        int idUsuarioMsg = Convert.ToInt32(row["USUÁRIO"]);
                        DateTime dataHora = Convert.ToDateTime(row["DATA / HORA"]);

                        var bubble = new ChatBubble();
                        bubble.Mensagem = texto;
                        bubble.DataHora = dataHora;
                        bubble.EnviadaPorMim = (idUsuarioMsg == ObterSetorUsuarioLogado());

                        flpChat.Controls.Add(bubble);
                    }

                    // rolar para a última mensagem
                    if (flpChat.Controls.Count > 0)
                    {
                        var ultimo = flpChat.Controls[flpChat.Controls.Count - 1];
                        flpChat.ScrollControlIntoView(ultimo);
                    }

                    flpChat.ResumeLayout();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao carregar o histórico: " + ex.Message,
                                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        

        private void dvgChat_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }


        //Botão de reabrir chamado
        private void iconButton2_Click(object sender, EventArgs e)
        {
            string conn = conexao;
            string procedureName = "PPUpdReabrirChamado";
            int codigoChamadoAtual = ObterCodigoChamado();

            if (codigoChamadoAtual <= 0)
            {
                MessageBox.Show("Código do chamado inválido. Não foi possível reabrir.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conexao = new SqlConnection(conn))
                {
                    using (SqlCommand cmd = new SqlCommand(procedureName, conexao))
                    {
               
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@CodChamados", codigoChamadoAtual);
                        conexao.Open();
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Chamado reaberto com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        if (this.Parent is Form parentForm)
                        {
                            parentForm.Close();
                        }
                        else if (this.Parent != null)
                        {
                            this.Parent.Controls.Remove(this);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocorreu um erro inesperado: {ex.Message}", "Erro Geral", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void flpChat_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
