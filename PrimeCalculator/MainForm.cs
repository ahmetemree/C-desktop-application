using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows.Forms;
using PrimeCalculator.Services;

namespace PrimeCalculator
{
    public partial class MainForm : Form
    {
        private Thread _calculationThread1;
        private Thread _calculationThread2;

        public MainForm()
        {
            InitializeComponent();
        }

        private void btnCalculate1_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtNumber1.Text, out int limit) || limit < 0)
            {
                MessageBox.Show("Please enter a valid positive number.", "Invalid Input", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            lstPrimes1.Items.Clear();
            btnCalculate1.Enabled = false;

            _calculationThread1 = new Thread(() => CalculatePrimesInThread(limit, lstPrimes1, btnCalculate1));
            _calculationThread1.IsBackground = true;
            _calculationThread1.Start();
        }

        private void btnCalculate2_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtNumber2.Text, out int limit) || limit < 0)
            {
                MessageBox.Show("Please enter a valid positive number.", "Invalid Input", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            lstPrimes2.Items.Clear();
            btnCalculate2.Enabled = false;

            _calculationThread2 = new Thread(() => CalculatePrimesInThread(limit, lstPrimes2, btnCalculate2));
            _calculationThread2.IsBackground = true;
            _calculationThread2.Start();
        }

        private void CalculatePrimesInThread(int limit, ListBox targetListBox, Button targetButton)
        {
            List<int> primes = PrimeService.CalculatePrimes(limit);

            this.Invoke(new Action(() =>
            {
                foreach (int prime in primes)
                {
                    targetListBox.Items.Add(prime);
                }
                targetButton.Enabled = true;
            }));
        }
    }
}
