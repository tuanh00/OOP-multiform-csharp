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
//FName: Huynh Tu Anh
//LName: Chau
//Date: 25th July 2023
//Description: This form supports users to convert 6 different currencies which are CAD, USD, EUR, GBP, VND, Philippine Peso
namespace Project
{
    
    public partial class Money_Exchange : Form
    {
        public Money_Exchange()
        {
            InitializeComponent();
        }

        DateTime startTime;

        static string dirPath = @".\Files\";
        string path = dirPath + "MoneyConversions.txt";
        FileStream fs = null;
        private void MoneyExchange_Load(object sender, EventArgs e)
        {       
                if (!Directory.Exists(dirPath))
                    Directory.CreateDirectory(dirPath);
            startTime = DateTime.Now;

        }

        private void btnConvertMoney_Click(object sender, EventArgs e)
        {

            Regex obj = new Regex(@"^\d+(\.\d+)?$");
           
            try
            {
                if (!obj.IsMatch(txtMoneySource.Text))
                {
                    throw new Exception("Please input positive number");
                }

                double value = Convert.ToDouble(txtMoneySource.Text);
                string unit = "";
                if (rdbCAD.Checked)
                {
                    MoneyExchange.fromCAD(value);
                    unit = rdbCAD.Text;
                   
                } else if (rdbUSD.Checked)
                {
                    MoneyExchange.fromUSD(value);
                    unit = rdbUSD.Text;

                } else if (rdbEUR.Checked)
                {
                    MoneyExchange.fromEUR(value);
                    unit = rdbEUR.Text;

                } else if (rdbGBP.Checked)
                {
                    MoneyExchange.fromGBP(value);
                    unit = rdbGBP.Text;

                } else
                {
                    MoneyExchange.fromVND(value);
                    unit = rdbVND.Text;

                }
                txtToCAD.Text = MoneyExchange.CAD.ToString();
                txtToUSD.Text = MoneyExchange.USD.ToString();
                txtToEUR.Text = MoneyExchange.EUR.ToString();
                txtToGBP.Text = MoneyExchange.GBP.ToString();
                txtToVND.Text = MoneyExchange.VND.ToString();
                txtToPESO.Text = MoneyExchange.PESO.ToString();
  
                //WRITE FILE
                try
                {
                    fs = new FileStream(path, FileMode.Append, FileAccess.Write);
                    StreamWriter sw = new StreamWriter(fs);

                    sw.Write($"{DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss tt")}\n{value} {unit}= {txtToCAD.Text} CAD; {txtToUSD.Text} USD; {txtToEUR.Text} EUR; {txtToGBP.Text} GBP; {txtToVND.Text} VND" + "\n");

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
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMoneySource.Focus();
                Clear();
            }

          
        }

        void Clear()
        {
            MoneyExchange.CAD = 0;
            MoneyExchange.USD = 0;
            MoneyExchange.EUR = 0;
            MoneyExchange.GBP = 0;
            MoneyExchange.VND = 0;
            MoneyExchange.PESO = 0;
            txtToCAD.Text = "0";
            txtToUSD.Text = "0";
            txtToEUR.Text = "0";
            txtToGBP.Text = "0";
            txtToVND.Text = "0";
            txtToPESO.Text = "0";
            txtMoneySource.Text = "0";
        }
        private void rdbCAD_CheckedChanged(object sender, EventArgs e)
        {
            Clear();
        }
        private void rdbUSD_CheckedChanged(object sender, EventArgs e)
        {
            Clear();
        }

        private void rdbEUR_CheckedChanged(object sender, EventArgs e)
        {
            Clear();

        }

        private void rdbGBP_CheckedChanged(object sender, EventArgs e)
        {
            Clear();

        }

        private void rdbVND_CheckedChanged(object sender, EventArgs e)
        {
            Clear();

        }


        private void btnReadandDisplay_Click(object sender, EventArgs e)
        {
            //READ
            try
            {
                fs = new FileStream(path, FileMode.Open, FileAccess.Read);
                StreamReader sr = new StreamReader(fs);
                string textToPrint = "";

                while (sr.Peek() != -1)
                {
                    string row = sr.ReadLine().Trim();
                    textToPrint += row + "\n";
                }
                MessageBox.Show(textToPrint);
                sr.Close();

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

        private void btnExit_Click(object sender, EventArgs e)
        {
           
            DateTime startTime1 = DateTime.Now;
            DateTime startTime2 = DateTime.Now;
            TimeSpan timeSpan = startTime1 - startTime;
            TimeSpan timeSpan2 = startTime2 - startTime;
            string min = timeSpan.ToString(@"mm");
            string sec = timeSpan2.ToString(@"ss");
            if (MessageBox.Show("Do you want to quit this application? You have been here for "+ min + " minutes "+
                sec + " sec ", "Exit ?", MessageBoxButtons.YesNo, MessageBoxIcon.Question).ToString() == "Yes")
            { this.Close(); }
        }


    }
}
