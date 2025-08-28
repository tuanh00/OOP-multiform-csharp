namespace Project
{
    partial class Money_Exchange
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Money_Exchange));
            this.rdbCAD = new System.Windows.Forms.RadioButton();
            this.rdbUSD = new System.Windows.Forms.RadioButton();
            this.rdbEUR = new System.Windows.Forms.RadioButton();
            this.rdbGBP = new System.Windows.Forms.RadioButton();
            this.rdbVND = new System.Windows.Forms.RadioButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.txtMoneySource = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtToPESO = new System.Windows.Forms.TextBox();
            this.pictureBox11 = new System.Windows.Forms.PictureBox();
            this.pictureBox10 = new System.Windows.Forms.PictureBox();
            this.pictureBox9 = new System.Windows.Forms.PictureBox();
            this.pictureBox8 = new System.Windows.Forms.PictureBox();
            this.pictureBox7 = new System.Windows.Forms.PictureBox();
            this.pictureBox6 = new System.Windows.Forms.PictureBox();
            this.txtToVND = new System.Windows.Forms.TextBox();
            this.txtToGBP = new System.Windows.Forms.TextBox();
            this.txtToEUR = new System.Windows.Forms.TextBox();
            this.txtToUSD = new System.Windows.Forms.TextBox();
            this.txtToCAD = new System.Windows.Forms.TextBox();
            this.btnConvertMoney = new System.Windows.Forms.Button();
            this.btnReadandDisplay = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox11)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox10)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox9)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).BeginInit();
            this.SuspendLayout();
            // 
            // rdbCAD
            // 
            this.rdbCAD.AutoSize = true;
            this.rdbCAD.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbCAD.Location = new System.Drawing.Point(25, 46);
            this.rdbCAD.Name = "rdbCAD";
            this.rdbCAD.Size = new System.Drawing.Size(87, 33);
            this.rdbCAD.TabIndex = 0;
            this.rdbCAD.TabStop = true;
            this.rdbCAD.Text = "CAD";
            this.rdbCAD.UseVisualStyleBackColor = true;
            this.rdbCAD.CheckedChanged += new System.EventHandler(this.rdbCAD_CheckedChanged);
            // 
            // rdbUSD
            // 
            this.rdbUSD.AutoSize = true;
            this.rdbUSD.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbUSD.Location = new System.Drawing.Point(24, 114);
            this.rdbUSD.Name = "rdbUSD";
            this.rdbUSD.Size = new System.Drawing.Size(88, 33);
            this.rdbUSD.TabIndex = 1;
            this.rdbUSD.TabStop = true;
            this.rdbUSD.Text = "USD";
            this.rdbUSD.UseVisualStyleBackColor = true;
            this.rdbUSD.CheckedChanged += new System.EventHandler(this.rdbUSD_CheckedChanged);
            // 
            // rdbEUR
            // 
            this.rdbEUR.AutoSize = true;
            this.rdbEUR.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbEUR.Location = new System.Drawing.Point(24, 182);
            this.rdbEUR.Name = "rdbEUR";
            this.rdbEUR.Size = new System.Drawing.Size(88, 33);
            this.rdbEUR.TabIndex = 2;
            this.rdbEUR.TabStop = true;
            this.rdbEUR.Text = "EUR";
            this.rdbEUR.UseVisualStyleBackColor = true;
            this.rdbEUR.CheckedChanged += new System.EventHandler(this.rdbEUR_CheckedChanged);
            // 
            // rdbGBP
            // 
            this.rdbGBP.AutoSize = true;
            this.rdbGBP.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbGBP.Location = new System.Drawing.Point(24, 246);
            this.rdbGBP.Name = "rdbGBP";
            this.rdbGBP.Size = new System.Drawing.Size(88, 33);
            this.rdbGBP.TabIndex = 3;
            this.rdbGBP.TabStop = true;
            this.rdbGBP.Text = "GBP";
            this.rdbGBP.UseVisualStyleBackColor = true;
            this.rdbGBP.CheckedChanged += new System.EventHandler(this.rdbGBP_CheckedChanged);
            // 
            // rdbVND
            // 
            this.rdbVND.AutoSize = true;
            this.rdbVND.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbVND.Location = new System.Drawing.Point(24, 317);
            this.rdbVND.Name = "rdbVND";
            this.rdbVND.Size = new System.Drawing.Size(88, 33);
            this.rdbVND.TabIndex = 4;
            this.rdbVND.TabStop = true;
            this.rdbVND.Text = "VND";
            this.rdbVND.UseVisualStyleBackColor = true;
            this.rdbVND.CheckedChanged += new System.EventHandler(this.rdbVND_CheckedChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.pictureBox5);
            this.groupBox1.Controls.Add(this.pictureBox4);
            this.groupBox1.Controls.Add(this.pictureBox3);
            this.groupBox1.Controls.Add(this.pictureBox2);
            this.groupBox1.Controls.Add(this.pictureBox1);
            this.groupBox1.Controls.Add(this.txtMoneySource);
            this.groupBox1.Controls.Add(this.rdbCAD);
            this.groupBox1.Controls.Add(this.rdbVND);
            this.groupBox1.Controls.Add(this.rdbUSD);
            this.groupBox1.Controls.Add(this.rdbGBP);
            this.groupBox1.Controls.Add(this.rdbEUR);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(22, 32);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(233, 444);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "From";
            // 
            // pictureBox5
            // 
            this.pictureBox5.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox5.Image")));
            this.pictureBox5.Location = new System.Drawing.Point(118, 300);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(100, 50);
            this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox5.TabIndex = 14;
            this.pictureBox5.TabStop = false;
            // 
            // pictureBox4
            // 
            this.pictureBox4.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox4.Image")));
            this.pictureBox4.Location = new System.Drawing.Point(120, 231);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(100, 50);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox4.TabIndex = 13;
            this.pictureBox4.TabStop = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox3.Image")));
            this.pictureBox3.Location = new System.Drawing.Point(120, 165);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(100, 50);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox3.TabIndex = 12;
            this.pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(118, 97);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(100, 50);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 11;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(118, 34);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(100, 50);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 10;
            this.pictureBox1.TabStop = false;
            // 
            // txtMoneySource
            // 
            this.txtMoneySource.Location = new System.Drawing.Point(25, 389);
            this.txtMoneySource.Name = "txtMoneySource";
            this.txtMoneySource.Size = new System.Drawing.Size(193, 35);
            this.txtMoneySource.TabIndex = 5;
            this.txtMoneySource.Text = "0";
            this.txtMoneySource.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtToPESO);
            this.groupBox2.Controls.Add(this.pictureBox11);
            this.groupBox2.Controls.Add(this.pictureBox10);
            this.groupBox2.Controls.Add(this.pictureBox9);
            this.groupBox2.Controls.Add(this.pictureBox8);
            this.groupBox2.Controls.Add(this.pictureBox7);
            this.groupBox2.Controls.Add(this.pictureBox6);
            this.groupBox2.Controls.Add(this.txtToVND);
            this.groupBox2.Controls.Add(this.txtToGBP);
            this.groupBox2.Controls.Add(this.txtToEUR);
            this.groupBox2.Controls.Add(this.txtToUSD);
            this.groupBox2.Controls.Add(this.txtToCAD);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(287, 152);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(626, 324);
            this.groupBox2.TabIndex = 6;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "To";
            // 
            // txtToPESO
            // 
            this.txtToPESO.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtToPESO.Location = new System.Drawing.Point(450, 132);
            this.txtToPESO.Name = "txtToPESO";
            this.txtToPESO.ReadOnly = true;
            this.txtToPESO.Size = new System.Drawing.Size(157, 35);
            this.txtToPESO.TabIndex = 17;
            this.txtToPESO.TabStop = false;
            this.txtToPESO.Text = "0";
            this.txtToPESO.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // pictureBox11
            // 
            this.pictureBox11.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox11.Image")));
            this.pictureBox11.Location = new System.Drawing.Point(327, 117);
            this.pictureBox11.Name = "pictureBox11";
            this.pictureBox11.Size = new System.Drawing.Size(100, 65);
            this.pictureBox11.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox11.TabIndex = 16;
            this.pictureBox11.TabStop = false;
            // 
            // pictureBox10
            // 
            this.pictureBox10.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox10.Image")));
            this.pictureBox10.Location = new System.Drawing.Point(327, 53);
            this.pictureBox10.Name = "pictureBox10";
            this.pictureBox10.Size = new System.Drawing.Size(100, 50);
            this.pictureBox10.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox10.TabIndex = 15;
            this.pictureBox10.TabStop = false;
            // 
            // pictureBox9
            // 
            this.pictureBox9.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox9.Image")));
            this.pictureBox9.Location = new System.Drawing.Point(17, 251);
            this.pictureBox9.Name = "pictureBox9";
            this.pictureBox9.Size = new System.Drawing.Size(100, 50);
            this.pictureBox9.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox9.TabIndex = 15;
            this.pictureBox9.TabStop = false;
            // 
            // pictureBox8
            // 
            this.pictureBox8.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox8.Image")));
            this.pictureBox8.Location = new System.Drawing.Point(17, 188);
            this.pictureBox8.Name = "pictureBox8";
            this.pictureBox8.Size = new System.Drawing.Size(100, 50);
            this.pictureBox8.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox8.TabIndex = 15;
            this.pictureBox8.TabStop = false;
            // 
            // pictureBox7
            // 
            this.pictureBox7.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox7.Image")));
            this.pictureBox7.Location = new System.Drawing.Point(17, 117);
            this.pictureBox7.Name = "pictureBox7";
            this.pictureBox7.Size = new System.Drawing.Size(100, 50);
            this.pictureBox7.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox7.TabIndex = 15;
            this.pictureBox7.TabStop = false;
            // 
            // pictureBox6
            // 
            this.pictureBox6.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox6.Image")));
            this.pictureBox6.Location = new System.Drawing.Point(17, 53);
            this.pictureBox6.Name = "pictureBox6";
            this.pictureBox6.Size = new System.Drawing.Size(100, 50);
            this.pictureBox6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox6.TabIndex = 15;
            this.pictureBox6.TabStop = false;
            // 
            // txtToVND
            // 
            this.txtToVND.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtToVND.Location = new System.Drawing.Point(450, 68);
            this.txtToVND.Name = "txtToVND";
            this.txtToVND.ReadOnly = true;
            this.txtToVND.Size = new System.Drawing.Size(157, 35);
            this.txtToVND.TabIndex = 4;
            this.txtToVND.TabStop = false;
            this.txtToVND.Text = "0";
            this.txtToVND.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtToGBP
            // 
            this.txtToGBP.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtToGBP.Location = new System.Drawing.Point(146, 266);
            this.txtToGBP.Name = "txtToGBP";
            this.txtToGBP.ReadOnly = true;
            this.txtToGBP.Size = new System.Drawing.Size(157, 35);
            this.txtToGBP.TabIndex = 3;
            this.txtToGBP.TabStop = false;
            this.txtToGBP.Text = "0";
            this.txtToGBP.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtToEUR
            // 
            this.txtToEUR.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtToEUR.Location = new System.Drawing.Point(146, 203);
            this.txtToEUR.Name = "txtToEUR";
            this.txtToEUR.ReadOnly = true;
            this.txtToEUR.Size = new System.Drawing.Size(157, 35);
            this.txtToEUR.TabIndex = 2;
            this.txtToEUR.TabStop = false;
            this.txtToEUR.Text = "0";
            this.txtToEUR.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtToUSD
            // 
            this.txtToUSD.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtToUSD.Location = new System.Drawing.Point(146, 132);
            this.txtToUSD.Name = "txtToUSD";
            this.txtToUSD.ReadOnly = true;
            this.txtToUSD.Size = new System.Drawing.Size(157, 35);
            this.txtToUSD.TabIndex = 1;
            this.txtToUSD.TabStop = false;
            this.txtToUSD.Text = "0";
            this.txtToUSD.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtToCAD
            // 
            this.txtToCAD.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtToCAD.Location = new System.Drawing.Point(146, 68);
            this.txtToCAD.Name = "txtToCAD";
            this.txtToCAD.ReadOnly = true;
            this.txtToCAD.Size = new System.Drawing.Size(157, 35);
            this.txtToCAD.TabIndex = 0;
            this.txtToCAD.TabStop = false;
            this.txtToCAD.Text = "0";
            this.txtToCAD.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnConvertMoney
            // 
            this.btnConvertMoney.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConvertMoney.Location = new System.Drawing.Point(41, 496);
            this.btnConvertMoney.Name = "btnConvertMoney";
            this.btnConvertMoney.Size = new System.Drawing.Size(199, 97);
            this.btnConvertMoney.TabIndex = 6;
            this.btnConvertMoney.Text = "&Convert from (choose a country)";
            this.btnConvertMoney.UseVisualStyleBackColor = true;
            this.btnConvertMoney.Click += new System.EventHandler(this.btnConvertMoney_Click);
            // 
            // btnReadandDisplay
            // 
            this.btnReadandDisplay.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReadandDisplay.Location = new System.Drawing.Point(419, 496);
            this.btnReadandDisplay.Name = "btnReadandDisplay";
            this.btnReadandDisplay.Size = new System.Drawing.Size(157, 97);
            this.btnReadandDisplay.TabIndex = 7;
            this.btnReadandDisplay.Text = "&Read and Display the Text File";
            this.btnReadandDisplay.UseVisualStyleBackColor = true;
            this.btnReadandDisplay.Click += new System.EventHandler(this.btnReadandDisplay_Click);
            // 
            // btnExit
            // 
            this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.Location = new System.Drawing.Point(786, 524);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(121, 41);
            this.btnExit.TabIndex = 8;
            this.btnExit.Text = "E&xit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // Money_Exchange
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(972, 643);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnReadandDisplay);
            this.Controls.Add(this.btnConvertMoney);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "Money_Exchange";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MoneyExchange + Huynh Tu Anh Chau";
            this.Load += new System.EventHandler(this.MoneyExchange_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox11)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox10)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox9)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.RadioButton rdbCAD;
        private System.Windows.Forms.RadioButton rdbUSD;
        private System.Windows.Forms.RadioButton rdbEUR;
        private System.Windows.Forms.RadioButton rdbGBP;
        private System.Windows.Forms.RadioButton rdbVND;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtMoneySource;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtToVND;
        private System.Windows.Forms.TextBox txtToGBP;
        private System.Windows.Forms.TextBox txtToEUR;
        private System.Windows.Forms.TextBox txtToUSD;
        private System.Windows.Forms.TextBox txtToCAD;
        private System.Windows.Forms.Button btnConvertMoney;
        private System.Windows.Forms.Button btnReadandDisplay;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.PictureBox pictureBox5;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox10;
        private System.Windows.Forms.PictureBox pictureBox9;
        private System.Windows.Forms.PictureBox pictureBox8;
        private System.Windows.Forms.PictureBox pictureBox7;
        private System.Windows.Forms.PictureBox pictureBox6;
        private System.Windows.Forms.TextBox txtToPESO;
        private System.Windows.Forms.PictureBox pictureBox11;
    }
}