using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BingoApp2
{
    public partial class FormBingo2 : Form
    {
        public FormBingo2()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
        }

        private void txtPremio_TextChanged(object sender, EventArgs e)
        {

        }
        private void button1_Click(object sender, EventArgs e)
        {
            string textoPremio = txtPremio.Text;
            string textoModoJogo = txtModoJogo.Text;

            // Gerar o nome do arquivo com data e hora
            string dataHora = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string nomeArquivoExistente = $"bingo_{dataHora}.txt";

            // Horário de início
            string horarioInicio = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");

            // Conteúdo a ser gravado
            string conteudo = $"Prêmio: {textoPremio}\r\nModo de Jogo: {textoModoJogo}\r\nHorário de início: {horarioInicio}\r\n";

            // Gravar o arquivo na mesma pasta do executável
            System.IO.File.WriteAllText(nomeArquivoExistente, conteudo);

            // Agora abrir a próxima tela passando as informações
            FormBingo3 form3 = new FormBingo3(textoPremio, textoModoJogo, nomeArquivoExistente);
            form3.Show();
        }


        private void pictureBox1_Click(object sender, EventArgs e)
        {
        }
        private void label1_Click(object sender, EventArgs e)
        {
        }
        private void pictureBox1_Click_1(object sender, EventArgs e)
        {
        }
        private void FormBingo2_Load(object sender, EventArgs e)
        {
        }
    }
}
