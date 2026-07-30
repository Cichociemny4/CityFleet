namespace CityFleet.Views
{
    partial class OrdersForm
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
            dgvZlecenia = new DataGridView();
            numStartY = new NumericUpDown();
            numCelX = new NumericUpDown();
            numCelY = new NumericUpDown();
            txtOpis = new TextBox();
            btnUtworzZlecenie = new Button();
            label1 = new Label();
            label2 = new Label();
            cmbPojazdy = new ComboBox();
            numStartX = new NumericUpDown();
            chkNiestandardowyStart = new CheckBox();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvZlecenia).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numStartY).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numCelX).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numCelY).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numStartX).BeginInit();
            SuspendLayout();
            // 
            // dgvZlecenia
            // 
            dgvZlecenia.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvZlecenia.Location = new Point(12, 12);
            dgvZlecenia.Name = "dgvZlecenia";
            dgvZlecenia.Size = new Size(684, 150);
            dgvZlecenia.TabIndex = 0;
            dgvZlecenia.CellClick += dgvZlecenia_CellClick;
            // 
            // numStartY
            // 
            numStartY.Enabled = false;
            numStartY.Location = new Point(109, 224);
            numStartY.Name = "numStartY";
            numStartY.Size = new Size(59, 23);
            numStartY.TabIndex = 2;
            // 
            // numCelX
            // 
            numCelX.Location = new Point(23, 293);
            numCelX.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numCelX.Name = "numCelX";
            numCelX.Size = new Size(59, 23);
            numCelX.TabIndex = 3;
            // 
            // numCelY
            // 
            numCelY.Location = new Point(109, 293);
            numCelY.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numCelY.Name = "numCelY";
            numCelY.Size = new Size(59, 23);
            numCelY.TabIndex = 4;
            // 
            // txtOpis
            // 
            txtOpis.Location = new Point(234, 292);
            txtOpis.Name = "txtOpis";
            txtOpis.Size = new Size(300, 23);
            txtOpis.TabIndex = 5;
            // 
            // btnUtworzZlecenie
            // 
            btnUtworzZlecenie.Location = new Point(566, 255);
            btnUtworzZlecenie.Name = "btnUtworzZlecenie";
            btnUtworzZlecenie.Size = new Size(130, 35);
            btnUtworzZlecenie.TabIndex = 6;
            btnUtworzZlecenie.Text = "Zatwierdź";
            btnUtworzZlecenie.UseVisualStyleBackColor = true;
            btnUtworzZlecenie.Click += btnUtworzZlecenie_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(53, 265);
            label1.Name = "label1";
            label1.Size = new Size(72, 15);
            label1.TabIndex = 7;
            label1.Text = "Pozycja celu";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(243, 265);
            label2.Name = "label2";
            label2.Size = new Size(31, 15);
            label2.TabIndex = 8;
            label2.Text = "Opis";
            // 
            // cmbPojazdy
            // 
            cmbPojazdy.FormattingEnabled = true;
            cmbPojazdy.Location = new Point(234, 223);
            cmbPojazdy.Name = "cmbPojazdy";
            cmbPojazdy.Size = new Size(300, 23);
            cmbPojazdy.TabIndex = 9;
            // 
            // numStartX
            // 
            numStartX.Enabled = false;
            numStartX.Location = new Point(23, 224);
            numStartX.Name = "numStartX";
            numStartX.Size = new Size(59, 23);
            numStartX.TabIndex = 1;
            // 
            // chkNiestandardowyStart
            // 
            chkNiestandardowyStart.AutoSize = true;
            chkNiestandardowyStart.Location = new Point(12, 188);
            chkNiestandardowyStart.Name = "chkNiestandardowyStart";
            chkNiestandardowyStart.Size = new Size(185, 19);
            chkNiestandardowyStart.TabIndex = 10;
            chkNiestandardowyStart.Text = "Niestandartowa pozycja startu";
            chkNiestandardowyStart.UseVisualStyleBackColor = true;
            chkNiestandardowyStart.CheckedChanged += chkNiestandardowyStart_CheckedChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(243, 192);
            label3.Name = "label3";
            label3.Size = new Size(42, 15);
            label3.TabIndex = 11;
            label3.Text = "Pojazd";
            // 
            // OrdersForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(708, 346);
            Controls.Add(label3);
            Controls.Add(chkNiestandardowyStart);
            Controls.Add(cmbPojazdy);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnUtworzZlecenie);
            Controls.Add(txtOpis);
            Controls.Add(numCelY);
            Controls.Add(numCelX);
            Controls.Add(numStartY);
            Controls.Add(numStartX);
            Controls.Add(dgvZlecenia);
            Name = "OrdersForm";
            Text = "OrdersForm";
            ((System.ComponentModel.ISupportInitialize)dgvZlecenia).EndInit();
            ((System.ComponentModel.ISupportInitialize)numStartY).EndInit();
            ((System.ComponentModel.ISupportInitialize)numCelX).EndInit();
            ((System.ComponentModel.ISupportInitialize)numCelY).EndInit();
            ((System.ComponentModel.ISupportInitialize)numStartX).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvZlecenia;
        private NumericUpDown numStartY;
        private NumericUpDown numCelX;
        private NumericUpDown numCelY;
        private TextBox txtOpis;
        private Button btnUtworzZlecenie;
        private Label label1;
        private Label label2;
        private ComboBox cmbPojazdy;
        private NumericUpDown numStartX;
        private CheckBox chkNiestandardowyStart;
        private Label label3;
    }
}