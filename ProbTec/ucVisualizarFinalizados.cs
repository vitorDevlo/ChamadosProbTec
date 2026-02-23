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
        private DetalhesChamado _detalhesChamado;


        public ucVisualizarFinalizados(int idChamado)
        {
            InitializeComponent();
            this._codChamadoAtual = idChamado;
            flpChat.FlowDirection = FlowDirection.TopDown;
            flpChat.WrapContents = false;
            flpChat.AutoScroll = true;
        }


        private void ucVisualizarFinalizados_Load_1(object sender, EventArgs e)
        {
            int codigoAtual = ObterCodigoChamado();
            if (codigoAtual > 0)
            {
                CarregarHistoricoChamado(codigoAtual);
            }
            CarregarDetalhesDoChamado(codigoAtual);
            CarregarDetalhesResponsáveis(codigoAtual);

        }

        private int ObterCodigoChamado()
        {
            return this._codChamadoAtual;
        }


        public class DetalhesChamado
        {
            public int CodChamados { get; set; }
            public string Equipamento { get; set; }
            public string Ocorrencia { get; set; }
            public DateTime? DataInicio { get; set; }
            public DateTime? DataFim { get; set; }
            public string Observacao { get; set; }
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

                                Observacao = reader["AberturaDescricao"].ToString(),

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
        }


        private void CarregarHistoricoChamado(int codChamados)
        {
            string conn = conexao;
            string procedureName = "PPSelChamadosMsg";
            int idUsuarioDoBanco = SessaoUsuario.CodUsuarioLogado;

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

                    if (_detalhesChamado != null && !string.IsNullOrWhiteSpace(_detalhesChamado.Observacao))
                    {
                        var bubbleAbertura = new ChatBubble
                        {
                            Mensagem = _detalhesChamado.Observacao.Trim(),
                            Usuario = "Observação",
                            EnviadaPorMim = false,
                            Width = flpChat.ClientSize.Width - 30,
                            DataHora = _detalhesChamado.DataInicio ?? DateTime.Now
                        };
                        flpChat.Controls.Add(bubbleAbertura);
                    }

                    foreach (DataRow row in dt.Rows)
                    {
                        string nome = row["NOME"].ToString();
                        int idUsuarioMsg = Convert.ToInt32(row["USUÁRIO"]);
                        string texto = row["MENSAGEM"].ToString();
                        DateTime dataHora = Convert.ToDateTime(row["DATA / HORA"]);

                        if( !string.IsNullOrWhiteSpace(texto))
                        {
                            var bubble = new ChatBubble
                            {
                                Usuario = row["NOME"].ToString(),
                                Mensagem = texto.Trim(),
                                DataHora = Convert.ToDateTime(row["DATA / HORA"]),
                                EnviadaPorMim = (Convert.ToInt32(row["USUÁRIO"]) == SessaoUsuario.CodUsuarioLogado),
                                Width = flpChat.Width - 25
                            };
                            flpChat.Controls.Add(bubble);
                        }
                      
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

        private void iconButton3_Click(object sender, EventArgs e)
        {
            Control container = this.Parent;
            if (container != null)
            {
                container.Controls.Remove(this);
            }
            ucChamadosFinalizados chamadosFinalizadosUC = new ucChamadosFinalizados();
            chamadosFinalizadosUC.Dock = DockStyle.Fill;

            if (container != null)
            {
                container.Controls.Add(chamadosFinalizadosUC);
                chamadosFinalizadosUC.BringToFront();
            }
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

                    if (dr.Read())
                    {
                        string abertoPor = dr["NomeUsuarioAbertura"].ToString();
                        string editadoPor = dr["NomeUsuarioEdicao"].ToString();
                        string finalizadoPor = dr["NomeUsuarioFinalizacao"].ToString();

                        lblFinalizacao.Text = $"Finalizado por: {(string.IsNullOrEmpty(finalizadoPor) ? "Pendente" : finalizadoPor)}";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao buscar detalhes: " + ex.Message);
                }
            }
        }

    }
}
