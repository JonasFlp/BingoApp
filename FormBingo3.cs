using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace BingoApp2
{
    public partial class FormBingo3 : Form
    {
        private string nomeVencedor;
        private List<int> numerosCartela;
        private List<int> numerosRestantes;
        private List<int> numerosSorteados;
        private Random random = new Random();
        private int numeroAnterior = 0;
        private string nomeArquivo;
        private Dictionary<int, Button> botoesNumeros = new Dictionary<int, Button>();
        private DateTime inicioSorteio;

        public FormBingo3(string textoPremio, string textoModoJogo, string nomeArquivoExistente)
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            this.Resize += FormBingo3_Resize;

            labelPremio.Text = textoPremio;
            labelModoJogo.Text = textoModoJogo;
            nomeArquivo = nomeArquivoExistente;

            numerosRestantes = Enumerable.Range(1, 75).ToList();
            numerosSorteados = new List<int>();
            inicioSorteio = DateTime.Now;
        }

        private void FormBingo3_Load(object sender, EventArgs e)
        {
            CriarBotoesNumeros();
            lblNumeroAtual.Text = "-";
            lblNumeroAnterior.Text = "-";
        }

        private void CriarBotoesNumeros()
        {
            flowLayoutPanel1.Controls.Clear();
            botoesNumeros.Clear();
            for (int i = 1; i <= 75; i++)
            {
                Button btn = new Button();
                btn.Text = $"{ObtemFileira(i)}{i}";
                btn.Margin = new Padding(2);
                btn.Enabled = false;
                botoesNumeros[i] = btn;
                flowLayoutPanel1.Controls.Add(btn);
            }
            // Ajusta os tamanhos iniciais dos botões
            FormBingo3_Resize(this, EventArgs.Empty);
        }

        private void FormBingo3_Resize(object sender, EventArgs e)
        {
            int colunas = 15;
            int linhas = 5;

            int largura = Math.Max(30, flowLayoutPanel1.ClientSize.Width / colunas - 4);
            int altura = Math.Max(30, flowLayoutPanel1.ClientSize.Height / linhas - 4);

            foreach (var btn in botoesNumeros.Values)
            {
                btn.Width = largura;
                btn.Height = altura;
            }
        }
        //BOTÃO SORTEAR
        private void btnSortear_Click(object sender, EventArgs e)
        {
            if (numerosRestantes.Count == 0)
            {
                MessageBox.Show("Todos os números já foram sorteados!");
                return;
            }

            int indice = random.Next(numerosRestantes.Count);
            int numeroAtual = numerosRestantes[indice];
            numerosRestantes.RemoveAt(indice);
            numerosSorteados.Add(numeroAtual);

            AtualizaTelaNumeros(numeroAtual);

            if (numerosSorteados.Count > 1)
                numeroAnterior = numerosSorteados[numerosSorteados.Count - 2];
            else
                numeroAnterior = 0;

            lblNumeroAnterior.Text = numeroAnterior > 0 ? $"{ObtemFileira(numeroAnterior)}{numeroAnterior}" : "-";
            lblNumeroAtual.Text = $"{ObtemFileira(numeroAtual)}{numeroAtual}";

            File.AppendAllText(nomeArquivo, $"{DateTime.Now:HH:mm:ss} - {ObtemFileira(numeroAtual)}{numeroAtual}\r\n");
        }

        private void AtualizaTelaNumeros(int numeroAtual)
        {
            foreach (var kvp in botoesNumeros)
            {
                if (kvp.Key == numeroAtual)
                    kvp.Value.BackColor = Color.Yellow;
                else if (numerosSorteados.Contains(kvp.Key))
                    kvp.Value.BackColor = Color.LightGreen;
                else
                    kvp.Value.BackColor = SystemColors.Control;
            }
        }

        private string ObtemFileira(int numero)
        {
            if (numero >= 1 && numero <= 15) return "B";
            if (numero >= 16 && numero <= 30) return "I";
            if (numero >= 31 && numero <= 45) return "N";
            if (numero >= 46 && numero <= 60) return "G";
            if (numero >= 61 && numero <= 75) return "O";
            return "";
        }

        private void labelPremio_Click(object sender, EventArgs e) { }
        private void labelModoJogo_Click(object sender, EventArgs e) { }
        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e) { }
        private void flowLayoutPanel1_Resize(object sender, EventArgs e) { }

        //  Botão Conferir 
        private void btnConferir_Click(object sender, EventArgs e)
        {
            // Solicitar o nome do jogador
            string nomeJogador = Interaction.InputBox(
                "Digite o nome do jogador:", "Conferir Cartela", "");
            if (string.IsNullOrWhiteSpace(nomeJogador))
            {
                MessageBox.Show("Nome do jogador não informado!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Solicitar os números da cartela
            string entradaCartela = Interaction.InputBox(
                "Digite os números da cartela separados por vírgula (ex: 24,11,45...):",
                "Conferir Cartela", "");
            if (string.IsNullOrWhiteSpace(entradaCartela))
            {
                MessageBox.Show("Números da cartela não informados!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Processar os números digitados
            string[] numerosStr = entradaCartela.Split(new char[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            List<int> listaNumerosCartela = new List<int>();
            foreach (string num in numerosStr)
            {
                if (int.TryParse(num.Trim(), out int valor) && valor >= 1 && valor <= 75)
                {
                    listaNumerosCartela.Add(valor);
                }
                else
                {
                    MessageBox.Show($"Número inválido: {num}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            // Verificar se todos os números da cartela foram sorteados
            bool vencedor = listaNumerosCartela.All(n => numerosSorteados.Contains(n));
            if (vencedor)
            {
                this.nomeVencedor = nomeJogador;
                this.numerosCartela = new List<int>(listaNumerosCartela);

                MessageBox.Show($"Parabéns, {nomeJogador}! Sua cartela está correta!\nVocê é o grande vencedor da rodada!!.", "Bingo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("COMEU BRONHA! Nem todos os números foram sorteados.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Botão Bingo
        private void btnBingo_Click(object sender, EventArgs e)
        {
            // Garantir que os dados foram conferidos antes de finalizar o bingo!
            if (string.IsNullOrWhiteSpace(this.nomeVencedor) || this.numerosCartela == null || this.numerosCartela.Count == 0)
            {
                MessageBox.Show("Use o botão CONFERIR antes de finalizar o Bingo!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Hora de término
            string horaTermino = DateTime.Now.ToString("HH:mm:ss dd/MM/yyyy");

            // Tempo total de sorteio (duração)
            TimeSpan duracao = DateTime.Now - inicioSorteio;

            // Lista completa dos números sorteados
            string listaNumeros = string.Join(", ", numerosSorteados);

            // Gravar no arquivo .txt 
            string nl = Environment.NewLine;
            string texto = $"{nl}=== BINGO ==={nl}" +
                           $"Vencedor: {this.nomeVencedor}{nl}" +
                           $"Cartela: {string.Join(", ", this.numerosCartela)}{nl}" +
                           $"Hora de término: {horaTermino}{nl}" +
                           $"Tempo total: {duracao.ToString(@"hh\:mm\:ss")}{nl}" +
                           $"Números sorteados: {listaNumeros}{nl}{nl}";

            File.AppendAllText(nomeArquivo, texto);

            MessageBox.Show("Dados do vencedor gravados com sucesso!", "Bingo!", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Reiniciar o aplicativo para novo jogo
            Application.Restart();
        }

        private void lblNumeroAnterior_Click(object sender, EventArgs e)
        {
        }
    }
}