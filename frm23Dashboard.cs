using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
//FName: Huynh Tu Anh
//LName: Chau
//Date 18th July 2023
//Description: frm23DashBoard is used by user to open and interact with other forms (Simple_Calculator, Money_Exchange, LottoMax, Lotto649)
namespace Project
{
    public partial class frm23Dashboard : Form
    {
        public frm23Dashboard()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            IP_Validator obj = new IP_Validator();
            obj.Show();

;        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to quit this application?", "Exit ?", MessageBoxButtons.YesNo, MessageBoxIcon.Question).ToString() == "Yes")
            { this.Close(); }
        }

        private void btnMoneyExchange_Click(object sender, EventArgs e)
        {
            Money_Exchange obj = new Money_Exchange();
            obj.Show();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            Simple_Calculator obj = new Simple_Calculator();
            obj.Show();
        }

        private void btnLotto649_Click(object sender, EventArgs e)
        {
            Lotto649 obj = new Lotto649();
            obj.Show();
        }

        private void btnLottoMax_Click(object sender, EventArgs e)
        {
            LottoMax obj = new LottoMax();
            obj.Show();
        }

        private void btnTempConvert_Click(object sender, EventArgs e)
        {
            Temperature obj = new Temperature();
            obj.Show();
        }
    }
}
