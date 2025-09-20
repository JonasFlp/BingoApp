namespace BingoApp2
{
    partial class FormBingo2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormBingo2));
            this.txtPremio = new System.Windows.Forms.TextBox();
            this.lblPremioAtual = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.txtModoJogo = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtPremio
            // 
            this.txtPremio.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)));
            this.txtPremio.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.txtPremio.Font = new System.Drawing.Font("Georgia", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPremio.Location = new System.Drawing.Point(29, 67);
            this.txtPremio.Multiline = true;
            this.txtPremio.Name = "txtPremio";
            this.txtPremio.Size = new System.Drawing.Size(307, 32);
            this.txtPremio.TabIndex = 1;
            this.txtPremio.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtPremio.TextChanged += new System.EventHandler(this.txtPremio_TextChanged);
            // 
            // lblPremioAtual
            // 
            this.lblPremioAtual.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPremioAtual.Font = new System.Drawing.Font("Georgia", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPremioAtual.Location = new System.Drawing.Point(21, 37);
            this.lblPremioAtual.Name = "lblPremioAtual";
            this.lblPremioAtual.Size = new System.Drawing.Size(325, 27);
            this.lblPremioAtual.TabIndex = 2;
            this.lblPremioAtual.Text = "PRÊMIO DA RODADA";
            this.lblPremioAtual.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // button1
            // 
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)));
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button1.Font = new System.Drawing.Font("Georgia", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(90, 188);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(183, 105);
            this.button1.TabIndex = 3;
            this.button1.Text = "COMEÇAR RODADA";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtModoJogo
            // 
            this.txtModoJogo.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtModoJogo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.txtModoJogo.Font = new System.Drawing.Font("Georgia", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtModoJogo.Location = new System.Drawing.Point(29, 130);
            this.txtModoJogo.Multiline = true;
            this.txtModoJogo.Name = "txtModoJogo";
            this.txtModoJogo.Size = new System.Drawing.Size(307, 32);
            this.txtModoJogo.TabIndex = 5;
            this.txtModoJogo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.Font = new System.Drawing.Font("Georgia", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(42, 100);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(273, 34);
            this.label1.TabIndex = 6;
            this.label1.Text = "MODO DE JOGO";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // panel1
            // 
            this.panel1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.panel1.Controls.Add(this.lblPremioAtual);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.txtModoJogo);
            this.panel1.Controls.Add(this.txtPremio);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(199, 53);
            this.panel1.Name = "panel1";
            this.panel1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.panel1.Size = new System.Drawing.Size(362, 336);
            this.panel1.TabIndex = 7;
            // 
            // FormBingo2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.SteelBlue;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(778, 448);
            this.Controls.Add(this.panel1);
            this.Name = "FormBingo2";
            this.Text = "FormBingo2";
            this.Load += new System.EventHandler(this.FormBingo2_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.TextBox txtPremio;
        private System.Windows.Forms.Label lblPremioAtual;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox txtModoJogo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
    }
}