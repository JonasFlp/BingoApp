using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace BingoApp2
{
    public partial class FormBingo : Form
    {
        public FormBingo()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
        }

        private void btnIniciarBingo_Click(object sender, EventArgs e)
        {
            FormBingo2 novaTela = new FormBingo2(); // Instancia a nova tela
            novaTela.Show(); // Abre a nova tela
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnHistorico_Click(object sender, EventArgs e)
        {
            FormBingoHistorico historico = new FormBingoHistorico();
            historico.ShowDialog(); 
        }

        private void FormBingo_Load(object sender, EventArgs e)
        {

        }
    }
}