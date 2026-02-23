using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static ProbTec.ucResponderChamados;

namespace ProbTec
{
    public partial class ucResponderChamados : UserControl
    {

        private string conexao = ConfigurationManager.ConnectionStrings["bd_Db00001"].ConnectionString;
        private int _codChamadoAtual;
        private DetalhesChamado _detalhesChamado;
        private int _idChamado;
        public class DetalhesChamado
        {
            public int CodChamados { get; set; }
            public string Equipamento { get; set; }
            public string Ocorrencia { get; set; }
            public DateTime? DataInicio { get; set; }
            public DateTime? DataFim { get; set; }
            public string Observacao { get; set; }

        }


        public ucResponderChamados(int idChamado)
        {
            InitializeComponent();
            this._codChamadoAtual = idChamado;
            flpChat.FlowDirection = FlowDirection.TopDown;
            flpChat.WrapContents = false;
            flpChat.AutoScroll = true;
        }


        private void ucResponderChamados_Load(object sender, EventArgs e)
        {
            int codigoAtual = ObterCodigoChamado();

            CarregarDetalhesDoChamado(codigoAtual);

            if (codigoAtual > 0)
            {
                CarregarHistoricoChamado(codigoAtual);
            }

            CarregarDetalhesResponsáveis(codigoAtual);
        }


