using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SA_SDT621_SectionC_Q1._1 // & SA SDT621 Section C Q1.2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        //Making the array
        private string[] mobileCodes = new string[5]; 

        private void btnAdd_Click(object sender, EventArgs e)
        {   //SA SDT621 Section C Q1.2.1
            try //Try and see if the porgram can run
            {
                string code = txtCode.Text; //Assighn the inputs to a veribale
                string make = txtMake.Text; //Assighn the inputs to a veribale
                string quantity = txtQuantity.Text; //Assighn the inputs to a veribale
                //Combine the veriables
                string data = $"Code: {code}, Make: {make}, Quantity: {quantity}";
                //USe a for loop to go threw the array
                for (int i = 0; i < mobileCodes.Length; i++)
                {   //Check to make sure the position is empty
                    if (mobileCodes[i] != " ")
                    {
                        mobileCodes[i] = data; //input data in the position
                        break; //Go out of th the loop
                    }
                    else
                    {   //Go threw he loop if the position is not empty
                        continue;
                    }
                    //Chc if the array loop is full
                    if (i == 5)
                    {
                        lblOutput.Text = "Array is full"; //Display a message if the array is full
                    }
                }
                //Display a output
                lblOutput.Text = "Record Added";
            }
            catch (FormatException)
            {
                Console.WriteLine("PLease use valid inputs");
            }
            catch (Exception ex) //Catch any exceptions that may occoure
            {   //Display the error message
                Console.WriteLine($"Error: {ex}");
            }
        }
        
        private void btnDelete_Click(object sender, EventArgs e)
        {   //Try to do the code
            try
            {
                string code = txtCode.Text; //Assighn the inputs to a veribale

                for (int i = 0; i < mobileCodes.Length; i++)
                {   //Check if the code is in the array
                    if (mobileCodes[i].Contains(code))
                    {
                        mobileCodes[i] = " "; //Delete the record by making it empty
                        lblOutput.Text = "Record Found"; //Display a message that the record is deleted
                        break; //Go out of the loop
                    }
                    else
                    {   //Go threw he loop if the position is not empty
                        lblOutput.Text = "Record Not Found"; //Inform the user if the record doesnt exost
                        continue;
                    }
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("PLease use valid inputs");
            }
            catch (Exception ex) //catch any exceptions that may occoure
            { 
                Console.WriteLine($"Error: {ex}"); //Display the error message
            }
        }
        //SA SDT621 Section C Q1.2.3
        private void btnFind_Click(object sender, EventArgs e)
        {
            try
            {
                string code = txtCode.Text; //Assighn the inputs to a veribale

                for (int i = 0; i < mobileCodes.Length; i++)
                {   //Check if the code is in the array
                    if (mobileCodes[i].Contains(code))
                    {
                        lblOutput.Text = mobileCodes[i]; //Display the record if found
                        break; //Go out of the loop
                    }
                    else
                    {   //Go threw he loop if the position is not empty
                        lblOutput.Text = "Record Deleted"; //Inform the user if the record doesnt exost
                        continue;
                    }
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("PLease use valid inputs");
            }
            catch (Exception ex) 
            {
                Console.WriteLine($"Error: {ex}"); //Display the error message
            }
            
        }
    }
}
