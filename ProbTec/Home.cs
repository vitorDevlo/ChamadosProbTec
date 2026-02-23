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

    public partial class Home : Form
    {

        string conexao = ConfigurationManager.ConnectionStrings["bd_Db00001"].ConnectionString;
        private Dictionary<int, UserControl> _userControlMap;
        private ucTelaInicial ucTelaInicial;
        private ucGerenciarChamados ucGerenciarChamados;
        private ucChamadosAbertos ucChamadosAbertos;
        private ucChamadosFinalizados ucChamadosFinalizados;
        private ucAlertas ucAlertas;
        private ucCadastro ucCadastro;
        private ucListaChamados ucListaChamados;
        private ucResponderChamados ucResponderChamados;
        private ucVisualizarFinalizados ucVisualizarFinalizados;
        private ucQuinzenal ucQuinzenal;
        private List<int> _permissoesUsuario;
      
        public Home()
        {

            InitializeComponent();

            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MaximizeBox = false;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            ucTelaInicial = new ucTelaInicial();
            ucGerenciarChamados = new ucGerenciarChamados();
            ucChamadosAbertos = new ucChamadosAbertos();
            ucChamadosFinalizados = new ucChamadosFinalizados();
            ucAlertas = new ucAlertas();
            ucCadastro = new ucCadastro();
            ucListaChamados = new ucListaChamados();
            ucQuinzenal = new ucQuinzenal();
            ucResponderChamados = new ucResponderChamados(0);
            ucVisualizarFinalizados = new ucVisualizarFinalizados(0);

            panelConteudoChamados.Controls.Add(ucTelaInicial);
            panelConteudoChamados.Controls.Add(ucGerenciarChamados);
            panelConteudoChamados.Controls.Add(ucChamadosAbertos);
            panelConteudoChamados.Controls.Add(ucChamadosFinalizados);
            panelConteudoChamados.Controls.Add(ucAlertas);
            panelConteudoChamados.Controls.Add(ucCadastro);
            panelConteudoChamados.Controls.Add(ucListaChamados);
            panelConteudoChamados.Controls.Add(ucResponderChamados);
            panelConteudoChamados.Controls.Add(ucVisualizarFinalizados);
            panelConteudoChamados.Controls.Add(ucQuinzenal);
            foreach (var control in panelConteudoChamados.Controls.OfType<UserControl>())
            {
                control.Dock = DockStyle.Fill;
                control.Visible = false;
            }

            _userControlMap = new Dictionary<int, UserControl>
            {
                { 1, ucTelaInicial },
                { 2, ucGerenciarChamados },
                { 3, ucChamadosAbertos },
                { 4, ucChamadosFinalizados },
                { 5, ucListaChamados },         
                { 6, ucResponderChamados },      
                { 7, ucVisualizarFinalizados },
                { 8, ucAlertas },
                { 9, ucCadastro   },
                { 10, ucQuinzenal }
            };

            foreach (var uc in _userControlMap.Values)
            {
                uc.Visible = false;
            }
        }


        private void Home_Load(object sender, EventArgs e)
        {
           
        }


        public interface IResettable
        {
            void ResetState();
        }

        public void IrParaListaChamados(string codigoBanco)
        {
            ucListaChamados.CarregarChamados(codigoBanco);
            MostrarUC(5);
        }

        public void IrParaResponderChamado(int idChamado)
        {
            var telaResposta = new ucResponderChamados(idChamado);
            telaResposta.Dock = DockStyle.Fill;
            telaResposta.CarregarDadosChamado(idChamado);
            panelConteudoChamados.Controls.Add(telaResposta);
            telaResposta.BringToFront();
            telaResposta.Visible = true;
            telaResposta.OnVoltar += (s, args) => {
                panelConteudoChamados.Controls.Remove(telaResposta);
                telaResposta.Dispose(); 
                MostrarUC(5);         
            };
        }


        public void MostrarUC(int idPermissao)
        {
            if (_userControlMap.ContainsKey(idPermissao))
            {
                UserControl ucSelecionado = _userControlMap[idPermissao];
                if (idPermissao == 3)
                {
              
                    var responderNaLista = ucListaChamados.Controls.OfType<ucResponderChamados>().ToList();
                    responderNaLista.ForEach(c => ucListaChamados.Controls.Remove(c));
                }

                foreach (var uc in _userControlMap.Values)
                {
                    uc.Visible = false;
                }

            

                if (ucSelecionado is IResettable resettableControl)
                {
                    resettableControl.ResetState();
                }

                ucSelecionado.Visible = true;
                ucSelecionado.BringToFront();
                ucSelecionado.Focus();

                panelConteudoChamados.Refresh();
            }
            else
            {
                MessageBox.Show("Módulo não configurado (ID " + idPermissao + ").", "Erro Interno");
            }          
        }




        // APLICAR PERMISSÕES
        public void AplicarPermissoes(List<int> permissoes)
        {
            _permissoesUsuario = permissoes ?? new List<int>();

            foreach (var uc in _userControlMap.Values)
            {
                uc.Visible = false;
            }
            foreach (int idApp in permissoes)
            {
                if (_userControlMap.ContainsKey(idApp))
                {
                    _userControlMap[idApp].Visible = true;
                }
            }
            if (permissoes.Any())
            {
                MostrarUC(_permissoesUsuario.First());
            }
            AplicarFiltroNosBotoes();
        }

        // FILTRO NOS BOTÕES
        private void AplicarFiltroNosBotoes()
        {
            var mapaBotoes = new Dictionary<Button, int>
            {
                { btnGerenciarChamados, 2 },
                { btnChamadosAbertos, 3 },
                { btnChamadosFinalizados, 4 },
                { btnCadastro, 9 },
                { btnQuinzenal, 10 }
            };

            List<Button> ordemVisual = new List<Button>
            {
             btnGerenciarChamados,
             btnChamadosAbertos,
             btnChamadosFinalizados,
             btnQuinzenal,  
             btnCadastro
            };
     
            foreach (var item in mapaBotoes)
            {
                Button botao = item.Key;
                int idNecessario = item.Value;

                bool temPermissao = _permissoesUsuario != null && _permissoesUsuario.Contains(idNecessario);

                botao.Visible = temPermissao;
                botao.Enabled = temPermissao;
            }

    
            const int Y_INICIAL = 165;    
            const int ESPACAMENTO = 70;     
            const int X_FIXO = 18;          

            int proximaPosicaoY = Y_INICIAL;

            panel1.SuspendLayout();

            foreach (Button botao in ordemVisual)
            {
                if (botao.Visible)
                {

                    botao.Dock = DockStyle.None;
                    botao.Anchor = AnchorStyles.Top;                 
                    int xCentralizado = (panel1.ClientRectangle.Width - botao.Width) / 2;
                    botao.Location = new Point(xCentralizado, proximaPosicaoY);
                    botao.BringToFront();
                    proximaPosicaoY += ESPACAMENTO;
                }
            }

            panel1.ResumeLayout();
        }


        //Botão tela inicial 
        private void btnHome_Click(object sender, EventArgs e)
        {
            MostrarUC(1);
        }
        //Botão Gerenciar Chamados
        private void iconButton2_Click(object sender, EventArgs e)
        {
            MostrarUC(2);
        }
        //Botão Chamados Abertos
        private void iconButton1_Click(object sender, EventArgs e)
        {
            MostrarUC(3);
        }
        //Botão Chamados Finalizados
        private void iconButton3_Click(object sender, EventArgs e)
        {
            MostrarUC(4);
        }
        //Botão Cadastro
        private void iconButton6_Click(object sender, EventArgs e)
        {
            MostrarUC(9);
        }
        private void btnQuinzenal_Click(object sender, EventArgs e)
        {
            MostrarUC(10);
        }

        private void panelConteudoChamados_Paint(object sender, PaintEventArgs e)
        {

        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

