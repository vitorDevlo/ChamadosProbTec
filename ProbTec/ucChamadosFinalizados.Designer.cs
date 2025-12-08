namespace ProbTec
{
    partial class ucChamadosFinalizados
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this.gpDado = new System.Windows.Forms.GroupBox();
            this.cmbOcorrencia = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.datFechamento = new System.Windows.Forms.DateTimePicker();
            this.datAbertura = new System.Windows.Forms.DateTimePicker();
            this.cmbContratos = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbEquipamentos = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dvgChamadosFinalizados = new System.Windows.Forms.DataGridView();
            this.iconButton2 = new FontAwesome.Sharp.IconButton();
            this.txtId = new System.Windows.Forms.TextBox();
            this.gpDado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dvgChamadosFinalizados)).BeginInit();
            this.SuspendLayout();
            // 
            // gpDado
            // 
            this.gpDado.BackColor = System.Drawing.Color.Transparent;
            this.gpDado.Controls.Add(this.txtId);
            this.gpDado.Controls.Add(this.cmbOcorrencia);
            this.gpDado.Controls.Add(this.label5);
            this.gpDado.Controls.Add(this.label4);
            this.gpDado.Controls.Add(this.datFechamento);
            this.gpDado.Controls.Add(this.datAbertura);
            this.gpDado.Controls.Add(this.cmbContratos);
            this.gpDado.Controls.Add(this.label3);
            this.gpDado.Controls.Add(this.cmbEquipamentos);
            this.gpDado.Controls.Add(this.label2);
            this.gpDado.Controls.Add(this.label1);
            this.gpDado.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gpDado.Location = new System.Drawing.Point(85, 5);
            this.gpDado.Name = "gpDado";
            this.gpDado.Size = new System.Drawing.Size(830, 141);
            this.gpDado.TabIndex = 68;
            this.gpDado.TabStop = false;
            // 
            // cmbOcorrencia
            // 
            this.cmbOcorrencia.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbOcorrencia.FormattingEnabled = true;
            this.cmbOcorrencia.Location = new System.Drawing.Point(12, 98);
            this.cmbOcorrencia.Name = "cmbOcorrencia";
            this.cmbOcorrencia.Size = new System.Drawing.Size(459, 26);
            this.cmbOcorrencia.TabIndex = 82;
            this.cmbOcorrencia.SelectedIndexChanged += new System.EventHandler(this.cmbOcorrencia_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.SystemColors.Window;
            this.label5.Font = new System.Drawing.Font("Segoe UI Semilight", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Location = new System.Drawing.Point(9, 77);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(85, 17);
            this.label5.TabIndex = 83;
            this.label5.Text = "OCORRÊNCIA";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.SystemColors.Window;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semilight", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(527, 20);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(95, 17);
            this.label4.TabIndex = 81;
            this.label4.Text = "DATA PERÍODO";
            // 
            // datFechamento
            // 
            this.datFechamento.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.datFechamento.Location = new System.Drawing.Point(676, 41);
            this.datFechamento.Name = "datFechamento";
            this.datFechamento.Size = new System.Drawing.Size(142, 27);
            this.datFechamento.TabIndex = 80;
            this.datFechamento.ValueChanged += new System.EventHandler(this.datFechamento_ValueChanged);
            // 
            // datAbertura
            // 
            this.datAbertura.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.datAbertura.Location = new System.Drawing.Point(529, 41);
            this.datAbertura.Name = "datAbertura";
            this.datAbertura.Size = new System.Drawing.Size(138, 27);
            this.datAbertura.TabIndex = 79;
            this.datAbertura.ValueChanged += new System.EventHandler(this.datAbertura_ValueChanged);
            // 
            // cmbContratos
            // 
            this.cmbContratos.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbContratos.FormattingEnabled = true;
            this.cmbContratos.Location = new System.Drawing.Point(84, 42);
            this.cmbContratos.Name = "cmbContratos";
            this.cmbContratos.Size = new System.Drawing.Size(214, 26);
            this.cmbContratos.TabIndex = 78;
            this.cmbContratos.SelectedIndexChanged += new System.EventHandler(this.cmbContratos_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.SystemColors.Window;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semilight", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(11, 21);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(20, 17);
            this.label3.TabIndex = 77;
            this.label3.Text = "ID";
            // 
            // cmbEquipamentos
            // 
            this.cmbEquipamentos.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbEquipamentos.FormattingEnabled = true;
            this.cmbEquipamentos.Location = new System.Drawing.Point(306, 42);
            this.cmbEquipamentos.Name = "cmbEquipamentos";
            this.cmbEquipamentos.Size = new System.Drawing.Size(214, 26);
            this.cmbEquipamentos.TabIndex = 76;
            this.cmbEquipamentos.SelectedIndexChanged += new System.EventHandler(this.cmbEquipamentos_SelectedIndexChanged_1);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.SystemColors.Window;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semilight", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(82, 21);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(72, 17);
            this.label2.TabIndex = 75;
            this.label2.Text = "CONTRATO";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.Window;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semilight", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(304, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(94, 17);
            this.label1.TabIndex = 31;
            this.label1.Text = "EQUIPAMENTO";
            // 
            // dvgChamadosFinalizados
            // 
            this.dvgChamadosFinalizados.AllowUserToResizeColumns = false;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dvgChamadosFinalizados.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
            this.dvgChamadosFinalizados.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dvgChamadosFinalizados.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dvgChamadosFinalizados.Location = new System.Drawing.Point(17, 203);
            this.dvgChamadosFinalizados.Name = "dvgChamadosFinalizados";
            this.dvgChamadosFinalizados.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dvgChamadosFinalizados.Size = new System.Drawing.Size(971, 473);
            this.dvgChamadosFinalizados.TabIndex = 73;
            this.dvgChamadosFinalizados.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dvgChamadosFinalizados_CellContentClick);
            // 
            // iconButton2
            // 
            this.iconButton2.BackColor = System.Drawing.Color.ForestGreen;
            this.iconButton2.FlatAppearance.BorderSize = 0;
            this.iconButton2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButton2.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.iconButton2.ForeColor = System.Drawing.Color.White;
            this.iconButton2.IconChar = FontAwesome.Sharp.IconChar.Share;
            this.iconButton2.IconColor = System.Drawing.Color.White;
            this.iconButton2.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButton2.IconSize = 20;
            this.iconButton2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iconButton2.Location = new System.Drawing.Point(468, 158);
            this.iconButton2.Name = "iconButton2";
            this.iconButton2.Size = new System.Drawing.Size(101, 31);
            this.iconButton2.TabIndex = 74;
            this.iconButton2.Text = "         Filtrar";
            this.iconButton2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iconButton2.UseVisualStyleBackColor = false;
            this.iconButton2.Click += new System.EventHandler(this.iconButton2_Click);
            // 
            // txtId
            // 
            this.txtId.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtId.Location = new System.Drawing.Point(12, 43);
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(62, 25);
            this.txtId.TabIndex = 84;
            this.txtId.TextChanged += new System.EventHandler(this.txtId_TextChanged);
            // 
            // ucChamadosFinalizados
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.iconButton2);
            this.Controls.Add(this.dvgChamadosFinalizados);
            this.Controls.Add(this.gpDado);
            this.Name = "ucChamadosFinalizados";
            this.Size = new System.Drawing.Size(1008, 749);
            this.gpDado.ResumeLayout(false);
            this.gpDado.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dvgChamadosFinalizados)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.GroupBox gpDado;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dvgChamadosFinalizados;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbEquipamentos;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbContratos;
        private FontAwesome.Sharp.IconButton iconButton2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker datFechamento;
        private System.Windows.Forms.DateTimePicker datAbertura;
        private System.Windows.Forms.ComboBox cmbOcorrencia;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtId;
    }
}
