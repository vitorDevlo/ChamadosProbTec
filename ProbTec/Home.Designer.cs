namespace ProbTec
{
    partial class Home
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Home));
            this.panel1 = new System.Windows.Forms.Panel();
            this.button5 = new System.Windows.Forms.Button();
            this.btnHome = new System.Windows.Forms.Button();
            this.panelConteudoChamados = new System.Windows.Forms.Panel();
            this.btnCadastro = new FontAwesome.Sharp.IconButton();
            this.btnQuinzenal = new FontAwesome.Sharp.IconButton();
            this.btnChamadosFinalizados = new FontAwesome.Sharp.IconButton();
            this.btnChamadosAbertos = new FontAwesome.Sharp.IconButton();
            this.btnGerenciarChamados = new FontAwesome.Sharp.IconButton();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.panel1.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(44)))), ((int)(((byte)(52)))));
            this.panel1.Controls.Add(this.button5);
            this.panel1.Controls.Add(this.btnHome);
            this.panel1.Cursor = System.Windows.Forms.Cursors.Default;
            this.panel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(249, 150);
            this.panel1.TabIndex = 14;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // button5
            // 
            this.button5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(128)))), ((int)(((byte)(180)))));
            this.button5.FlatAppearance.BorderSize = 0;
            this.button5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button5.Font = new System.Drawing.Font("Segoe UI Semilight", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button5.ForeColor = System.Drawing.Color.Transparent;
            this.button5.Location = new System.Drawing.Point(0, 953);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(257, 63);
            this.button5.TabIndex = 14;
            this.button5.Text = "Sair";
            this.button5.UseVisualStyleBackColor = false;
            // 
            // btnHome
            // 
            this.btnHome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(44)))), ((int)(((byte)(52)))));
            this.btnHome.BackgroundImage = global::ProbTec.Properties.Resources.logon24;
            this.btnHome.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnHome.FlatAppearance.BorderSize = 0;
            this.btnHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHome.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold);
            this.btnHome.ForeColor = System.Drawing.Color.White;
            this.btnHome.Location = new System.Drawing.Point(56, 10);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(138, 126);
            this.btnHome.TabIndex = 67;
            this.btnHome.UseVisualStyleBackColor = false;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // panelConteudoChamados
            // 
            this.panelConteudoChamados.BackColor = System.Drawing.Color.White;
            this.panelConteudoChamados.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.panelConteudoChamados.Cursor = System.Windows.Forms.Cursors.Default;
            this.panelConteudoChamados.Location = new System.Drawing.Point(261, 12);
            this.panelConteudoChamados.Name = "panelConteudoChamados";
            this.panelConteudoChamados.Size = new System.Drawing.Size(1004, 742);
            this.panelConteudoChamados.TabIndex = 17;
            this.panelConteudoChamados.Paint += new System.Windows.Forms.PaintEventHandler(this.panelConteudoChamados_Paint);
            // 
            // btnCadastro
            // 
            this.btnCadastro.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnCadastro.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(44)))), ((int)(((byte)(52)))));
            this.btnCadastro.FlatAppearance.BorderSize = 0;
            this.btnCadastro.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCadastro.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCadastro.ForeColor = System.Drawing.Color.White;
            this.btnCadastro.IconChar = FontAwesome.Sharp.IconChar.UserPlus;
            this.btnCadastro.IconColor = System.Drawing.Color.White;
            this.btnCadastro.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnCadastro.IconSize = 24;
            this.btnCadastro.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCadastro.Location = new System.Drawing.Point(6, 179);
            this.btnCadastro.Name = "btnCadastro";
            this.btnCadastro.Size = new System.Drawing.Size(236, 38);
            this.btnCadastro.TabIndex = 70;
            this.btnCadastro.Text = "          Cadastro";
            this.btnCadastro.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCadastro.UseVisualStyleBackColor = false;
            this.btnCadastro.Click += new System.EventHandler(this.iconButton6_Click);
            // 
            // btnQuinzenal
            // 
            this.btnQuinzenal.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnQuinzenal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(44)))), ((int)(((byte)(52)))));
            this.btnQuinzenal.FlatAppearance.BorderSize = 0;
            this.btnQuinzenal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuinzenal.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuinzenal.ForeColor = System.Drawing.Color.White;
            this.btnQuinzenal.IconChar = FontAwesome.Sharp.IconChar.CalendarPlus;
            this.btnQuinzenal.IconColor = System.Drawing.Color.White;
            this.btnQuinzenal.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnQuinzenal.IconSize = 24;
            this.btnQuinzenal.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQuinzenal.Location = new System.Drawing.Point(6, 135);
            this.btnQuinzenal.Name = "btnQuinzenal";
            this.btnQuinzenal.Size = new System.Drawing.Size(236, 38);
            this.btnQuinzenal.TabIndex = 71;
            this.btnQuinzenal.Text = "          Quinzenal";
            this.btnQuinzenal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQuinzenal.UseVisualStyleBackColor = false;
            this.btnQuinzenal.Click += new System.EventHandler(this.btnQuinzenal_Click);
            // 
            // btnChamadosFinalizados
            // 
            this.btnChamadosFinalizados.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnChamadosFinalizados.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(44)))), ((int)(((byte)(52)))));
            this.btnChamadosFinalizados.FlatAppearance.BorderSize = 0;
            this.btnChamadosFinalizados.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChamadosFinalizados.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChamadosFinalizados.ForeColor = System.Drawing.Color.White;
            this.btnChamadosFinalizados.IconChar = FontAwesome.Sharp.IconChar.EyeSlash;
            this.btnChamadosFinalizados.IconColor = System.Drawing.Color.White;
            this.btnChamadosFinalizados.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnChamadosFinalizados.IconSize = 24;
            this.btnChamadosFinalizados.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnChamadosFinalizados.Location = new System.Drawing.Point(5, 91);
            this.btnChamadosFinalizados.Name = "btnChamadosFinalizados";
            this.btnChamadosFinalizados.Size = new System.Drawing.Size(238, 38);
            this.btnChamadosFinalizados.TabIndex = 68;
            this.btnChamadosFinalizados.Text = "          Chamados finalizados";
            this.btnChamadosFinalizados.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnChamadosFinalizados.UseVisualStyleBackColor = false;
            this.btnChamadosFinalizados.Click += new System.EventHandler(this.iconButton3_Click);
            // 
            // btnChamadosAbertos
            // 
            this.btnChamadosAbertos.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnChamadosAbertos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(44)))), ((int)(((byte)(52)))));
            this.btnChamadosAbertos.FlatAppearance.BorderSize = 0;
            this.btnChamadosAbertos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChamadosAbertos.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChamadosAbertos.ForeColor = System.Drawing.Color.White;
            this.btnChamadosAbertos.IconChar = FontAwesome.Sharp.IconChar.Eye;
            this.btnChamadosAbertos.IconColor = System.Drawing.Color.White;
            this.btnChamadosAbertos.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnChamadosAbertos.IconSize = 24;
            this.btnChamadosAbertos.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnChamadosAbertos.Location = new System.Drawing.Point(4, 47);
            this.btnChamadosAbertos.Name = "btnChamadosAbertos";
            this.btnChamadosAbertos.Size = new System.Drawing.Size(240, 38);
            this.btnChamadosAbertos.TabIndex = 29;
            this.btnChamadosAbertos.Text = "          Chamados abertos";
            this.btnChamadosAbertos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnChamadosAbertos.UseVisualStyleBackColor = false;
            this.btnChamadosAbertos.Click += new System.EventHandler(this.iconButton1_Click);
            // 
            // btnGerenciarChamados
            // 
            this.btnGerenciarChamados.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnGerenciarChamados.BackColor = System.Drawing.Color.Crimson;
            this.btnGerenciarChamados.FlatAppearance.BorderSize = 0;
            this.btnGerenciarChamados.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGerenciarChamados.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGerenciarChamados.ForeColor = System.Drawing.Color.White;
            this.btnGerenciarChamados.IconChar = FontAwesome.Sharp.IconChar.CaretDown;
            this.btnGerenciarChamados.IconColor = System.Drawing.Color.White;
            this.btnGerenciarChamados.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnGerenciarChamados.IconSize = 21;
            this.btnGerenciarChamados.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGerenciarChamados.Location = new System.Drawing.Point(3, 3);
            this.btnGerenciarChamados.Name = "btnGerenciarChamados";
            this.btnGerenciarChamados.Size = new System.Drawing.Size(243, 38);
            this.btnGerenciarChamados.TabIndex = 30;
            this.btnGerenciarChamados.Text = "          Gerenciar chamados";
            this.btnGerenciarChamados.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGerenciarChamados.UseVisualStyleBackColor = false;
            this.btnGerenciarChamados.Click += new System.EventHandler(this.iconButton2_Click);
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.flowLayoutPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(44)))), ((int)(((byte)(52)))));
            this.flowLayoutPanel1.Controls.Add(this.btnGerenciarChamados);
            this.flowLayoutPanel1.Controls.Add(this.btnChamadosAbertos);
            this.flowLayoutPanel1.Controls.Add(this.btnChamadosFinalizados);
            this.flowLayoutPanel1.Controls.Add(this.btnQuinzenal);
            this.flowLayoutPanel1.Controls.Add(this.btnCadastro);
            this.flowLayoutPanel1.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 149);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(249, 795);
            this.flowLayoutPanel1.TabIndex = 18;
            this.flowLayoutPanel1.WrapContents = false;
            this.flowLayoutPanel1.Paint += new System.Windows.Forms.PaintEventHandler(this.flowLayoutPanel1_Paint);
            // 
            // Home
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1277, 769);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.panelConteudoChamados);
            this.Controls.Add(this.panel1);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Home";
            this.Text = "Problemas Técnicos";
            this.Load += new System.EventHandler(this.Home_Load);
            this.panel1.ResumeLayout(false);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Panel panelConteudoChamados;
        private System.Windows.Forms.Button btnHome;
        private FontAwesome.Sharp.IconButton btnCadastro;
        private FontAwesome.Sharp.IconButton btnQuinzenal;
        private FontAwesome.Sharp.IconButton btnChamadosFinalizados;
        private FontAwesome.Sharp.IconButton btnChamadosAbertos;
        private FontAwesome.Sharp.IconButton btnGerenciarChamados;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
    }
}

