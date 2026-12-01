using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DemoProject
{
    public partial class MainForm : Form
    {
        private int clickCount = 0;

        public MainForm()
        {
            InitializeComponent();
            
            // Button 1: Number goes up on Click
            Button button1 = new Button();
            button1.Text = "Number go up!";
            button1.Location = new Point(30, 230);
            button1.Size = new Size(120, 40);
            
            // Label: Display count
            Label label1 = new Label();
            label1.Text = "Clicks: 0";
            label1.Location = new Point(170, 240);
            label1.AutoSize = true;

            // Click counter
            button1.Click += (sender, e) =>
            {
                clickCount++;
                label1.Text = "Clicks: " + clickCount;
            };
            
            // Add controls to form
            Controls.Add(button1);
            Controls.Add(label1);
        }

        private void btnClickThis_Click(object sender, EventArgs e)
        {
            lblHelloWorld.Text = "Hello World!";
        }
    }
}
