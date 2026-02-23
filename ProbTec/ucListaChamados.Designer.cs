namespace ProbTec
{
    partial class ucListaChamados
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

        #region Código gerado pelo Designer de Componentes

        /// <summary> 
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dvgChamadosAbertos = new System.Windows.Forms.DataGridView();
            this.iconButton3 = new FontAwesome.Sharp.IconButton();
            ((System.ComponentModel.ISupportInitialize)(this.dvgChamadosAbertos)).BeginInit();
            this.SuspendLayout();
            // 
            // dvgChamadosAbertos
            // 
            this.dvgChamadosAbertos.AllowUserToResizeColumns = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dvgChamadosAbertos.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dvgChamadosAbertos.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dvgChamadosAbertos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dvgChamadosAbertos.Location = new System.Drawing.Point(17, 64);
            this.dvgChamadosAbertos.Name = "dvgChamadosAbertos";
            this.dvgChamadosAbertos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dvgChamadosAbertos.Size = new System.Drawing.Size(971, 660);
            this.dvgChamadosAbertos.TabIndex = 62;
            this.dvgChamadosAbertos.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dvgChamadosAbertos_CellContentClick);
            // 
            // iconButton3
            // 
            this.iconButton3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(44)))), ((int)(((byte)(52)))));
            this.iconButton3.FlatAppearance.BorderSize = 0;
            this.iconButton3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButton3.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.iconButton3.ForeColor = System.Drawing.Color.White;
            this.iconButton3.IconChar = FontAwesome.Sharp.IconChar.ArrowLeft;
            this.iconButton3.IconColor = System.Drawing.Color.White;
            this.iconButton3.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButton3.IconSize = 20;
            this.iconButton3.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iconButton3.Location = new System.Drawing.Point(19, 20);
            this.iconButton3.Name = "iconButton3";
            this.iconButton3.Size = new System.Drawing.Size(96, 30);
            this.iconButton3.TabIndex = 73;
            this.iconButton3.Text = "         Voltar";
            this.iconButton3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iconButton3.UseVisualStyleBackColor = false;
            this.iconButton3.Click += new System.EventHandler(this.iconButton3_Click);
            // 
            // ucListaChamados
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.iconButton3);
            this.Controls.Add(this.dvgChamadosAbertos);
            this.ForeColor = System.Drawing.Color.Black;
            this.Name = "ucListaChamados";
            this.Size = new System.Drawing.Size(1008, 786);
            ((System.ComponentModel.ISupportInitialize)(this.dvgChamadosAbertos)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.DataGridView dvgChamadosAbertos;
        private FontAwesome.Sharp.IconButton iconButton3;
    }
}
