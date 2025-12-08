using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProbTec
{
    public partial class ucChamadosAbertos : UserControl
    {

        string conexao = ConfigurationManager.ConnectionStrings["bd_Db00001"].ConnectionString;

        public ucChamadosAbertos()
        {
            InitializeComponent();
        
            var labels = new Dictionary<int, Label>
            {
                { 1, lblQuantJundiai },
                { 32, lblQuantItaqua },
                { 43, lblQuantSaoCaetano },
                { 44, lblQuantPinda },
                { 45, lblQuantCapivari },
                { 46, lblQuantCotia },
                { 47, lblQuantMaua },
                { 48, lblQuantSantoAndre },
                { 49, lblQuantNovaOdessa },
                { 50, lblQuantMtGrossoDourados },
                { 51, lblQuantAraras },
                { 52, lblQuantSaoJosedoRioPreto },
                { 53, lblQuantAPD },
                { 54, lblQuantItapevi },
                { 56, lblQuantPaulinia },
                { 58, lblQuantAraraquara },
                { 59, lblQuantIndaiatuba },
                { 60, lblQuantJundiaiArco },
                { 62, lblQuantJarinu },
                { 63, lblQuantManaus },
                { 64, lblQuantTresLagoas },
                { 65, lblQuantTangaraDaSerra },
                { 66, lblQuantSantanadeParnaiba },
                { 67, lblQuantCampoGrande },
                { 68, lblQuantMtGrossoGeral }

            };

            var botoes = new Dictionary<int, Button>
            {          
                { 1, btnJundiai },
                { 32, btnItaqua },
                { 43, btnSaoCaetanoDoSul },
                { 44, btnPinda },
                { 45, btnCapivari },
                { 46, btnCotia },
                { 47, btnMaua },
                { 48, btnSantoAndre },
                { 49, btnNovaOdessa },
                { 50, btnMatoGrossoDourados },
                { 51, btnAraras },
                { 52, btnSaoJoseDoRioPreto },
                { 53, btnAPD },
                { 54, btnItapevi },
                { 56, btnPaulinia },
                { 58, btnAraraquara },
                { 59, btnIndaiatuba },
                { 60, btnJundiaiArco },
                { 62, btnJarinu },
                { 63, btnManaus },
                { 64, btnTresLagoas },
                { 65, btnTangaraDaSerra },
                { 66, btnSantanaDeParnaiba },
                { 67, btnCampoGrande },
                { 68, btnMatoGrossoGeral }
            };

            foreach (var codigoLabel in labels)
            {
                int codigoBanco = codigoLabel.Key;
                Label label = codigoLabel.Value;

                if (botoes.TryGetValue(codigoBanco, out Button botao))
                {
                    
                    AplicarCorEContagem(botao, label, codigoBanco);
                }
                else
                {
                    label.Text = "Sem Botão";
                }
            }

            var bancos = new Dictionary<int, Label>
            {
                { 1, lblQuantJundiai },
                { 32, lblQuantItaqua },
                { 43, lblQuantSaoCaetano },
                { 44, lblQuantPinda },
                { 45, lblQuantCapivari },
                { 46, lblQuantCotia },
                { 47, lblQuantMaua },
                { 48, lblQuantSantoAndre },
                { 49, lblQuantNovaOdessa },
                { 50, lblQuantMtGrossoDourados },
                { 51, lblQuantAraras },
                { 52, lblQuantSaoJosedoRioPreto },
                { 53, lblQuantAPD },
                { 54, lblQuantItapevi },
                { 56, lblQuantPaulinia },
                { 58, lblQuantAraraquara },
                { 59, lblQuantIndaiatuba },
                { 60, lblQuantJundiaiArco },
                { 62, lblQuantJarinu },
                { 63, lblQuantManaus },
                { 64, lblQuantTresLagoas },
                { 65, lblQuantTangaraDaSerra },
                { 66, lblQuantSantanadeParnaiba },
                { 67, lblQuantCampoGrande },
                { 68, lblQuantMtGrossoGeral }
            };

            foreach (var codigo in bancos)
            {
                AtualizarChamadosContagem(codigo.Key, codigo.Value);
            }
        }

        private void AtualizarChamadosContagem(int codigo, Label label)
        {
            int CodContrato = codigo;
            string conn = conexao;
            string stroredProcedureName = "PPSelChamadoContagem";

            try
            {
                using (SqlConnection sqlConn = new SqlConnection(conexao))
                {
                    using (SqlCommand command = new SqlCommand(stroredProcedureName, sqlConn))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@Banco", CodContrato);
                        sqlConn.Open();

                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            int contagemChamados = Convert.ToInt32(result);
                            label.Text = contagemChamados.ToString();
                        }
                        else
                        {
                            label.Text = "Contagem não encontrada";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao obter a contagem de chamados: " + ex.Message);
                label.Text = "Erro ao carregar";
            }
        }


        //ABRIR UC LISTA CHAMADOS
        public void AbrirUcResponderChamados(string codigoBanco)
        {
            ucListaChamados ucResponder = new ucListaChamados();
            ucResponder.CarregarChamados(codigoBanco);

            Control parentContainer = this.Parent;

            if (parentContainer != null)
            {
                parentContainer.Controls.Remove(this);

                ucResponder.Dock = DockStyle.Fill;
                parentContainer.Controls.Add(ucResponder);
                ucResponder.BringToFront();
            }
        }

        // COR E CONTAGEM DOS BOTOES
        private int ObterContagemChamados(int codigoBanco)
        {
            string stroredProcedureName = "PPSelChamadoContagem";
            int contagem = -1; 

            try
            {
                using (SqlConnection sqlConn = new SqlConnection(conexao))
                {
                    using (SqlCommand command = new SqlCommand(stroredProcedureName, sqlConn))
                    {
                        command.CommandType = CommandType.StoredProcedure;
            
                        command.Parameters.AddWithValue("@Banco", codigoBanco);
                        sqlConn.Open();

                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            contagem = Convert.ToInt32(result);
                        }
                    }
                }
            }
            catch (Exception ex)
            {            
                MessageBox.Show($"Erro ao obter a contagem de chamados para o banco {codigoBanco}: {ex.Message}", "Erro de Banco de Dados", MessageBoxButtons.OK, MessageBoxIcon.Error);
                contagem = -1;
            }
            return contagem;
        }

        private void AplicarCorEContagem(Button botao, Label label, int codigoBanco)
        {
            int contagemChamados = ObterContagemChamados(codigoBanco);

            if (contagemChamados >= 0)
            {
                label.Text = contagemChamados.ToString();

                if (contagemChamados == 0)
                {
                    botao.BackColor = System.Drawing.Color.MediumSeaGreen;
                }
                else if (contagemChamados <= 10)
                {
                    botao.BackColor = System.Drawing.Color.Orange;
                }
                else 
                {
                    botao.BackColor = System.Drawing.Color.FromArgb(240, 80, 60);
                }
            }
            else
            {             
                label.Text = "ERRO";
                botao.BackColor = System.Drawing.Color.Gray;
            }
        }





                                                                 //BOTÕES DOS BANCOS

        // APARECIDA DE GOIÂNIA
        private void button1_Click(object sender, EventArgs e)
        {
            Button botaoClicado = (Button)sender;

            if (botaoClicado.Tag != null)
            {
                string codigoBanco = botaoClicado.Tag.ToString();
                AbrirUcResponderChamados(codigoBanco);
            }
        }
        // ARARAQUARA
        private void button2_Click(object sender, EventArgs e)
        {

            Button botaoClicado = (Button)sender;

            if (botaoClicado.Tag != null)
            {
                string codigoBanco = botaoClicado.Tag.ToString();
                AbrirUcResponderChamados(codigoBanco);
            }

        }
        // ARARAS
        private void button3_Click(object sender, EventArgs e)
        {
            Button botaoClicado = (Button)sender;

            if (botaoClicado.Tag != null)
            {
                string codigoBanco = botaoClicado.Tag.ToString();
                AbrirUcResponderChamados(codigoBanco);
            }

        }
        //NOVA ODESSA
        private void button14_Click(object sender, EventArgs e)
        {
            Button botaoClicado = (Button)sender;

            if (botaoClicado.Tag != null)
            {
                string codigoBanco = botaoClicado.Tag.ToString();
                AbrirUcResponderChamados(codigoBanco);
            }

        }
        // PAULINIA
        private void button13_Click(object sender, EventArgs e)
        {
            Button botaoClicado = (Button)sender;

            if (botaoClicado.Tag != null)
            {
                string codigoBanco = botaoClicado.Tag.ToString();
                AbrirUcResponderChamados(codigoBanco);
            }
        }
        //PINDAMONHANGABA
        private void button24_Click(object sender, EventArgs e)
        {
            Button botaoClicado = (Button)sender;

            if (botaoClicado.Tag != null)
            {
                string codigoBanco = botaoClicado.Tag.ToString();
                AbrirUcResponderChamados(codigoBanco);
            }

        }
        //SANTANA DE PARNAIBA
        private void button23_Click(object sender, EventArgs e)
        {
            Button botaoClicado = (Button)sender;

            if (botaoClicado.Tag != null)
            {
                string codigoBanco = botaoClicado.Tag.ToString();
                AbrirUcResponderChamados(codigoBanco);
            }
        }
        // TRES LAGOAS
        private void button30_Click(object sender, EventArgs e)
        {
            Button botaoClicado = (Button)sender;

            if (botaoClicado.Tag != null)
            {
                string codigoBanco = botaoClicado.Tag.ToString();
                AbrirUcResponderChamados(codigoBanco);
            }
        }
        //TANGARÁ DA SERRA 
        private void button19_Click(object sender, EventArgs e)
        {
            Button botaoClicado = (Button)sender;

            if (botaoClicado.Tag != null)
            {
                string codigoBanco = botaoClicado.Tag.ToString();
                AbrirUcResponderChamados(codigoBanco);
            }
        }
        // CAMPO GRANDE - MS
        private void button4_Click(object sender, EventArgs e)
        {
            Button botaoClicado = (Button)sender;

            if (botaoClicado.Tag != null)
            {
                string codigoBanco = botaoClicado.Tag.ToString();
                AbrirUcResponderChamados(codigoBanco);
            }

        }
        // CAPIVARI
        private void button5_Click(object sender, EventArgs e)
        {
            Button botaoClicado = (Button)sender;

            if (botaoClicado.Tag != null)
            {
                string codigoBanco = botaoClicado.Tag.ToString();
                AbrirUcResponderChamados(codigoBanco);
            }
        }
        // COTIA
        private void button6_Click(object sender, EventArgs e)
        {
            Button botaoClicado = (Button)sender;

            if (botaoClicado.Tag != null)
            {
                string codigoBanco = botaoClicado.Tag.ToString();
                AbrirUcResponderChamados(codigoBanco);
            }

        }
        // INDAIATUBA
        private void button12_Click(object sender, EventArgs e)
        {
            Button botaoClicado = (Button)sender;

            if (botaoClicado.Tag != null)
            {
                string codigoBanco = botaoClicado.Tag.ToString();
                AbrirUcResponderChamados(codigoBanco);
            }
        }
        // ITAPEVI
        private void button11_Click(object sender, EventArgs e)
        {
            Button botaoClicado = (Button)sender;

            if (botaoClicado.Tag != null)
            {
                string codigoBanco = botaoClicado.Tag.ToString();
                AbrirUcResponderChamados(codigoBanco);
            }
        }
        //ITAQUAQUECETUBA
        private void button10_Click(object sender, EventArgs e)
        {
            Button botaoClicado = (Button)sender;

            if (botaoClicado.Tag != null)
            {
                string codigoBanco = botaoClicado.Tag.ToString();
                AbrirUcResponderChamados(codigoBanco);
            }
        }
        //JARINU
        private void button9_Click(object sender, EventArgs e)
        {
            Button botaoClicado = (Button)sender;

            if (botaoClicado.Tag != null)
            {
                string codigoBanco = botaoClicado.Tag.ToString();
                AbrirUcResponderChamados(codigoBanco);
            }
        }
        //JUNDIAI
        private void button8_Click(object sender, EventArgs e)
        {
            Button botaoClicado = (Button)sender;

            if (botaoClicado.Tag != null)
            {
                string codigoBanco = botaoClicado.Tag.ToString();
                AbrirUcResponderChamados(codigoBanco);
            }

        }
        //JUNDIAI ARCO
        private void button7_Click(object sender, EventArgs e)
        {
            Button botaoClicado = (Button)sender;

            if (botaoClicado.Tag != null)
            {
                string codigoBanco = botaoClicado.Tag.ToString();
                AbrirUcResponderChamados(codigoBanco);
            }

        }
        //MANAUS
        private void button18_Click(object sender, EventArgs e)
        {
            Button botaoClicado = (Button)sender;

            if (botaoClicado.Tag != null)
            {
                string codigoBanco = botaoClicado.Tag.ToString();
                AbrirUcResponderChamados(codigoBanco);
            }
        }
        //MATO GROSSO GERAL
        private void button17_Click(object sender, EventArgs e)
        {
            Button botaoClicado = (Button)sender;

            if (botaoClicado.Tag != null)
            {
                string codigoBanco = botaoClicado.Tag.ToString();
                AbrirUcResponderChamados(codigoBanco);
            }

        }
        //MATO GROSSO DOURADOS
        private void button16_Click(object sender, EventArgs e)
        {
            Button botaoClicado = (Button)sender;

            if (botaoClicado.Tag != null)
            {
                string codigoBanco = botaoClicado.Tag.ToString();
                AbrirUcResponderChamados(codigoBanco);
            }
        }
        //MAUÁ
        private void button15_Click(object sender, EventArgs e)
        {
            Button botaoClicado = (Button)sender;

            if (botaoClicado.Tag != null)
            {
                string codigoBanco = botaoClicado.Tag.ToString();
                AbrirUcResponderChamados(codigoBanco);
            }
        }
        //SANTO ANDRÉ
        private void button22_Click(object sender, EventArgs e)
        {
            Button botaoClicado = (Button)sender;

            if (botaoClicado.Tag != null)
            {
                string codigoBanco = botaoClicado.Tag.ToString();
                AbrirUcResponderChamados(codigoBanco);
            }
        }
        //SÃO CAETANO DO SUL
        private void button21_Click(object sender, EventArgs e)
        {
            Button botaoClicado = (Button)sender;

            if (botaoClicado.Tag != null)
            {
                string codigoBanco = botaoClicado.Tag.ToString();
                AbrirUcResponderChamados(codigoBanco);
            }
        }
        // SÃO JOSÉ DO RIO PRETO
        private void button20_Click(object sender, EventArgs e)
        {
            Button botaoClicado = (Button)sender;

            if (botaoClicado.Tag != null)
            {
                string codigoBanco = botaoClicado.Tag.ToString();
                AbrirUcResponderChamados(codigoBanco);
            }
        }







        private void groupBox20_Enter(object sender, EventArgs e)
        {

        }
        private void lblQuantTresLagoas_Click(object sender, EventArgs e)
        {

        }
        private void lblQuantItapevi_Click(object sender, EventArgs e)
        {

        }
        private void lblQuantAPD_Click(object sender, EventArgs e)
        {

        }
        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }
        private void ucChamadosAbertos_Load(object sender, EventArgs e)
        {

        }
    }
}

