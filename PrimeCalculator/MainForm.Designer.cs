namespace PrimeCalculator
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblInput1 = new Label();
            this.lblInput2 = new Label();
            this.txtNumber1 = new TextBox();
            this.txtNumber2 = new TextBox();
            this.btnCalculate1 = new Button();
            this.btnCalculate2 = new Button();
            this.lstPrimes1 = new ListBox();
            this.lstPrimes2 = new ListBox();
            this.lblResult1 = new Label();
            this.lblResult2 = new Label();
            this.panel1 = new Panel();
            this.panel2 = new Panel();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();

            this.lblInput1.AutoSize = true;
            this.lblInput1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblInput1.Location = new Point(15, 15);
            this.lblInput1.Name = "lblInput1";
            this.lblInput1.Size = new Size(120, 19);
            this.lblInput1.Text = "Enter Number:";

            this.txtNumber1.Font = new Font("Segoe UI", 11F);
            this.txtNumber1.Location = new Point(15, 40);
            this.txtNumber1.Name = "txtNumber1";
            this.txtNumber1.Size = new Size(200, 27);

            this.btnCalculate1.BackColor = Color.FromArgb(0, 122, 204);
            this.btnCalculate1.FlatStyle = FlatStyle.Flat;
            this.btnCalculate1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnCalculate1.ForeColor = Color.White;
            this.btnCalculate1.Location = new Point(225, 38);
            this.btnCalculate1.Name = "btnCalculate1";
            this.btnCalculate1.Size = new Size(110, 32);
            this.btnCalculate1.Text = "Calculate 1";
            this.btnCalculate1.UseVisualStyleBackColor = false;
            this.btnCalculate1.Click += new EventHandler(this.btnCalculate1_Click);

            this.lblResult1.AutoSize = true;
            this.lblResult1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblResult1.Location = new Point(15, 80);
            this.lblResult1.Name = "lblResult1";
            this.lblResult1.Size = new Size(100, 15);
            this.lblResult1.Text = "Prime Numbers:";

            this.lstPrimes1.Font = new Font("Consolas", 10F);
            this.lstPrimes1.FormattingEnabled = true;
            this.lstPrimes1.ItemHeight = 15;
            this.lstPrimes1.Location = new Point(15, 100);
            this.lstPrimes1.Name = "lstPrimes1";
            this.lstPrimes1.Size = new Size(320, 244);

            this.panel1.BackColor = Color.FromArgb(245, 245, 245);
            this.panel1.BorderStyle = BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.lblInput1);
            this.panel1.Controls.Add(this.txtNumber1);
            this.panel1.Controls.Add(this.btnCalculate1);
            this.panel1.Controls.Add(this.lblResult1);
            this.panel1.Controls.Add(this.lstPrimes1);
            this.panel1.Location = new Point(20, 20);
            this.panel1.Name = "panel1";
            this.panel1.Size = new Size(355, 360);

            this.lblInput2.AutoSize = true;
            this.lblInput2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblInput2.Location = new Point(15, 15);
            this.lblInput2.Name = "lblInput2";
            this.lblInput2.Size = new Size(120, 19);
            this.lblInput2.Text = "Enter Number:";

            this.txtNumber2.Font = new Font("Segoe UI", 11F);
            this.txtNumber2.Location = new Point(15, 40);
            this.txtNumber2.Name = "txtNumber2";
            this.txtNumber2.Size = new Size(200, 27);

            this.btnCalculate2.BackColor = Color.FromArgb(40, 167, 69);
            this.btnCalculate2.FlatStyle = FlatStyle.Flat;
            this.btnCalculate2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnCalculate2.ForeColor = Color.White;
            this.btnCalculate2.Location = new Point(225, 38);
            this.btnCalculate2.Name = "btnCalculate2";
            this.btnCalculate2.Size = new Size(110, 32);
            this.btnCalculate2.Text = "Calculate 2";
            this.btnCalculate2.UseVisualStyleBackColor = false;
            this.btnCalculate2.Click += new EventHandler(this.btnCalculate2_Click);

            this.lblResult2.AutoSize = true;
            this.lblResult2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblResult2.Location = new Point(15, 80);
            this.lblResult2.Name = "lblResult2";
            this.lblResult2.Size = new Size(100, 15);
            this.lblResult2.Text = "Prime Numbers:";

            this.lstPrimes2.Font = new Font("Consolas", 10F);
            this.lstPrimes2.FormattingEnabled = true;
            this.lstPrimes2.ItemHeight = 15;
            this.lstPrimes2.Location = new Point(15, 100);
            this.lstPrimes2.Name = "lstPrimes2";
            this.lstPrimes2.Size = new Size(320, 244);

            this.panel2.BackColor = Color.FromArgb(245, 245, 245);
            this.panel2.BorderStyle = BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.lblInput2);
            this.panel2.Controls.Add(this.txtNumber2);
            this.panel2.Controls.Add(this.btnCalculate2);
            this.panel2.Controls.Add(this.lblResult2);
            this.panel2.Controls.Add(this.lstPrimes2);
            this.panel2.Location = new Point(395, 20);
            this.panel2.Name = "panel2";
            this.panel2.Size = new Size(355, 360);

            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.White;
            this.ClientSize = new Size(770, 400);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Prime Number Calculator";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
        }

        private Label lblInput1;
        private Label lblInput2;
        private TextBox txtNumber1;
        private TextBox txtNumber2;
        private Button btnCalculate1;
        private Button btnCalculate2;
        private ListBox lstPrimes1;
        private ListBox lstPrimes2;
        private Label lblResult1;
        private Label lblResult2;
        private Panel panel1;
        private Panel panel2;
    }
}
