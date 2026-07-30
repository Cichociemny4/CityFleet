namespace CityFleet.Views
{
    partial class MainForm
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
            panelMapa = new Panel();
            dgvPojazdyGlowne = new DataGridView();
            btnStart = new Button();
            btnDodajPojazd = new Button();
            btnDodajZlecenie = new Button();
            btnStatystyki = new Button();
            lblStatus = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvPojazdyGlowne).BeginInit();
            SuspendLayout();
            // 
            // panelMapa
            // 
            panelMapa.Location = new Point(12, 12);
            panelMapa.Name = "panelMapa";
            panelMapa.Size = new Size(541, 472);
            panelMapa.TabIndex = 0;
            panelMapa.Paint += panelMapa_Paint;
            // 
            // dgvPojazdyGlowne
            // 
            dgvPojazdyGlowne.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPojazdyGlowne.Location = new Point(12, 532);
            dgvPojazdyGlowne.Name = "dgvPojazdyGlowne";
            dgvPojazdyGlowne.Size = new Size(541, 150);
            dgvPojazdyGlowne.TabIndex = 1;
            dgvPojazdyGlowne.CellClick += dgvPojazdyGlowne_CellClick;
            // 
            // btnStart
            // 
            btnStart.Location = new Point(571, 574);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(135, 42);
            btnStart.TabIndex = 2;
            btnStart.Text = "Start Symulacji";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // btnDodajPojazd
            // 
            btnDodajPojazd.Location = new Point(571, 452);
            btnDodajPojazd.Name = "btnDodajPojazd";
            btnDodajPojazd.Size = new Size(135, 42);
            btnDodajPojazd.TabIndex = 3;
            btnDodajPojazd.Text = "Dodaj Pojazd";
            btnDodajPojazd.UseVisualStyleBackColor = true;
            btnDodajPojazd.Click += btnDodajPojazd_Click;
            // 
            // btnDodajZlecenie
            // 
            btnDodajZlecenie.Location = new Point(570, 512);
            btnDodajZlecenie.Name = "btnDodajZlecenie";
            btnDodajZlecenie.Size = new Size(135, 42);
            btnDodajZlecenie.TabIndex = 4;
            btnDodajZlecenie.Text = "Dodaj Zlecenie";
            btnDodajZlecenie.UseVisualStyleBackColor = true;
            btnDodajZlecenie.Click += btnDodajZlecenie_Click;
            // 
            // btnStatystyki
            // 
            btnStatystyki.Location = new Point(571, 640);
            btnStatystyki.Name = "btnStatystyki";
            btnStatystyki.Size = new Size(135, 42);
            btnStatystyki.TabIndex = 5;
            btnStatystyki.Text = "Statystyki";
            btnStatystyki.UseVisualStyleBackColor = true;
            btnStatystyki.Click += btnStatystyki_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.ForeColor = Color.DarkGreen;
            lblStatus.Location = new Point(12, 501);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(38, 15);
            lblStatus.TabIndex = 6;
            lblStatus.Text = "label1";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(717, 693);
            Controls.Add(lblStatus);
            Controls.Add(btnStatystyki);
            Controls.Add(btnDodajZlecenie);
            Controls.Add(btnDodajPojazd);
            Controls.Add(btnStart);
            Controls.Add(dgvPojazdyGlowne);
            Controls.Add(panelMapa);
            Name = "MainForm";
            Text = "MainForm";
            ((System.ComponentModel.ISupportInitialize)dgvPojazdyGlowne).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelMapa;
        private DataGridView dgvPojazdyGlowne;
        private Button btnStart;
        private Button btnDodajPojazd;
        private Button btnDodajZlecenie;
        private Button btnStatystyki;
        private Label lblStatus;
    }
}