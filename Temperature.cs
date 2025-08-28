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
using static System.Net.Mime.MediaTypeNames;
//FName: Huynh Tu Anh
//LName: Chau
//Date: 25th July 2023
//Description: This form supports users to convert from Celcius to Farenheit, and vice versa
namespace Project
{
    public partial class Temperature : Form
    {
        public Temperature()
        {
            InitializeComponent();
        }

        private void Temperature_Load(object sender, EventArgs e)
        {
            label1.Text = "C";
            label2.Text = "F";
        }
     
        private void rdbCtoF_CheckedChanged(object sender, EventArgs e)
        {
            txt2.Text = "";
            txt1.Focus();
            label1.Text = "C";
            label2.Text = "F";
            txtMessage.Text = "";

        }
        private void rdbFtoC_CheckedChanged(object sender, EventArgs e)
        {
            
            txt1.Text = "";
            txt1.Focus();
            label1.Text = "F";
            label2.Text = "C";
            txtMessage.Text = "";

        }
        static string dirPath = @".\Files\";
        string path = dirPath + "TempConversions.txt";
        FileStream fs = null;
        private void btnConvert_Click(object sender, EventArgs e)
        {

           
            Regex obj = new Regex(@"^-?\d+(\.\d+)?$");
          
            if (rdbCtoF.Checked)
            {
                try
                {
                    if (!obj.IsMatch(txt1.Text))
                    {
                        throw new Exception("Please input a number");
                    }

                    float inputC = Convert.ToSingle(txt1.Text);

                    switch (inputC)
                    {
                        
                        case var _ when inputC >= 40:
                            txt1.ForeColor = Color.Red;
                            if (inputC == 40 || inputC == 100)
                            {
                                txt1.Font = new Font(txt1.Font, FontStyle.Bold);
                                if (inputC == 40)
                                    txtMessage.Text = "Hot Bath";
                                if (inputC == 100)
                                    txtMessage.Text = "Water boils";
                            }
                            else
                            {
                                txt1.Font = new Font(txt1.Font, FontStyle.Regular);
                                txtMessage.Text = "No available message";
                            }
                            break;

                       
                        case var _ when inputC >= 30:
                            txt1.ForeColor = Color.Orange;
                            if (inputC == 30 || inputC == 37)
                            {
                                txt1.Font = new Font(txt1.Font, FontStyle.Bold);
                                if (inputC == 30)
                                    txtMessage.Text = "Beach weather";
                                if (inputC == 37)
                                    txtMessage.Text = "Body temperature";
                            }
                            else
                            {
                                txt1.Font = new Font(txt1.Font, FontStyle.Regular);
                                txtMessage.Text = "No available message";
                            }
                            break;


                    
                        case var _ when inputC >= 21:
                            txt1.ForeColor = Color.Green;
                            if (inputC == 21)
                            {
                                txtMessage.Text = "Room temperature";
                                txt1.Font = new Font(txt1.Font, FontStyle.Regular);
                            }
                            else
                                txtMessage.Text = "No available message";
                            break;

                        
                        case var _ when inputC >= 0:
                            txt1.ForeColor = Color.Blue;
                            if (inputC == 0 || inputC == 10)
                            {
                                txt1.Font = new Font(txt1.Font, FontStyle.Bold);

                                if (inputC == 0)
                                    txtMessage.Text = "Freezing point of water";

                                if (inputC == 10)
                                    txtMessage.Text = "Cool Day";
                            }
                            else
                            {
                                txt1.Font = new Font(txt1.Font, FontStyle.Regular);
                                txtMessage.Text = "No available message";
                            }
                            break;


                        case var _ when inputC >= -40:
                            txt1.ForeColor = Color.Black;
                            if (inputC == -18)
                            {
                                txt1.Font = new Font(txt1.Font, FontStyle.Regular);
                                txtMessage.Text = "Very Cold Day";
                            }
                            else if (inputC == -40)
                            {
                                txt1.Font = new Font(txt1.Font, FontStyle.Bold);
                                txtMessage.Text = "Extremely Cold Day";
                            }
                            else
                            {
                                txt1.Font = new Font(txt1.Font, FontStyle.Regular);
                                txtMessage.Text = "No available message";
                            }
                            break;

                    }

                    txt2.Text = Convert.ToString((float.Parse(txt1.Text) * 1.8f) + 32);

                    //WRITE FILE
                    try
                    {
                        fs = new FileStream(path, FileMode.Append, FileAccess.Write);
                        StreamWriter sw = new StreamWriter(fs);

                        sw.Write($"{txt1.Text} C = {txt2.Text} F,\t{DateTime.Now.ToString("yyyy/MM/dd\thh:mm:ss tt")}\t{txtMessage.Text}\n");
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
                    {
                        MessageBox.Show(ex.Message, "IOException");
                    }
                    finally
                    {
                        if (fs != null) fs.Close();
                    } //end try-catch write file
             
            }    //end try-catch data validation

                catch (Exception ex)
                {
                     MessageBox.Show(ex.Message,"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txt1.Focus();
                    txt1.Text = "";
                }
            }
            if(rdbFtoC.Checked)
            { try
                {
                    if(!obj.IsMatch(txt1.Text))
                    {
                        throw new Exception("Please input a number");
                    }
                    float inputF = Convert.ToSingle(txt1.Text);

                    switch(inputF)
                    {
                       
                        case var _ when inputF >= 104:
                            txt1.ForeColor = Color.Red;
                         if (inputF == 104 || inputF == 212)
                            {
                              txt1.Font = new Font(txt1.Font, FontStyle.Bold);
                                if(inputF == 104)
                                    txtMessage.Text = "Hot Bath";
                                if(inputF == 212)
                                    txtMessage.Text = "Water boils";
                            }
                            else
                            {
                                txt1.Font = new Font(txt1.Font, FontStyle.Regular);
                                txtMessage.Text = "No available message";
                            }
                            break;

                       
                        case var _ when inputF >= 86:
                            txt1.ForeColor = Color.Orange;
                            if (inputF == 86 || inputF == 98.6f)
                            {
                                txt1.Font = new Font(txt1.Font, FontStyle.Bold);
                                if (inputF == 86)
                                    txtMessage.Text = "Beach weather";
                                if (inputF == 98.6f)
                                    txtMessage.Text = "Body temperature";
                            }
                            else
                            {
                                txt1.Font = new Font(txt1.Font, FontStyle.Regular);
                                txtMessage.Text = "No available message";
                            }
                            break;

                        case var _ when inputF >= 70:
                            txt1.ForeColor = Color.Green;
                            if (inputF == 70)
                            {
                                txtMessage.Text = "Room temperature";
                                txt1.Font = new Font(txt1.Font, FontStyle.Regular);
                            }
                            else
                                txtMessage.Text = "No available message";
                            break;
                        
                        case var _ when inputF >= 32:
                            txt1.ForeColor = Color.Blue;
                            if (inputF == 32 || inputF == 50)
                            {
                                txt1.Font = new Font(txt1.Font, FontStyle.Bold);
                                
                                if (inputF == 32)
                                    txtMessage.Text = "Freezing point of water";

                                if(inputF == 50)
                                    txtMessage.Text = "Cool Day";
                            }
                            else
                            {
                                txt1.Font = new Font(txt1.Font, FontStyle.Regular);
                                txtMessage.Text = "No available message";
                            }
                            break;


                        case var _ when inputF >= - 40:
                            txt1.ForeColor = Color.Black;
                            if (inputF == 0)
                            {
                                txt1.Font = new Font(txt1.Font, FontStyle.Regular);
                                txtMessage.Text = "Very Cold Day";
                            }                      
                            else if (inputF == -40)
                            {
                                txt1.Font = new Font(txt1.Font, FontStyle.Bold);
                                txtMessage.Text = "Extremely Cold Day";    
                            }
                            else
                            {
                                txt1.Font = new Font(txt1.Font, FontStyle.Regular);
                                txtMessage.Text = "No available message";
                            }
                            break;

                    }
                    txt2.Text = Convert.ToString(Math.Round((Convert.ToSingle(txt1.Text)-32) * (5.0/9.0)));

                    //WRITE FILE
                    try
                    {
                        fs = new FileStream(path, FileMode.Append, FileAccess.Write);
                        StreamWriter sw = new StreamWriter(fs);

                        sw.Write($"{txt1.Text} F = {txt2.Text} C,\t{DateTime.Now.ToString("yyyy/MM/dd\thh:mm:ss tt")}\t{txtMessage.Text}\n");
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
                    {
                        MessageBox.Show(ex.Message, "IOException");
                    }
                    finally
                    {
                        if (fs != null) fs.Close();
                    } //end try-catch write file
                }
                catch (Exception ex)
                {
                    txt1.Focus();
                    txt1.Text = "";
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }

        } //end convert click

        private void txt1_TextChanged(object sender, EventArgs e)
        {
            txt1.ForeColor = Color.Black;
        }

        //READ FILE
        private void btnReadFile_Click(object sender, EventArgs e)
        {
            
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
            if (MessageBox.Show("Do you want to quit this application?", "Exit ?", MessageBoxButtons.YesNo, MessageBoxIcon.Question).ToString() == "Yes")
            { this.Close(); }
        }
    }
} //end namespace
