namespace CityFleet.Views
{
    partial class VehicleForm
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
            dgvPojazdy = new DataGridView();
            txtId = new TextBox();
            txtNazwa = new TextBox();
            numX = new NumericUpDown();
            numY = new NumericUpDown();
            btnDodaj = new Button();
            btnUsun = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvPojazdy).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numX).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numY).BeginInit();
            SuspendLayout();
            // 
            // dgvPojazdy
            // 
            dgvPojazdy.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPojazdy.Location = new Point(12, 12);
            dgvPojazdy.Name = "dgvPojazdy";
            dgvPojazdy.Size = new Size(618, 231);
            dgvPojazdy.TabIndex = 0;
            dgvPojazdy.CellClick += dgvPojazdyGlowne_CellClick;
            // 
            // txtId
            // 
            txtId.Location = new Point(12, 299);
            txtId.Name = "txtId";
            txtId.Size = new Size(100, 23);
            txtId.TabIndex = 1;
            // 
            // txtNazwa
            // 
            txtNazwa.Location = new Point(143, 299);
            txtNazwa.Name = "txtNazwa";
            txtNazwa.Size = new Size(100, 23);
            txtNazwa.TabIndex = 2;
            // 
            // numX
            // 
            numX.Location = new Point(274, 300);
            numX.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numX.Name = "numX";
            numX.Size = new Size(53, 23);
            numX.TabIndex = 3;
            // 
            // numY
            // 
            numY.Location = new Point(333, 300);
            numY.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numY.Name = "numY";
            numY.Size = new Size(53, 23);
            numY.TabIndex = 4;
            // 
            // btnDodaj
            // 
            btnDodaj.Location = new Point(433, 299);
            btnDodaj.Name = "btnDodaj";
            btnDodaj.Size = new Size(75, 23);
            btnDodaj.TabIndex = 5;
            btnDodaj.Text = "Dodaj";
            btnDodaj.UseVisualStyleBackColor = true;
            btnDodaj.Click += btnDodaj_Click;
            // 
            // btnUsun
            // 
            btnUsun.Location = new Point(537, 298);
            btnUsun.Name = "btnUsun";
            btnUsun.Size = new Size(75, 23);
            btnUsun.TabIndex = 6;
            btnUsun.Text = "Usuń";
            btnUsun.UseVisualStyleBackColor = true;
            btnUsun.Click += btnUsun_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 269);
            label1.Name = "label1";
            label1.Size = new Size(18, 15);
            label1.TabIndex = 7;
            label1.Text = "ID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(143, 269);
            label2.Name = "label2";
            label2.Size = new Size(42, 15);
            label2.TabIndex = 8;
            label2.Text = "Nazwa";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(305, 269);
            label3.Name = "label3";
            label3.Size = new Size(47, 15);
            label3.TabIndex = 9;
            label3.Text = "Pozycja";
            // 
            // VehicleForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(642, 334);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnUsun);
            Controls.Add(btnDodaj);
            Controls.Add(numY);
            Controls.Add(numX);
            Controls.Add(txtNazwa);
            Controls.Add(txtId);
            Controls.Add(dgvPojazdy);
            Name = "VehicleForm";
            Text = "VehicleForm";
            ((System.ComponentModel.ISupportInitialize)dgvPojazdy).EndInit();
            ((System.ComponentModel.ISupportInitialize)numX).EndInit();
            ((System.ComponentModel.ISupportInitialize)numY).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvPojazdy;
        private TextBox txtId;
        private TextBox txtNazwa;
        private NumericUpDown numX;
        private NumericUpDown numY;
        private Button btnDodaj;
        private Button btnUsun;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}