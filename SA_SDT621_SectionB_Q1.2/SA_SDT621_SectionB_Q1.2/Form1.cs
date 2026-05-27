using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SA_SDT621_SectionB_Q1._2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGreeting_Click(object sender, EventArgs e)
        {  //get and assigh  txbName.Text to userName variable
            try //Try to run the porram
            {
                string userName = txbName.Text;
                MessageBox.Show($"Hello, {userName}"); //Display greeting
            }
            catch (Exception ex) //Catche any exception
            {
                Console.WriteLine($"{ex}");
            }
        }
    }
}
