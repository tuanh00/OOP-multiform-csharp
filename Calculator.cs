using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
//FName: Huynh Tu Anh
//LName: Chau
//Date 18th July 2023
//Description: Calculator class with methods to create a simple calcultor with 2 operands.
namespace Project
{
    internal class Calculator
    {
        private double currentValue;
        private double operand1;
        private double operand2;
        private string op;

        public double CurrentValue
        {
            get { return currentValue; }
            set { currentValue = value;  }
        }

        public Calculator() 
        {
            currentValue = 0;
            operand1 = 0;
            operand2 = 0;
            op = null;
        }
        public void Add(double enteredValue)
        {
            operand1 = enteredValue;
            currentValue = enteredValue;
            op = "+";
        }
        public void Sub(double enteredValue)
        {
            operand1 = enteredValue;
            currentValue = enteredValue;
            op = "-";
        }
        public void Multiply(double enteredValue)
        {
            operand1 = enteredValue;
            currentValue = enteredValue;
            op = "*";
        }
        public void Divide(double enteredValue)
        {
            operand1 = enteredValue;
            currentValue = enteredValue;
            op = "/";
        }
       
        public void SetOp (string operation)
        {
            op = operation;
        }

        public void Equals()
        {
            switch(op)
            {
                case "+":
                    currentValue = operand1 + operand2;
                    break;
                case "-":
                    currentValue = operand1 - operand2;
                    break;
                case "x":
                    currentValue = operand1 * operand2;
                    break;
                case "/":
                    if(operand2 != 0)
                    {
                        try
                        {
                            currentValue = operand1 / operand2;
                        } 
                        catch(Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    } else
                    {
                        currentValue = operand1 / operand2;
                    }
                    break;
            }
            operand1 = currentValue;
            operand2 = 0;
            op = null;
        }
        public void Equals(double enteredValue)
        {
            operand2 += enteredValue;
            Equals();
        }
        public void Clear()
        {
            currentValue = 0;
            operand1 = 0;
            operand2 = 0;
            op = null;
        }

    }
}
