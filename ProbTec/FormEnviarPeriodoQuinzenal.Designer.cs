namespace ProbTec
{
    partial class FormEnviarPeriodoQuinzenal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label5 = new System.Windows.Forms.Label();
            this.datFlFim = new System.Windows.Forms.DateTimePicker();
            this.datFlInicio = new System.Windows.Forms.DateTimePicker();
            this.btnGravar = new FontAwesome.Sharp.IconButton();
            this.SuspendLayout();
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.SystemColors.Window;
            this.label5.Font = new System.Drawing.Font("Segoe UI Semilight", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Location = new System.Drawing.Point(21, 26);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(61, 17);
            this.label5.TabIndex = 94;
            this.label5.Text = "PERÍODO";
            // 
            // datFlFim
            // 
            this.datFlFim.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.datFlFim.Location = new System.Drawing.Point(192, 50);
            this.datFlFim.Name = "datFlFim";
            this.datFlFim.Size = new System.Drawing.Size(162, 27);
            this.datFlFim.TabIndex = 93;
            // 
            // datFlInicio
            // 
            this.datFlInicio.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.datFlInicio.Location = new System.Drawing.Point(22, 50);
            this.datFlInicio.Name = "datFlInicio";
            this.datFlInicio.Size = new System.Drawing.Size(162, 27);
            this.datFlInicio.TabIndex = 92;
            // 
            // btnGravar
            // 
            this.btnGravar.BackColor = System.Drawing.Color.ForestGreen;
            this.btnGravar.FlatAppearance.BorderSize = 0;
            this.btnGravar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGravar.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGravar.ForeColor = System.Drawing.Color.White;
            this.btnGravar.IconChar = FontAwesome.Sharp.IconChar.FloppyDisk;
            this.btnGravar.IconColor = System.Drawing.Color.White;
            this.btnGravar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnGravar.IconSize = 23;
            this.btnGravar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGravar.Location = new System.Drawing.Point(129, 98);
            this.btnGravar.Name = "btnGravar";
            this.btnGravar.Size = new System.Drawing.Size(114, 31);
            this.btnGravar.TabIndex = 96;
            this.btnGravar.Text = "          Gravar";
            this.btnGravar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGravar.UseVisualStyleBackColor = false;
            this.btnGravar.Click += new System.EventHandler(this.btnGravar_Click);
            // 
            // FormEnviarPeriodoQuinzenal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(375, 154);
            this.Controls.Add(this.btnGravar);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.datFlFim);
            this.Controls.Add(this.datFlInicio);
            this.Name = "FormEnviarPeriodoQuinzenal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormEnviarPeriodoQuinzenal";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private FontAwesome.Sharp.IconButton btnGravar;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker datFlFim;
        private System.Windows.Forms.DateTimePicker datFlInicio;
    }
}