namespace MeuCronometro
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblTempo = new Label();
            btnIniciar = new Button();
            btnPausar = new Button();
            btnZerar = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // lblTempo
            // 
            lblTempo.Font = new Font("Bahnschrift", 33F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTempo.Location = new Point(12, 27);
            lblTempo.Name = "lblTempo";
            lblTempo.Size = new Size(454, 100);
            lblTempo.TabIndex = 0;
            lblTempo.Text = "00:00:00.000";
            lblTempo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnIniciar
            // 
            btnIniciar.BackColor = Color.LawnGreen;
            btnIniciar.Location = new Point(41, 168);
            btnIniciar.Name = "btnIniciar";
            btnIniciar.Size = new Size(112, 34);
            btnIniciar.TabIndex = 1;
            btnIniciar.Text = "Iniciar";
            btnIniciar.UseVisualStyleBackColor = false;
            btnIniciar.Click += btnIniciar_Click;
            // 
            // btnPausar
            // 
            btnPausar.BackColor = Color.DarkOrange;
            btnPausar.Location = new Point(169, 168);
            btnPausar.Name = "btnPausar";
            btnPausar.Size = new Size(112, 34);
            btnPausar.TabIndex = 2;
            btnPausar.Text = "Pausar";
            btnPausar.UseVisualStyleBackColor = false;
            btnPausar.Click += btnPausar_Click;
            // 
            // btnZerar
            // 
            btnZerar.BackColor = Color.Tomato;
            btnZerar.Location = new Point(310, 168);
            btnZerar.Name = "btnZerar";
            btnZerar.Size = new Size(112, 34);
            btnZerar.TabIndex = 3;
            btnZerar.Text = "Zerar";
            btnZerar.UseVisualStyleBackColor = false;
            btnZerar.Click += btnZerar_Click;
            // 
            // timer1
            // 
            timer1.Interval = 10;
            timer1.Tick += timer1_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(478, 244);
            Controls.Add(btnZerar);
            Controls.Add(btnPausar);
            Controls.Add(btnIniciar);
            Controls.Add(lblTempo);
            Name = "Form1";
            Text = "Meu Cronômetro";
            ResumeLayout(false);
        }

        #endregion

        private Label lblTempo;
        private Button btnIniciar;
        private Button btnPausar;
        private Button btnZerar;
        private System.Windows.Forms.Timer timer1;
    }
}
