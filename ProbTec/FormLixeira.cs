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
    public partial class FormLixeira : Form
    {
        string conexao = ConfigurationManager.ConnectionStrings["bd_Db00001"].ConnectionString;

        public FormLixeira()
        {
            InitializeComponent();
            RecarregarDadosGrid();
        }

        //CARREGAR DADOS NA GRID
        public void RecarregarDadosGrid(string termoBusca = null)
        {
            string conn = conexao;
            string procedureName = "PPSelChamadoLixeira";

            try
            {
                using (SqlConnection connection = new SqlConnection(conn))
                {

                    connection.Open();

                    using (SqlCommand cmd = new SqlCommand(procedureName, connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        int idChamado;

                        if (int.TryParse(termoBusca, out idChamado))
                            cmd.Parameters.AddWithValue("@CodChamados", idChamado);
                        else
                            cmd.Parameters.AddWithValue("@CodChamados", DBNull.Value);

                        cmd.Parameters.AddWithValue("@NomContrato", string.IsNullOrEmpty(termoBusca) ? (object)DBNull.Value : termoBusca);
                        cmd.Parameters.AddWithValue("@NumSerie", string.IsNullOrEmpty(termoBusca) ? (object)DBNull.Value : termoBusca);
                        cmd.Parameters.AddWithValue("@IdUsuario", termoBusca);

                        SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd);
                        DataTable dataTable = new DataTable();
                        dataAdapter.Fill(dataTable);

                        this.dvgLixeira.DataSource = dataTable;
                        AplicarFormatacaoGrid(dataTable.Rows.Count);

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar dados do chamado ({procedureName}):\n{ex.Message}");
            }
        }




        // FORMATAÇÃO GRID
        private void AplicarFormatacaoGrid(int rowCount)
        {
            this.dvgLixeira.DefaultCellStyle.Font = new Font(this.dvgLixeira.Font.FontFamily, 9F, FontStyle.Regular);
            this.dvgLixeira.ColumnHeadersHeight = 30;
            this.dvgLixeira.RowTemplate.Height = 30;
            this.dvgLixeira.EnableHeadersVisualStyles = false;
            this.dvgLixeira.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            this.dvgLixeira.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(230, 230, 230);
            this.dvgLixeira.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            this.dvgLixeira.BorderStyle = BorderStyle.None;
            this.dvgLixeira.CellBorderStyle = DataGridViewCellBorderStyle.None;
            this.dvgLixeira.DefaultCellStyle.BackColor = Color.White;
            this.dvgLixeira.DefaultCellStyle.ForeColor = Color.Black;
            this.dvgLixeira.DefaultCellStyle.SelectionBackColor = Color.FromArgb(170, 204, 255);
            this.dvgLixeira.DefaultCellStyle.SelectionForeColor = Color.Black;
            this.dvgLixeira.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(242, 242, 242);
            this.dvgLixeira.RowHeadersVisible = false;
            this.dvgLixeira.AllowUserToResizeColumns = false;
            this.dvgLixeira.AllowUserToResizeRows = false;
            this.dvgLixeira.ReadOnly = true;
            this.dvgLixeira.AllowUserToAddRows = false;
            this.dvgLixeira.AllowUserToDeleteRows = false;
            this.dvgLixeira.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            this.dvgLixeira.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            this.dvgLixeira.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.dvgLixeira.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            if (rowCount > 0 && dvgLixeira.Columns.Count > 0)
            {
                SetCol(dvgLixeira, "ID", 40);
                SetCol(dvgLixeira, "CONTRATO", 150);
                SetCol(dvgLixeira, "EQUIPAMENTO", 120);
                SetCol(dvgLixeira, "OCORRENCIA", 220); 
                SetCol(dvgLixeira, "DAT INICIO", 90);
                SetCol(dvgLixeira, "DAT FIM", 90);
                SetCol(dvgLixeira, "USUÁRIO", 70);
            }
        }

        private void SetCol(DataGridView dgv, string nome, int largura)
        {
            if (dgv.Columns.Contains(nome))
            {
                dgv.Columns[nome].Width = largura;
                dgv.Columns[nome].SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }
    }
}
