using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
//FName: Huynh Tu Anh
//LName: Chau
//Date 18th July 2023
//Description: Calculator form to do simple calculation with 2 operands, then writes file. 
namespace Project
{
    public partial class Simple_Calculator : Form
    {
       
        Calculator calculator = new Calculator();
        private string enteredInput;
        public Simple_Calculator()
        {
            InitializeComponent();
           
            enteredInput = string.Empty;
        }
      
        static string dirPath = @".\Files\";
        string path = dirPath + "Calculator.txt";
        FileStream fs = null;

       
        bool isCalculationComplete = false;
      


        private void Simple_Calculator_Load(object sender, EventArgs e)
        {
            if (!Directory.Exists(dirPath))
                Directory.CreateDirectory(dirPath);

        }
        private void btn1_Click(object sender, EventArgs e)
        {
            if(isCalculationComplete)
            {
                txtDisplay.Text = "";
                txtResult.Text = "";

             
                isCalculationComplete = false;
                calculator.Clear();

                txtDisplay.Text += btn1.Text;
                enteredInput += btn1.Text;
            } 
            else
            {
                txtDisplay.Text += btn1.Text;
                enteredInput += btn1.Text;
            }
      
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            
            if (isCalculationComplete)
            {
                txtDisplay.Text = "";
                txtResult.Text = "";

              
                isCalculationComplete = false;
                calculator.Clear();

                txtDisplay.Text += btn2.Text;
                enteredInput += btn2.Text;
            }
            else
            {
                txtDisplay.Text += btn2.Text;
                enteredInput += btn2.Text;
            }
        }

        private void btn3_Click(object sender, EventArgs e)
        {
           
            if (isCalculationComplete)
            {
                txtDisplay.Text = "";
                txtResult.Text = "";

              
                isCalculationComplete = false;
                calculator.Clear();

                txtDisplay.Text += btn3.Text;
                enteredInput += btn3.Text;
            }
            else
            {
                txtDisplay.Text += btn3.Text;
                enteredInput += btn3.Text;
            }
        }

        private void btn4_Click(object sender, EventArgs e)
        {
           
            if (isCalculationComplete)
            {
                txtDisplay.Text = "";
                txtResult.Text = "";

               
                isCalculationComplete = false;
                calculator.Clear();

                txtDisplay.Text += btn4.Text;
                enteredInput += btn4.Text;
            }
            else
            {
                txtDisplay.Text += btn4.Text;
                enteredInput += btn4.Text;
            }
        }

        private void btn5_Click(object sender, EventArgs e)
        {
           
            if (isCalculationComplete)
            {
                txtDisplay.Text = "";
                txtResult.Text = "";

              
                isCalculationComplete = false;
                calculator.Clear();

                txtDisplay.Text += btn5.Text;
                enteredInput += btn5.Text;
            }
            else
            {
                txtDisplay.Text += btn5.Text;
                enteredInput += btn5.Text;
            }
        }

        private void btn6_Click(object sender, EventArgs e)
        {
           
            if (isCalculationComplete)
            {
                txtDisplay.Text = "";
                txtResult.Text = "";

               
                isCalculationComplete = false;
                calculator.Clear();

                txtDisplay.Text += btn6.Text;
                enteredInput += btn6.Text;
            }
            else
            {
                txtDisplay.Text += btn6.Text;
                enteredInput += btn6.Text;
            }
        }

        private void btn7_Click(object sender, EventArgs e)
        {
           
            if (isCalculationComplete)
            {
                txtDisplay.Text = "";
                txtResult.Text = "";

              
                isCalculationComplete = false;
                calculator.Clear();

                txtDisplay.Text += btn7.Text;
                enteredInput += btn7.Text;
            }
            else
            {
                txtDisplay.Text += btn7.Text;
                enteredInput += btn7.Text;
            }
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            
            if (isCalculationComplete)
            {
                txtDisplay.Text = "";
                txtResult.Text = "";

               
                isCalculationComplete = false;
                calculator.Clear();

                txtDisplay.Text += btn8.Text;
                enteredInput += btn8.Text;
            }
            else
            {
                txtDisplay.Text += btn8.Text;
                enteredInput += btn8.Text;
            }
        }

