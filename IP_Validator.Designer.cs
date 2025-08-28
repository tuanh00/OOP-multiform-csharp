namespace Project
{
    partial class IP_Validator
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtv4 = new System.Windows.Forms.TextBox();
            this.txtv6 = new System.Windows.Forms.TextBox();
            this.btnValidateIP = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnReadDisplay = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.lblCurrentDate = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(245, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(87, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Today:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(53, 101);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(229, 29);
            this.label2.TabIndex = 1;
            this.label2.Text = "Enter IP v4 Address:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(53, 164);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(229, 29);
            this.label3.TabIndex = 2;
            this.label3.Text = "Enter IP v6 Address:";
            // 
            // txtv4
            // 
            this.txtv4.Location = new System.Drawing.Point(318, 104);
            this.txtv4.Name = "txtv4";
            this.txtv4.Size = new System.Drawing.Size(282, 26);
            this.txtv4.TabIndex = 0;
            // 
            // txtv6
            // 
            this.txtv6.Location = new System.Drawing.Point(318, 164);
            this.txtv6.Name = "txtv6";
            this.txtv6.Size = new System.Drawing.Size(282, 26);
            this.txtv6.TabIndex = 1;
            // 
            // btnValidateIP
            // 
            this.btnValidateIP.Location = new System.Drawing.Point(121, 262);
            this.btnValidateIP.Name = "btnValidateIP";
            this.btnValidateIP.Size = new System.Drawing.Size(109, 40);
            this.btnValidateIP.TabIndex = 2;
            this.btnValidateIP.Text = "Validate IP";
            this.btnValidateIP.UseVisualStyleBackColor = true;
            this.btnValidateIP.Click += new System.EventHandler(this.btnValidateIP_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(294, 235);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(109, 40);
            this.btnReset.TabIndex = 4;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnReadDisplay
            // 
            this.btnReadDisplay.Location = new System.Drawing.Point(271, 294);
            this.btnReadDisplay.Name = "btnReadDisplay";
            this.btnReadDisplay.Size = new System.Drawing.Size(150, 40);
            this.btnReadDisplay.TabIndex = 3;
            this.btnReadDisplay.Text = "Read and display";
            this.btnReadDisplay.UseVisualStyleBackColor = true;
            this.btnReadDisplay.Click += new System.EventHandler(this.btnReadDisplay_Click);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(489, 262);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(109, 40);
            this.btnExit.TabIndex = 5;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // lblCurrentDate
            // 
            this.lblCurrentDate.AutoSize = true;
            this.lblCurrentDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrentDate.Location = new System.Drawing.Point(342, 33);
            this.lblCurrentDate.Name = "lblCurrentDate";
            this.lblCurrentDate.Size = new System.Drawing.Size(79, 29);
            this.lblCurrentDate.TabIndex = 6;
            this.lblCurrentDate.Text = "label4";
            // 
            // IP_Validator
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(672, 378);
            this.Controls.Add(this.lblCurrentDate);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnReadDisplay);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnValidateIP);
            this.Controls.Add(this.txtv6);
            this.Controls.Add(this.txtv4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "IP_Validator";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "IP-Validator + Huynh Tu Anh Chau";
            this.Load += new System.EventHandler(this.IP_Validator_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtv4;
        private System.Windows.Forms.TextBox txtv6;
        private System.Windows.Forms.Button btnValidateIP;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnReadDisplay;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label lblCurrentDate;
    }
}