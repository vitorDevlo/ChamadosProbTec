using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProbTec
{
    public partial class ucListaChamados : UserControl
    {

        string conexao = ConfigurationManager.ConnectionStrings["bd_Db00001"].ConnectionString;
        private string codigoBanco;
        private int idChamado;

        public ucListaChamados()
        {
            InitializeComponent();
        }


        // GRID CHAMADOS ABERTOS
        private void dvgChamadosAbertos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.ColumnIndex == dvgChamadosAbertos.Columns["RESPONDER"].Index && e.RowIndex >= 0)
            {
                int idChamado = Convert.ToInt32(dvgChamadosAbertos.Rows[e.RowIndex].Cells["ID"].Value);


                if (this.ParentForm is Home principal)
                {
                    principal.IrParaResponderChamado(idChamado);
                }

                string equipamento = dvgChamadosAbertos.Rows[e.RowIndex].Cells["EQUIPAMENTO"].Value.ToString();
                string tituloOcorrencia = dvgChamadosAbertos.Rows[e.RowIndex].Cells["OCORRENCIA"].Value.ToString();
                string dataAbertura = dvgChamadosAbertos.Rows[e.RowIndex].Cells["DATA ABERTURA"].Value.ToString();
                string tituloCompleto = $"ID: {idChamado} - {tituloOcorrencia}";
                int idUsuarioDoBanco = SessaoUsuario.CodUsuarioLogado;

                string procedureName = "PPUpdChamadosVisu";
                try
                {
                    using (SqlConnection sqlConn = new SqlConnection(conexao))
                    {
                        using (SqlCommand command = new SqlCommand(procedureName, sqlConn))
                        {
                            command.CommandType = CommandType.StoredProcedure;
                            command.Parameters.AddWithValue("@CodChamados", idChamado);
                            command.Parameters.AddWithValue("@IdUsuario", idUsuarioDoBanco);
                            sqlConn.Open();

                            int linhasAfetadas = command.ExecuteNonQuery();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao carregar chamados: " + ex.Message);
                }
                foreach (Control ctrl in this.Controls)
                {
                    if (ctrl is ucChamadosAbertos)
                    {
                        this.Controls.Remove(ctrl);
                        break;
                    }
                }
                ucResponderChamados responderUC = new ucResponderChamados(idChamado);
                responderUC.Dock = DockStyle.Fill;

                responderUC.OnVoltar += (s, args) =>
                {
                    this.Controls.Remove(responderUC);
                    responderUC.Dispose(); 
                };

                this.Controls.Add(responderUC);
                responderUC.BringToFront();
                
            }
        }


        public void CarregarChamados(string codigoBanco)
        {

            var responderExistente = this.Controls.OfType<ucResponderChamados>().FirstOrDefault();
            if (responderExistente != null)
            {
                this.Controls.Remove(responderExistente);
                responderExistente.Dispose(); 
            }

            string conn = conexao;
            string procedureName = "PPSelBuscarChamadosPorBanco";

            try
            {
                using (SqlConnection sqlConn = new SqlConnection(conexao))
                {
                    using (SqlCommand command = new SqlCommand(procedureName, sqlConn))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@Banco", codigoBanco);
                        sqlConn.Open();

                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        DataTable dtChamados = new DataTable();
                        adapter.Fill(dtChamados);
                   
                        dvgChamadosAbertos.DataSource = dtChamados;
                        this.dvgChamadosAbertos.Columns["ID"].Width = 57;
                        this.dvgChamadosAbertos.Columns["EQUIPAMENTO"].Width = 130;
                        this.dvgChamadosAbertos.Columns["OCORRENCIA"].Width = 375;
                        this.dvgChamadosAbertos.Columns["DATA ABERTURA"].Width = 153;
                        this.dvgChamadosAbertos.Columns["STATUS"].Width = 135;
                        this.dvgChamadosAbertos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
                        this.dvgChamadosAbertos.DefaultCellStyle.Font = new Font(this.dvgChamadosAbertos.Font.FontFamily, 9F, FontStyle.Regular);
                        this.dvgChamadosAbertos.ColumnHeadersHeight = 30;
                        this.dvgChamadosAbertos.RowTemplate.Height = 30;
                        this.dvgChamadosAbertos.EnableHeadersVisualStyles = false;
                        this.dvgChamadosAbertos.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
                        this.dvgChamadosAbertos.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(230, 230, 230);
                        this.dvgChamadosAbertos.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
                        this.dvgChamadosAbertos.BorderStyle = BorderStyle.None;
                        this.dvgChamadosAbertos.CellBorderStyle = DataGridViewCellBorderStyle.None;
                        this.dvgChamadosAbertos.DefaultCellStyle.BackColor = Color.White;
                        this.dvgChamadosAbertos.DefaultCellStyle.ForeColor = Color.Black;
                        this.dvgChamadosAbertos.DefaultCellStyle.SelectionBackColor = Color.FromArgb(170, 204, 255);
                        this.dvgChamadosAbertos.DefaultCellStyle.SelectionForeColor = Color.Black;
                        this.dvgChamadosAbertos.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(242, 242, 242);
                        this.dvgChamadosAbertos.RowHeadersVisible = false;
                        this.dvgChamadosAbertos.AllowUserToResizeColumns = false;
                        this.dvgChamadosAbertos.AllowUserToResizeRows = false;
                        this.dvgChamadosAbertos.ReadOnly = true;
                        this.dvgChamadosAbertos.AllowUserToAddRows = false;
                        this.dvgChamadosAbertos.AllowUserToDeleteRows = false;
                        this.dvgChamadosAbertos.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        this.dvgChamadosAbertos.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        this.dvgChamadosAbertos.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
                        this.dvgChamadosAbertos.Columns["EQUIPAMENTO"].SortMode = DataGridViewColumnSortMode.NotSortable;
                        this.dvgChamadosAbertos.Columns["OCORRENCIA"].SortMode = DataGridViewColumnSortMode.NotSortable;
                        this.dvgChamadosAbertos.Columns["DATA ABERTURA"].SortMode = DataGridViewColumnSortMode.NotSortable;
                        this.dvgChamadosAbertos.Columns["STATUS"].SortMode = DataGridViewColumnSortMode.NotSortable;

                        DataGridViewButtonColumn btnAbrir = new DataGridViewButtonColumn();
                        btnAbrir.Name = "RESPONDER";
                        btnAbrir.HeaderText = "DETALHES";
                        btnAbrir.Text = "ABRIR";
                        btnAbrir.UseColumnTextForButtonValue = true;
                        btnAbrir.Width = 119;                        

                        if (dvgChamadosAbertos.Columns.Contains("RESPONDER") == false)
                        {
                            dvgChamadosAbertos.Columns.Add(btnAbrir);
                        }
                    }
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar chamados: " + ex.Message);
            }
        }


        //BOTÃO VOLTAR
        private void iconButton3_Click(object sender, EventArgs e)
        {
            if (this.ParentForm is Home principal)
            {
                principal.MostrarUC(3); 
            }

        }
    }
}
