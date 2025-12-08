using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProbTec
{
    public partial class ucResponderChamados : UserControl
    {

        private string conexao = ConfigurationManager.ConnectionStrings["bd_Db00001"].ConnectionString;
        private int _codChamadoAtual;
        private int idChamado;


        public ucResponderChamados(int idChamado)
        {
            InitializeComponent();
            this._codChamadoAtual = idChamado;
            pnlDescricao.Resize += pnlDescricao_Resize;
        }

     
        private void ucResponderChamados_Load(object sender, EventArgs e)
        {           
            int codigoAtual = ObterCodigoChamado();
            if (codigoAtual > 0)
            {
                CarregarHistoricoChamado(codigoAtual);
            }
        }


        // BOTÃO DE ENVIAR MENSAGEM 
        private void iconButton2_Click(object sender, EventArgs e)
        {
            string conn = conexao;
            string procedureName = "PPInsChamadosMsg";

            int codigoChamadoAtual = ObterCodigoChamado(); 
            int setorUsuarioLogado = ObterSetorUsuarioLogado(); 
            string mensagemParaEnviar = txtNovaMensagem.Text.Trim();

            if (string.IsNullOrEmpty(mensagemParaEnviar))
            {
                MessageBox.Show("Por favor, digite uma mensagem antes de enviar.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conexao = new SqlConnection(conn))
            {
                using (SqlCommand comando = new SqlCommand(procedureName,  conexao))
                {
                    try
                    {
                        comando.CommandType = CommandType.StoredProcedure;

                        comando.Parameters.AddWithValue("@CodChamados", codigoChamadoAtual);
                        comando.Parameters.AddWithValue("@IdUsuario", setorUsuarioLogado);
                        comando.Parameters.AddWithValue("@Mensagem", mensagemParaEnviar);
                        conexao.Open();
                        comando.ExecuteNonQuery(); 
                        txtNovaMensagem.Clear();


                        CarregarHistoricoChamado(codigoChamadoAtual);

                       
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erro ao registrar a mensagem: " + ex.Message, "Erro SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        
        // BOTÃO ENCERRAR MENSAGEM 
        private void iconButton1_Click(object sender, EventArgs e)
        {
            string conn = conexao;
            string procedureName = "PPUpdEncerrarChamado";

            int codigoChamadoAtual = ObterCodigoChamado();
            int novoStatus = 3;
            DateTime datFechamento = DateTime.Now;

            using (SqlConnection conexao = new SqlConnection(conn))
            {
                using (SqlCommand comando = new SqlCommand(procedureName, conexao))
                {
                    try
                    {
                        comando.CommandType = CommandType.StoredProcedure;

                        comando.Parameters.AddWithValue("@CodChamados", codigoChamadoAtual);
                        comando.Parameters.AddWithValue("@NovoStatus", novoStatus);
                        comando.Parameters.AddWithValue("@DatFechamento", datFechamento);

                        SqlParameter retorno = comando.Parameters.Add("Retorno", SqlDbType.Int);
                        retorno.Direction = ParameterDirection.ReturnValue;

                        conexao.Open();
                        comando.ExecuteNonQuery();

                        int resultado = (int)retorno.Value;

                        switch (resultado)
                        {
                            case 0:
                                MessageBox.Show("Chamado concluído com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                txtNovaMensagem.Clear();
                                CarregarHistoricoChamado(codigoChamadoAtual);
                                break;
                            case 1:
                                MessageBox.Show($"Erro: O chamado de código {codigoChamadoAtual} não foi encontrado.", "Erro de Encerramento", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                break;
                            case 2:
                                MessageBox.Show("Erro: O status de encerramento enviado não é válido (deve ser 3).", "Erro de Encerramento", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                break;
                            default:
                                MessageBox.Show($"Erro desconhecido ao encerrar o chamado. Código de retorno: {resultado}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                break;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erro ao encerrar o chamado: " + ex.Message, "Erro SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }


        // CARREGAR HISTÓRICO DE MENSAGENS DO CHAMADO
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

        

        private int ObterCodigoChamado()
        {
            return this._codChamadoAtual;         
        }
        private int ObterSetorUsuarioLogado()
        {
            return 1;
        }


        private GraphicsPath GetRoundedRectangle(Rectangle bounds, int radius)
        {
            int diameter = radius * 2;
            Size size = new Size(diameter, diameter);
            Rectangle arc = new Rectangle(bounds.Location, size);
            GraphicsPath path = new GraphicsPath();

            path.AddArc(arc, 180, 90);
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);
            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();
            return path;
        }
        private void pnlDescricao_Resize(object sender, EventArgs e)
        {
            pnlDescricao.Invalidate(); 
        }
        private void pnlDescricao_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            int radius = 10; 
            Rectangle bounds = new Rectangle(0, 0, pnlDescricao.Width, pnlDescricao.Height);
            GraphicsPath path = GetRoundedRectangle(bounds, radius);
            pnlDescricao.Region = new Region(path);  
        }







        private void txtNovaMensagem_TextChanged(object sender, EventArgs e)
        {

        }
        private void DescricaoChamado_Click(object sender, EventArgs e)
        {

        }
        private void IdDoChamado_Click(object sender, EventArgs e)
        {

        }
        private void label2_Click(object sender, EventArgs e)
        {

        }
        private void flpChat_Paint(object sender, PaintEventArgs e)
        {

        }
    
    }
}