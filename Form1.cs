namespace MeuCronometro
{
    public partial class Form1 : Form
    {
        double tempoDecorrido = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            lblTempo.ForeColor = Color.Green; //Altera a cor do texto para verde
            timer1.Start(); //Inicia o timer
            btnIniciar.Enabled = false; //Desabilita o botão de iniciar
            btnPausar.Enabled = true; //Habilita o botão de pausar
            btnZerar.Enabled = true; //Habilita o botão de zerar
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            //incrementa o tempo decorido
            tempoDecorrido++;

            //Formatas os segundos para o formato de horas, minutos e segundos
            TimeSpan tempo = TimeSpan.FromSeconds(tempoDecorrido);
            lblTempo.Text = tempo.ToString(@"hh\:mm\:ss");
        }

        private void btnPausar_Click(object sender, EventArgs e)
        {
            timer1.Stop(); //Para o timer
            btnIniciar.Enabled = true; //Habilita o botão de iniciar
            btnPausar.Enabled = false; //Desabilita o botão de pausar
            btnZerar.Enabled = true; //Habilita o botão de zerar
        }

        private void btnZerar_Click(object sender, EventArgs e)
        {
            timer1.Stop(); //Para o timer
            tempoDecorrido = 0; //Zera o tempo decorrido
            lblTempo.Text = "00:00:00"; //Reseta o texto do label para 00:00:00
            btnIniciar.Enabled = true; //Desabilita o botão de iniciar
            btnPausar.Enabled = false; //Desabilita o botão de pausar
            btnZerar.Enabled = false; //Desabilita o botão de zerar
        }
    }
}
