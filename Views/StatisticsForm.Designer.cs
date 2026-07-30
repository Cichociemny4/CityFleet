namespace CityFleet.Views
{
    partial class StatisticsForm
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
            lblSumaPojazdow = new Label();
            lblWTrasie = new Label();
            lblAwarie = new Label();
            SuspendLayout();
            // 
            // lblSumaPojazdow
            // 
            lblSumaPojazdow.AutoSize = true;
            lblSumaPojazdow.Location = new Point(94, 33);
            lblSumaPojazdow.Name = "lblSumaPojazdow";
            lblSumaPojazdow.Size = new Size(38, 15);
            lblSumaPojazdow.TabIndex = 0;
            lblSumaPojazdow.Text = "label1";
            // 
            // lblWTrasie
            // 
            lblWTrasie.AutoSize = true;
            lblWTrasie.Location = new Point(94, 77);
            lblWTrasie.Name = "lblWTrasie";
            lblWTrasie.Size = new Size(38, 15);
            lblWTrasie.TabIndex = 1;
            lblWTrasie.Text = "label2";
            // 
            // lblAwarie
            // 
            lblAwarie.AutoSize = true;
            lblAwarie.Location = new Point(94, 126);
            lblAwarie.Name = "lblAwarie";
            lblAwarie.Size = new Size(38, 15);
            lblAwarie.TabIndex = 2;
            lblAwarie.Text = "label3";
            // 
            // StatisticsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(370, 203);
            Controls.Add(lblAwarie);
            Controls.Add(lblWTrasie);
            Controls.Add(lblSumaPojazdow);
            Name = "StatisticsForm";
            Text = "StatisticsForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSumaPojazdow;
        private Label lblWTrasie;
        private Label lblAwarie;
    }
}