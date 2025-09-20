namespace BingoApp2
{
    partial class FormBingo3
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormBingo3));
            this.labelPremio = new System.Windows.Forms.Label();
            this.labelModoJogo = new System.Windows.Forms.Label();
            this.btnSortear = new System.Windows.Forms.Button();
            this.btnConferir = new System.Windows.Forms.Button();
            this.btnBingo = new System.Windows.Forms.Button();
            this.lblNumeroAtual = new System.Windows.Forms.Label();
            this.lblNumeroAnterior = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // labelPremio
            // 
            this.labelPremio.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelPremio.BackColor = System.Drawing.Color.SteelBlue;
            this.labelPremio.Font = new System.Drawing.Font("Georgia", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPremio.Location = new System.Drawing.Point(109, 34);
            this.labelPremio.Name = "labelPremio";
            this.labelPremio.Size = new System.Drawing.Size(1124, 36);
            this.labelPremio.TabIndex = 0;
            this.labelPremio.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelPremio.Click += new System.EventHandler(this.labelPremio_Click);
            // 
            // labelModoJogo
            // 
            this.labelModoJogo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelModoJogo.BackColor = System.Drawing.Color.SteelBlue;
            this.labelModoJogo.Font = new System.Drawing.Font("Georgia", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelModoJogo.Location = new System.Drawing.Point(109, 97);
            this.labelModoJogo.Name = "labelModoJogo";
            this.labelModoJogo.Size = new System.Drawing.Size(1124, 34);
            this.labelModoJogo.TabIndex = 1;
            this.labelModoJogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelModoJogo.Click += new System.EventHandler(this.labelModoJogo_Click);
            // 
            // btnSortear
            // 
            this.btnSortear.BackColor = System.Drawing.Color.Lime;
            this.btnSortear.Font = new System.Drawing.Font("Georgia", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSortear.Location = new System.Drawing.Point(3, 275);
            this.btnSortear.Name = "btnSortear";
            this.btnSortear.Size = new System.Drawing.Size(156, 66);
            this.btnSortear.TabIndex = 3;
            this.btnSortear.Text = "SORTEAR";
            this.btnSortear.UseVisualStyleBackColor = false;
            this.btnSortear.Click += new System.EventHandler(this.btnSortear_Click);
            // 
            // btnConferir
            // 
            this.btnConferir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnConferir.BackColor = System.Drawing.Color.Yellow;
            this.btnConferir.Font = new System.Drawing.Font("Georgia", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConferir.Location = new System.Drawing.Point(978, 275);
            this.btnConferir.Name = "btnConferir";
            this.btnConferir.Size = new System.Drawing.Size(137, 68);
            this.btnConferir.TabIndex = 4;
            this.btnConferir.Text = "CONFERIR";
            this.btnConferir.UseVisualStyleBackColor = false;
            this.btnConferir.Click += new System.EventHandler(this.btnConferir_Click);
            // 
            // btnBingo
            // 
            this.btnBingo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBingo.BackColor = System.Drawing.Color.Red;
            this.btnBingo.Font = new System.Drawing.Font("Georgia", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBingo.Location = new System.Drawing.Point(1121, 275);
            this.btnBingo.Name = "btnBingo";
            this.btnBingo.Size = new System.Drawing.Size(133, 68);
            this.btnBingo.TabIndex = 5;
            this.btnBingo.Text = "BINGO!!";
            this.btnBingo.UseVisualStyleBackColor = false;
            this.btnBingo.Click += new System.EventHandler(this.btnBingo_Click);
            // 
            // lblNumeroAtual
            // 
            this.lblNumeroAtual.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblNumeroAtual.BackColor = System.Drawing.Color.SteelBlue;
            this.lblNumeroAtual.Font = new System.Drawing.Font("Georgia", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumeroAtual.Location = new System.Drawing.Point(547, 190);
            this.lblNumeroAtual.Name = "lblNumeroAtual";
            this.lblNumeroAtual.Size = new System.Drawing.Size(126, 106);
            this.lblNumeroAtual.TabIndex = 6;
            this.lblNumeroAtual.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblNumeroAnterior
            // 
            this.lblNumeroAnterior.BackColor = System.Drawing.Color.SteelBlue;
            this.lblNumeroAnterior.Font = new System.Drawing.Font("Georgia", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumeroAnterior.Location = new System.Drawing.Point(3, 34);
            this.lblNumeroAnterior.Name = "lblNumeroAnterior";
            this.lblNumeroAnterior.Size = new System.Drawing.Size(104, 97);
            this.lblNumeroAnterior.TabIndex = 7;
            this.lblNumeroAnterior.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblNumeroAnterior.Click += new System.EventHandler(this.lblNumeroAnterior_Click);
            // 
            // panel1
            // 
            this.panel1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel1.BackgroundImage")));
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.lblNumeroAnterior);
            this.panel1.Controls.Add(this.labelPremio);
            this.panel1.Controls.Add(this.lblNumeroAtual);
            this.panel1.Controls.Add(this.labelModoJogo);
            this.panel1.Controls.Add(this.btnSortear);
            this.panel1.Controls.Add(this.btnBingo);
            this.panel1.Controls.Add(this.btnConferir);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1266, 345);
            this.panel1.TabIndex = 8;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Georgia", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(3, 140);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(104, 34);
            this.label2.TabIndex = 9;
            this.label2.Text = "NUMERO ANTERIOR";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.Font = new System.Drawing.Font("Georgia", 7.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(547, 152);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(126, 34);
            this.label1.TabIndex = 8;
            this.label1.Text = "NUMERO ATUAL";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.AutoScroll = true;
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 345);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(1266, 281);
            this.flowLayoutPanel1.TabIndex = 2;
            this.flowLayoutPanel1.Paint += new System.Windows.Forms.PaintEventHandler(this.flowLayoutPanel1_Paint);
            this.flowLayoutPanel1.Resize += new System.EventHandler(this.flowLayoutPanel1_Resize);
            // 
            // FormBingo3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.SteelBlue;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(1287, 568);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.panel1);
            this.Name = "FormBingo3";
            this.Text = "w";
            this.Load += new System.EventHandler(this.FormBingo3_Load);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label labelPremio;
        private System.Windows.Forms.Label labelModoJogo;
        private System.Windows.Forms.Button btnSortear;
        private System.Windows.Forms.Button btnConferir;
        private System.Windows.Forms.Button btnBingo;
        private System.Windows.Forms.Label lblNumeroAtual;
        private System.Windows.Forms.Label lblNumeroAnterior;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}