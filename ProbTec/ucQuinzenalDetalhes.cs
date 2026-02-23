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
    public partial class ucQuinzenalDetalhes : UserControl
    {
        private string conexao = ConfigurationManager.ConnectionStrings["bd_Db00001"].ConnectionString;
        private int _codChamadoAtual;
        private int _idChamado;
        private int _idContrato; 
        private int _idPeriodo;

        public ucQuinzenalDetalhes(int idContrato, int idPeriodo)
        {
            InitializeComponent();
            this._idContrato = idContrato;
            this._idPeriodo = idPeriodo;

            flpChat.FlowDirection = FlowDirection.TopDown;
            flpChat.WrapContents = false;
            flpChat.AutoScroll = true;
        }

        private void ucQuinzenalDetalhes_Load(object sender, EventArgs e)
        {
            if (_idContrato > 0)
            {
                CarregarDadosGerais();
            }
        }


        // CARREGA O HISTÓRICO DE MENSAGENS
        private void CarregarDadosGerais()
        {
            CarregarHistoricoQuinzenal(_idContrato);
        }     

        private void CarregarHistoricoQuinzenal (int IdContrato)
        {

            string conn = conexao;
            string procedureName = "PPSelChamadoQuinzenal";

            using (SqlConnection sqlConexao = new SqlConnection(conn))
            using (SqlCommand comando = new SqlCommand(procedureName, sqlConexao))
            {
                comando.CommandType = CommandType.StoredProcedure;
                comando.Parameters.AddWithValue("@ID_Contrato", IdContrato);

                try
                {
                    sqlConexao.Open();
                    SqlDataAdapter da = new SqlDataAdapter(comando);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    flpChat.SuspendLayout();
                    flpChat.Controls.Clear();

                    if (dt.Rows.Count > 0)
                    {
                        DataRow primeiraLinha = dt.Rows[0];

                        lblIdChamado.Text = "#" + _idContrato.ToString();
                        lblContrato.Text = primeiraLinha["NomContrato"].ToString(); // Nome da coluna no SQL
                        lblDataInicio.Text = Convert.ToDateTime(primeiraLinha["DatFlInicio"]).ToShortDateString();
                        lblDataFim.Text = Convert.ToDateTime(primeiraLinha["DatFlFim"]).ToShortDateString();

                        string abertura = dt.Rows[0]["AberturaDescricao"].ToString();
                        if (!string.IsNullOrEmpty(abertura))
                        {
                            var bubbleAbertura = new ChatBubble();
                            bubbleAbertura.Mensagem = "ABERTURA DO CHAMADO: " + abertura;
                            bubbleAbertura.Usuario = "Processamento";
                            bubbleAbertura.EnviadaPorMim = false;
                            bubbleAbertura.Width = flpChat.ClientSize.Width - 30;
                            flpChat.Controls.Add(bubbleAbertura);
                        }

                        foreach (DataRow row in dt.Rows)
                        {                           
                            if (row["ID_Resposta"] == DBNull.Value) continue;

                            var bubble = new ChatBubble();
                            bubble.Mensagem = row["Mensagem"].ToString();

                            if (row["DataResposta"] != DBNull.Value)
                                bubble.DataHora = Convert.ToDateTime(row["DataResposta"]);

                            int idUsuarioMsg = Convert.ToInt32(row["IDUsuario"]);
                            bubble.EnviadaPorMim = (idUsuarioMsg == SessaoUsuario.CodUsuarioLogado);
                            bubble.Usuario = bubble.EnviadaPorMim ? "Eu" : (idUsuarioMsg == 0 ? "Processamento" : "Suporte");

                            bubble.Width = flpChat.ClientSize.Width - 30;
                            flpChat.Controls.Add(bubble);
                        }
                    }

                    if (flpChat.Controls.Count > 0)
                        flpChat.ScrollControlIntoView(flpChat.Controls[flpChat.Controls.Count - 1]);

                    flpChat.ResumeLayout();
                }
                catch (Exception ex) { MessageBox.Show("Erro ao carregar histórico: " + ex.Message); }
            }        
        }



        // BOTÃO ENVIAR RESPOSTA
        private void iconButton2_Click(object sender, EventArgs e)
        {
            string procedureName = "PPInsChamadoQuinzenalResposta";
            int idUsuarioLogado = SessaoUsuario.CodUsuarioLogado;

            try
            {
                using (SqlConnection connection = new SqlConnection(conexao))
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand(procedureName, connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@ID_Contrato", _idContrato);
                        cmd.Parameters.AddWithValue("@ID_Periodo", _idPeriodo); 
                        cmd.Parameters.AddWithValue("@IDUsuario", idUsuarioLogado);
                        cmd.Parameters.AddWithValue("@Mensagem", txtNovaMensagem.Text);
                        cmd.ExecuteNonQuery();

                        txtNovaMensagem.Clear();
                        CarregarHistoricoQuinzenal(_idContrato);

                        MessageBox.Show("Resposta registrada com sucesso!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao salvar: {ex.Message}");
            }
            
        }      




        // BOTÃO VOLTAR
        public event EventHandler OnVoltar;
        private void iconButton3_Click(object sender, EventArgs e)
        {

            OnVoltar?.Invoke(this, EventArgs.Empty);

            if (this.Parent != null)
            {
                Control parent = this.Parent;
                parent.Controls.Remove(this);
                this.Dispose();
            }     
        }


        // ENCERRAR CHAMADO QUINZENAL
        private void iconButton1_Click(object sender, EventArgs e)
        {
            string conn = conexao;
            string procedureName = "PPUpdEncerrarChamadoQuinzenal";
            int setorUsuarioLogado = SessaoUsuario.CodUsuarioLogado;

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

                        comando.Parameters.AddWithValue("@ID_Contrato", codigoChamadoAtual);
                        comando.Parameters.AddWithValue("@NovoStatus", novoStatus);
                        comando.Parameters.AddWithValue("@CodUsuarioF", setorUsuarioLogado);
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
                                OnVoltar?.Invoke(this, EventArgs.Empty);

                                txtNovaMensagem.Clear();
                                CarregarHistoricoQuinzenal(_idContrato);
                                this.Parent.Controls.Remove(this);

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


        private int ObterCodigoChamado()
        {
            return this._idContrato;
        }
    }
}
