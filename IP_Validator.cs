using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Resources;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
//FName: Huynh Tu Anh
//LName: Chau
//Date 18th July 2023
//Description: IP_Validator form used to validate IPv4 and IPv6, then write and display text file.
namespace Project
{
    public partial class IP_Validator : Form
    {
        public IP_Validator()
        {
            InitializeComponent();
        }
        private void IP_Validator_Load(object sender, EventArgs e)
        {
            DateTime currentDate = DateTime.Today;
            lblCurrentDate.Text = currentDate.ToLongDateString();

            if (!Directory.Exists(dirPath))
                Directory.CreateDirectory(dirPath);

        }

        //string dir = @"C:\Files\";
        static string dirPath = @".\Files\";
        //static string dirPath =@"..\Files\";
        string path = dirPath + "IPV4andV6_B.txt";

        FileStream fs = null;
        private void btnValidateIP_Click(object sender, EventArgs e)
        {
            //Validation of ipv4
            Regex obj = new Regex(@"^(25[0-5]|2[0-4][0-9]|[0-1]?[0-9][0-9]?)\.(25[0-5]|2[0-4][0-9]|[0-1]?[0-9][0-9]?)\.(25[0-5]|2[0-4][0-9]|[0-1]?[0-9][0-9]?)\.(25[0-5]|2[0-4][0-9]|[0-1]?[0-9][0-9]?)$");
            if(obj.IsMatch(txtv4.Text)) //txtv4.Text != null
            {
                MessageBox.Show($"{txtv4.Text}\nThe IPv4 is valid", "Valid IP");

                //save file B
                DateTime d = DateTime.Now;
                try
                {
                    fs = new FileStream(path, FileMode.Append, FileAccess.Write);
                    BinaryWriter bw = new BinaryWriter(fs);
                    bw.Write(txtv4.Text);
                    bw.Write(d.ToShortDateString() + " " + d.ToShortTimeString());

                    bw.Close();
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

            } else
            {
                MessageBox.Show($"{txtv4.Text}\nThe IP must have 4 bytes\ninteger number between 0 to 255\nseperated by a dot [255.255.255.255]", "Error");
                txtv4.Focus();

            }

            //Validation of ipv6
            Regex obj2 = new Regex(@"^(?:[0-9a-fA-F]{1,4}:){7}[0-9a-fA-F]{1,4}$");

            if(obj2.IsMatch(txtv6.Text))
            {
                MessageBox.Show($"{txtv6.Text}\nThe IPv6 is valid", "Valid IP");

                //save file B
                DateTime d = DateTime.Now;
                try
                {
                    fs = new FileStream(path, FileMode.Append, FileAccess.Write);
                    BinaryWriter bw = new BinaryWriter(fs);
                    bw.Write(txtv6.Text);
                    bw.Write(d.ToShortDateString() + " " + d.ToShortTimeString());

                    bw.Close();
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
            else 
            {
                MessageBox.Show($"{txtv6.Text}\nThe IPv6 has 16 bytes\ninteger number between 0 to 255\nseperated by colons for example [2001:0db8:85a3:0000:0000:8a2e:0370:7334]", "Error");
                txtv6.Focus();
            }

        }
        //Read and Display IP
        private void btnReadDisplay_Click(object sender, EventArgs e)
        {
            string textToPrint = "\tIP \t\t\t\t\tDate\n";
            string IP, DateT;

            try
            {
                fs = new FileStream(path, FileMode.OpenOrCreate, FileAccess.Read);
                BinaryReader br = new BinaryReader(fs);
                while (br.PeekChar() != -1)
                {
                    IP = br.ReadString();
                    DateT = br.ReadString();

                    if(IP.Length < 15)
                        textToPrint += IP + "\t\t\t\t" + DateT + "\n";
                    else
                        textToPrint += IP + "\t\t\t" + DateT + "\n";


                }
                MessageBox.Show(textToPrint);

            }
            catch (IOException ex)
            { MessageBox.Show(ex.Message, "IOException"); }
            finally
            {
                if (fs != null) fs.Close();
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtv4.Text = "";
            txtv4.Focus();
            txtv6.Text = "";
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to quit this application?", "Exit ?", MessageBoxButtons.YesNo,MessageBoxIcon.Question).ToString() == "Yes")
            { this.Close(); }
        }
       
    }
}
