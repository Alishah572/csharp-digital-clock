using System;

namespace Digital_Clock
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Clock.Text = DateTime.Now.ToLongTimeString();
            timer1.Start();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            /*try
            {
                *//*DateTime now = DateTime.Now;
                Clock.Text = now.ToString("hh:mm:ss tt");
                //Clock.Font = new Font("Arial", 24, FontStyle.Bold);

                System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
                timer.Interval = 1000; // 1 second
                timer.Tick += (s, ev) =>
                {
                    DateTime currentTime = DateTime.Now;
                    Clock.Text = currentTime.ToString("hh:mm:ss tt");
                };
                timer.Start();*//*
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }*/
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            Clock.Text = DateTime.Now.ToLongTimeString();
        }
    }
}
