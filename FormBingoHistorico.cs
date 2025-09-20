using System;
using System.IO;
using System.Windows.Forms;

namespace BingoApp2
{
    public partial class FormBingoHistorico : Form
    {
        // Agora busca os arquivos na pasta do executável
        private string pastaArquivos = Application.StartupPath;

        public FormBingoHistorico()
        {
            InitializeComponent();
            CarregarArquivos();
            this.WindowState = FormWindowState.Maximized;
        }

        private void CarregarArquivos()
        {
            if (Directory.Exists(pastaArquivos))
            {
                var arquivos = Directory.GetFiles(pastaArquivos, "*.txt");
                listBoxArquivos.Items.Clear();
                foreach (var arquivo in arquivos)
                {
                    listBoxArquivos.Items.Add(Path.GetFileName(arquivo));
                }
            }
            else
            {
                MessageBox.Show("Pasta de arquivos não encontrada!");
            }
        }

        private void listBoxArquivos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxArquivos.SelectedItem != null)
            {
                string nomeArquivo = listBoxArquivos.SelectedItem.ToString();
                string caminhoCompleto = Path.Combine(pastaArquivos, nomeArquivo);

                if (File.Exists(caminhoCompleto))
                {
                    TextBoxConteudos.Text = File.ReadAllText(caminhoCompleto);
                }
                else
                {
                    TextBoxConteudos.Text = "Arquivo não encontrado.";
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }
    }
}