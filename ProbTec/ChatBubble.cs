using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProbTec
{
    public partial class ChatBubble : UserControl
    {
        private string _mensagem;
        private DateTime _dataHora;
        private bool _enviadaPorMim;
        [DllImport("gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(
        int nLeftRect, int nTopRect, int nRightRect, int nBottomRect,
        int nWidthEllipse, int nHeightEllipse);
        private int _radius = 10;
        private string _usuario;
        private Color CorMinha = Color.FromArgb(220, 248, 198); 
        private Color CorOutro = Color.White;
        private Image _imagemAnexo;

        public ChatBubble()
        {
            InitializeComponent();
            this.BackColor = Color.Transparent;
            this.Margin = new Padding(5, 3, 5, 3);
            this.AutoSize = true;
            this.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        }


        public string Usuario
        {
            get => _usuario;
            set
            {
                _usuario = value;
                lblUsuario.Text = value;
                lblUsuario.Visible = !string.IsNullOrEmpty(value);
            }
        }
        public DateTime DataHora
        {
            get => _dataHora;
            set
            {
                _dataHora = value;
                lblDataHora.Text = value.ToString("dd/MM/yyyy HH:mm"); 
            }
        }
        public bool EnviadaPorMim
        {
            get => _enviadaPorMim;
            set
            {
                _enviadaPorMim = value;

                Color corFundo = value ? CorMinha : CorOutro;
                pnlFundo.BackColor = corFundo;
                txtMensagem.BackColor = corFundo; 
                AtualizarLayout();
            }
        }
        private void AplicarBordasArredondadas()
        {
            IntPtr hrgn = CreateRoundRectRgn(
                0, 0, pnlFundo.Width, pnlFundo.Height,
                _radius, _radius);

            pnlFundo.Region = Region.FromHrgn(hrgn);
        }
        private void pnlFundo_Paint(object sender, PaintEventArgs e)
        {

        }



        public string Mensagem
        {
            get => _mensagem;
            set
            {
                _mensagem = value;
                txtMensagem.Text = value;
                this.Visible = !string.IsNullOrWhiteSpace(value);

                var textoSize = TextRenderer.MeasureText(
                    value,
                    txtMensagem.Font,
                    new Size(300, int.MaxValue),
                    TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl
                );

                txtMensagem.Height = textoSize.Height + 5;
                pnlFundo.Height = txtMensagem.Top + txtMensagem.Height + 10;

                AtualizarLayout();
                AplicarBordasArredondadas();
            }
        }


        //AJUSTA O LAYOUT DO BUBBLE, MAIS PARA DIREITA OU ESQUERDA
        private void AtualizarLayout()
        {
            int margemDireitaDesejada = 55; 
            int margemEsquerdaPadrao = 30;
            int margemSuperior = 15;
            int paddingInterno = 10;

            if (_enviadaPorMim)
            {
                this.Anchor = AnchorStyles.Top | AnchorStyles.Right;              
                pnlFundo.Left = this.Width - pnlFundo.Width - margemDireitaDesejada;
            }
            else
            {
                this.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                pnlFundo.Left = margemEsquerdaPadrao;
            }
        
            lblUsuario.Top = margemSuperior;
            lblDataHora.Top = margemSuperior;
            lblUsuario.Left = pnlFundo.Left;
            lblDataHora.Left = pnlFundo.Right - lblDataHora.Width;
            pnlFundo.Top = lblUsuario.Bottom + 5;    
            txtMensagem.Top = paddingInterno;
            txtMensagem.Left = paddingInterno;
            txtMensagem.Width = pnlFundo.Width - (paddingInterno * 2);

            if (pbAnexo.Visible)
            {
                int larguraNecessaria = pbAnexo.Width + (paddingInterno * 2);

                if (pnlFundo.Width < larguraNecessaria)
                    pnlFundo.Width = larguraNecessaria;
                else
                {
                    pbAnexo.Top = paddingInterno;
                    txtMensagem.Height = 0;
                }

                pbAnexo.Left = paddingInterno;
                pnlFundo.Height = pbAnexo.Bottom + paddingInterno;
            }
            else
            {
                pnlFundo.Height = txtMensagem.Bottom + paddingInterno;
            }

            this.Height = pnlFundo.Bottom + 5;
            AplicarBordasArredondadas();
        }

        public Image ImagemAnexo
        {
            get => _imagemAnexo;
            set
            {
                _imagemAnexo = value;
                pbAnexo.Image = value;
                pbAnexo.Visible = (value != null);

                if (value != null)
                {
                    RedimensionarPictureBox(value);
                }

                AtualizarLayout();
            }
        }

        private void RedimensionarPictureBox(Image img)
        {
            int larguraMaxima = 250;
            int alturaMaxima = 300;
            float proporcao = (float)img.Width / img.Height;
            int novaLargura = img.Width;
            int novaAltura = img.Height;

            if (img.Width > larguraMaxima)
            {
                novaLargura = larguraMaxima;
                novaAltura = (int)(larguraMaxima / proporcao);
            }

            if (novaAltura > alturaMaxima)
            {
                novaAltura = alturaMaxima;
                novaLargura = (int)(alturaMaxima * proporcao);
            }

            pbAnexo.Size = new Size(novaLargura, novaAltura);
            pbAnexo.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void pbAnexo_Click(object sender, EventArgs e)
        {
            if (this.ImagemAnexo != null)
            {
                using (var viewer = new FormVisualizarImagem(this.ImagemAnexo))
                {
                    viewer.ShowDialog();
                }
            }
        }
    }
}
