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
//Description: Lotto649 form with methods to create 7 different bonus numbers and 7 extra numbers 
namespace Project
{
    public partial class Lotto649 : Form
    {
        public Lotto649()
        {
            InitializeComponent();
        }

        static string dirPath = @".\Files\";
        string path = dirPath + "LottoNbrs.txt";
        FileStream fs = null;
        private void Lotto649_Load(object sender, EventArgs e)
        {
            if (!Directory.Exists(dirPath))
                Directory.CreateDirectory(dirPath);
        }
        private void btnGenerate_Click(object sender, EventArgs e)
        {

            //BONUS GENERATION
            string genBonus = "";
            int[] bonusArray = new int[7];
            Random random = new Random();
            int randomNumber;

            DateTime d = DateTime.Now;

            // txtBonus.Clear();


            for (int i = 0; i < bonusArray.Length; i++)
            {
                do
                {
                    randomNumber = random.Next(1, 49);

                } while (bonusArray.Contains(randomNumber));

                bonusArray[i] = randomNumber;
                genBonus = genBonus + bonusArray[i].ToString() + "\t";
            }

            txtBonus.Text = genBonus;

       

            string genExtra = "";
            int[] extraArray = new int[7];
            Random random2 = new Random();
            int randomExtra;

            for (int i = 0; i < extraArray.Length; i++)
            {
                randomExtra = random2.Next(0, 9);
                extraArray[i] = randomExtra;
                genExtra = genExtra + extraArray[i].ToString();
            }
            txtExtra.Text = genExtra;

            try
            {
                fs = new FileStream(path, FileMode.Append, FileAccess.Write);
                StreamWriter sw = new StreamWriter(fs);

                sw.Write("649, " + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss tt") + ", ");

                //Display
                for(int i = 0; i < bonusArray.Length; i++)
                {
                    if(i < 5)
                    {
                        sw.Write(bonusArray[i] + ", ");
                    } 
                    if (i == 5)
                    {
                        sw.Write(bonusArray[i] + " ");
                    } 
                    if (i == 6)
                    {
                        sw.Write(" Bonus: " + bonusArray[i] + " ");
                    }
                }
                //sw.Write(txtBonus.Text);

                //Display Extra
                sw.Write(" Extra: " + genExtra + "\n");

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
       

        private void btnReadandDisplay_Click(object sender, EventArgs e)
        {       
            //READ
            try
            {
                fs = new FileStream(path, FileMode.Open, FileAccess.Read);
                StreamReader sr = new StreamReader(fs);
                string textToPrint = "";

                while(sr.Peek() != -1)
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
            if (MessageBox.Show("Do you want to quit this application?", "Exit ?", MessageBoxButtons.YesNo, MessageBoxIcon.Question).ToString() == "Yes")
            { this.Close(); }
        }

       
    }
}
