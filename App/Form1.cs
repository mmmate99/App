using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace App
{
    public partial class Form1 : Form
    {
        private GetID.GetID provider = new GetID.GetID();
        public Form1()
        {
            InitializeComponent();

            provider.ValueChanged += Provider_ValueChanged;
            provider.ErrorChanged += Provider_ErrorChanged;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            provider.Go();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            provider.Stop();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                using (SaveFileDialog sfd = new SaveFileDialog() )
                {
                    sfd.Filter = "Text files (*.txt)|*.txt";
                    sfd.Title = "Save data to text file";
                    if(sfd.ShowDialog() == DialogResult.OK)
                    {
                        File.WriteAllText(sfd.FileName, textBox1.Text);
                        MessageBox.Show("Data saved successfully.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving file." + ex.Message);
            }
        }


        private void Provider_ValueChanged(object sender, EventArgs e)
        {
            string value = provider.Value;
            string result;

            if (Regex.IsMatch(value, @"^[A-Z]{1}\d{4}$"))
                result = $"{value} – MEGFELELŐ";
            else
                result = $"{value} – NEM MEGFELELŐ";

            AppendText(result);
        }

        private void AppendText(string text)
        {
            if (textBox1.InvokeRequired)
            {
                textBox1.Invoke(new Action(() => textBox1.AppendText(text + Environment.NewLine)));
            }
            else
            {
                textBox1.AppendText(text + Environment.NewLine);
            }
        }

        private void Provider_ErrorChanged(object sender, EventArgs e)
        {
            MessageBox.Show(provider.ErrorMessage);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