        private void btn9_Click(object sender, EventArgs e)
        {
           
            if (isCalculationComplete)
            {
                txtDisplay.Text = "";
                txtResult.Text = "";

           
                isCalculationComplete = false;
                calculator.Clear();

                txtDisplay.Text += btn9.Text;
                enteredInput += btn9.Text;
            }
            else
            {
                txtDisplay.Text += btn9.Text;
                enteredInput += btn9.Text;
            }
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            
            if (isCalculationComplete)
            {
                txtDisplay.Text = "";
                txtResult.Text = "";

               
                isCalculationComplete = false;
                calculator.Clear();

                txtDisplay.Text += btn0.Text;
                enteredInput += btn0.Text;
            }
            else
            {
                txtDisplay.Text += btn0.Text;
                enteredInput += btn0.Text;
            }
        }

        private void btnDecimal_Click(object sender, EventArgs e)
        {
           
            if (isCalculationComplete)
            {
                
                txtDisplay.Text = "";
                txtResult.Text = "";
              
                isCalculationComplete = false;
                calculator.Clear();

                txtDisplay.Text += btnDecimal.Text;
                enteredInput += btnDecimal.Text;
            }
            else
            {

                txtDisplay.Text += btnDecimal.Text;
                enteredInput += btnDecimal.Text;      

            }
           

        }

        private void btnAdd_Click(object sender, EventArgs  e)
        {
         
            string operation = btnAdd.Text;
         
            if (!string.IsNullOrEmpty(enteredInput))
            {
                calculator.Add(Convert.ToDouble(enteredInput));
                calculator.SetOp(operation);
                txtDisplay.Text += operation;  
                enteredInput = string.Empty;
            }
            
        }

        private void btnSub_Click(object sender, EventArgs e)
        {
            string operation = btnSub.Text;
            if (!string.IsNullOrEmpty(enteredInput))
            {
                calculator.Sub(Convert.ToDouble(enteredInput));
                calculator.SetOp(operation);
                txtDisplay.Text += operation;
                enteredInput = string.Empty;


            }

        }

        private void btnMul_Click(object sender, EventArgs e)
        {
            string operation = btnMul.Text;
            if(!string.IsNullOrEmpty(enteredInput))
            {
                calculator.Multiply(Convert.ToDouble(enteredInput));
                calculator.SetOp(operation);
                txtDisplay.Text += operation;
                enteredInput = string.Empty;
            }

        }

        private void btnDiv_Click(object sender, EventArgs e)
        {
            string operation = btnDiv.Text;
            if(!string.IsNullOrEmpty(enteredInput))
            {
                calculator.Divide(Convert.ToDouble(enteredInput));
                calculator.SetOp(operation);
                txtDisplay.Text += operation;
                enteredInput = string.Empty;

            }

        }

        private void btnEqual_Click(object sender, EventArgs e)
        {
          
            string operation = btnEqual.Text;
            txtDisplay.Text += btnEqual.Text;
            if(!string.IsNullOrEmpty(enteredInput))
            {
                calculator.Equals(Convert.ToDouble(enteredInput));
                enteredInput = string.Empty;
                txtDisplay.Text += calculator.CurrentValue.ToString();
                txtResult.Text = calculator.CurrentValue.ToString();

                isCalculationComplete = true;

            } 
            else
            {
                txtDisplay.Text = "";
                txtResult.Text = "";
            }
            //WRITE FILE
            try
            {
                fs = new FileStream(path, FileMode.Append, FileAccess.Write);
                StreamWriter sw = new StreamWriter(fs);

                sw.Write($"{txtDisplay.Text}\n");

                sw.Close();

            }
            catch (FileNotFoundException)
            {
                MessageBox.Show(path + " not found.", "File Not Found");
            }
            catch (DirectoryNotFoundException)
            {
                MessageBox.Show(dirPath + " not found.", "Directory Not Found");
            }
            catch (IOException ex)
            { MessageBox.Show(ex.Message, "IOException"); }

            finally { if (fs != null) fs.Close(); }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            calculator.Clear();
            enteredInput = string.Empty;
            txtDisplay.Text = "";
            txtResult.Text = "";
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to quit this application?", "Exit ?", MessageBoxButtons.YesNo, MessageBoxIcon.Question).ToString() == "Yes")
            { this.Close(); }
        }
    }
}