        private void CarregarDetalhesDoChamado(int codChamado)
        {
            string procedureName = "PPSelBuscarDetalhesChamadoPorID";

            using (SqlConnection sqlConn = new SqlConnection(conexao))
            using (SqlCommand command = new SqlCommand(procedureName, sqlConn))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@CodChamados", codChamado);

                try
                {
                    sqlConn.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            _detalhesChamado = new DetalhesChamado
                            {
                                CodChamados = Convert.ToInt32(reader["CodChamados"]),
                                Equipamento = reader["NumSerie"].ToString(),
                                Ocorrencia = reader["DescOcorrencia"].ToString(),

                                DataInicio = reader["DatFlInicio"] != DBNull.Value
                                ? (DateTime?)Convert.ToDateTime(reader["DatFlInicio"])
                                : null,

                                DataFim = reader["DatFlFim"] != DBNull.Value
                                ? (DateTime?)Convert.ToDateTime(reader["DatFlFim"])
                                : null,

                                Observacao = reader["AberturaDescricao"] != DBNull.Value
                                ? reader["AberturaDescricao"].ToString().Trim()
                                : string.Empty
                            };

                            ExibirDetalhesNaTela();
                        }
                        else
                        {
                            MessageBox.Show("Detalhes do chamado não encontrados.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erro ao buscar detalhes do chamado: {ex.Message}", "Erro de Banco de Dados", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void ExibirDetalhesNaTela()
        {
            if (_detalhesChamado == null) return;

            lblIdChamado.Text = $"#{_detalhesChamado.CodChamados}";
            lblEquipamento.Text = _detalhesChamado.Equipamento;
            lblOcorrencia.Text = _detalhesChamado.Ocorrencia;

            string formatoData = "dd/MM/yyyy";
            lblDataInicio.Text = _detalhesChamado.DataInicio.HasValue
                                 ? _detalhesChamado.DataInicio.Value.ToString(formatoData)
                                 : "N/A";

            lblDataFim.Text = _detalhesChamado.DataFim.HasValue
                              ? _detalhesChamado.DataFim.Value.ToString(formatoData)
                              : "N/A";

            flpChat.SuspendLayout();
            flpChat.Controls.Clear();

            if (!string.IsNullOrWhiteSpace(_detalhesChamado.Observacao))
            {
                var bubbleAbertura = new ChatBubble();

                bubbleAbertura.Mensagem = _detalhesChamado.Observacao;
                bubbleAbertura.Usuario = "Observação";
                bubbleAbertura.EnviadaPorMim = false;
                bubbleAbertura.Width = flpChat.ClientSize.Width - 30;

                if (_detalhesChamado.DataInicio.HasValue)
                    bubbleAbertura.DataHora = _detalhesChamado.DataInicio.Value;

                flpChat.Controls.Add(bubbleAbertura);
            }

            flpChat.ResumeLayout();

        }

        private void iconButton2_Click(object sender, EventArgs e)
        {
            string conn = conexao;
            string procedureName = "PPInsChamadosMsg";
            int codigoChamadoAtual = ObterCodigoChamado();
            int setorUsuarioLogado = SessaoUsuario.CodUsuarioLogado;
            string mensagemParaEnviar = txtNovaMensagem.Text.Trim();

            if (string.IsNullOrEmpty(mensagemParaEnviar))
            {
                MessageBox.Show("Por favor, digite uma mensagem antes de enviar.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conexao = new SqlConnection(conn))
            {
                using (SqlCommand comando = new SqlCommand(procedureName, conexao))
                {
                    try
                    {
                        comando.CommandType = CommandType.StoredProcedure;

                        comando.Parameters.AddWithValue("@CodChamados", codigoChamadoAtual);
                        comando.Parameters.AddWithValue("@IdUsuario", setorUsuarioLogado);
                        comando.Parameters.AddWithValue("@Mensagem", mensagemParaEnviar);
                        comando.Parameters.Add("@imagem", SqlDbType.VarBinary).Value = DBNull.Value;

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


        private void iconButton1_Click(object sender, EventArgs e)
        {
            string conn = conexao;
            string procedureName = "PPUpdEncerrarChamado";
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

                        comando.Parameters.AddWithValue("@CodChamados", codigoChamadoAtual);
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


        public void CarregarDadosChamado(int idChamado)
        {
            this._codChamadoAtual = idChamado;
            CarregarDetalhesDoChamado(idChamado);
            CarregarHistoricoChamado(idChamado);
            CarregarDetalhesResponsáveis(idChamado);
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

                    flpChat.SuspendLayout();
                    flpChat.Controls.Clear();

                    foreach (DataRow row in dt.Rows)
                    {
                        string nome = row["NOME"].ToString();
                        int idUsuarioMsg = Convert.ToInt32(row["USUÁRIO"]);
                        string texto = row["MENSAGEM"].ToString();
                        DateTime dataHora = Convert.ToDateTime(row["DATA / HORA"]);
                        string caminhoFoto = row["IMAGEM"] != DBNull.Value ? row["IMAGEM"].ToString() : string.Empty;


                        var bubble = new ChatBubble
                        {
                            Usuario = nome,
                            Mensagem = texto,
                            DataHora = dataHora,
                            EnviadaPorMim = (idUsuarioMsg == SessaoUsuario.CodUsuarioLogado),
                            Width = flpChat.Width - 25
                        };

                        if (!string.IsNullOrEmpty(caminhoFoto) && File.Exists(caminhoFoto))
                        {
                            try
                            {
                                bubble.ImagemAnexo = Image.FromFile(caminhoFoto);
                            }
                            catch (Exception)
                            {
                                bubble.Mensagem += " (Anexo não encontrado no servidor)";
                            }
                        }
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


        private void iconButton4_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Imagens|*.jpg;*.jpeg;*.png;*.gif";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string pastaDestino = @"\\192.168.0.30\tools\ChamadosProbTec\Anexo";

                        if (!Directory.Exists(pastaDestino))
                        {
                            Directory.CreateDirectory(pastaDestino);
                        }

                        string extensao = Path.GetExtension(ofd.FileName);
                        string nomeArquivoUnico = Guid.NewGuid().ToString() + extensao;
                        string caminhoCompleto = Path.Combine(pastaDestino, nomeArquivoUnico);

                        File.Copy(ofd.FileName, caminhoCompleto, true);

                        SalvarCaminhoNoBanco(caminhoCompleto);

                        MessageBox.Show("Imagem salva com sucesso no servidor!");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erro ao processar imagem: " + ex.Message);
                    }
                }
            }
        }


        private void SalvarCaminhoNoBanco(string caminhoArquivo)
        {
            using (SqlConnection conn = new SqlConnection(conexao))
            {
                using (SqlCommand cmd = new SqlCommand("PPInsChamadosMsg", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@CodChamados", ObterCodigoChamado());
                    cmd.Parameters.AddWithValue("@IdUsuario", SessaoUsuario.CodUsuarioLogado);
                    cmd.Parameters.AddWithValue("@Mensagem", "Arquivo de imagem anexado.");
                    cmd.Parameters.Add("@imagem", SqlDbType.VarChar).Value = caminhoArquivo;

                    try
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery();

                        CarregarHistoricoChamado(ObterCodigoChamado());
                        txtNovaMensagem.Clear();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erro ao salvar referência no banco: " + ex.Message);
                    }
                }
            }
        }


        private int ObterCodigoChamado()
        {
            return this._codChamadoAtual;
        }
        public void CarregarDetalhesResponsáveis(int idChamado)
        {
            string conn = conexao;
            string procedureName = "PPGetDetalhesUsuariosChamado";
            int idUsuarioDoBanco = SessaoUsuario.CodUsuarioLogado;
            using (SqlConnection conexao = new SqlConnection(conn))
            using (SqlCommand cmd = new SqlCommand(procedureName, conexao))
            {

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CodChamados", idChamado);

                try
                {
                    conexao.Open();
                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        string abertoPor = dr["NomeUsuarioAbertura"].ToString();
                        string editadoPor = dr["NomeUsuarioEdicao"].ToString();
                        string finalizadoPor = dr["NomeUsuarioFinalizacao"].ToString();

                        lblRemetente.Text = $"Aberto por: {abertoPor}";
                        lblEditado.Text = $"Última edição: {(string.IsNullOrEmpty(editadoPor) ? "Ninguém" : editadoPor)}";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao buscar detalhes: " + ex.Message);
                }
            }
        }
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
        private void lblOcorrencia_Click(object sender, EventArgs e)
        {

        }
        private void lblRemetente_Click(object sender, EventArgs e)
        {

        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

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
        private void openFileDialog1_FileOk(object sender, CancelEventArgs e)
        {

        }
        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}