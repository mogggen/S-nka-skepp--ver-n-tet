namespace Sänka_skepp_över_nätet
{
    partial class FormKlient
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
            this.TbxAdress = new System.Windows.Forms.TextBox();
            this.TbxKlientPort = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnConnect = new System.Windows.Forms.Button();
            this.lblShips = new System.Windows.Forms.Label();
            this.btnStartaServer = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.TbxServerPort = new System.Windows.Forms.TextBox();
            this.tbxLog = new System.Windows.Forms.RichTextBox();
            this.btnRestart = new System.Windows.Forms.Button();
            this.lblyourTurn = new System.Windows.Forms.Label();
            this.lblOpponentTurn = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // TbxAdress
            // 
            this.TbxAdress.Location = new System.Drawing.Point(420, 27);
            this.TbxAdress.Name = "TbxAdress";
            this.TbxAdress.Size = new System.Drawing.Size(100, 20);
            this.TbxAdress.TabIndex = 2;
            this.TbxAdress.Text = "10.163.172.193";
            // 
            // TbxKlientPort
            // 
            this.TbxKlientPort.Location = new System.Drawing.Point(548, 27);
            this.TbxKlientPort.Name = "TbxKlientPort";
            this.TbxKlientPort.Size = new System.Drawing.Size(50, 20);
            this.TbxKlientPort.TabIndex = 1;
            this.TbxKlientPort.Text = "3";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label1.Location = new System.Drawing.Point(417, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "IPv4-Adress";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label2.Location = new System.Drawing.Point(545, 11);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Port 1";
            // 
            // btnConnect
            // 
            this.btnConnect.Enabled = false;
            this.btnConnect.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConnect.Location = new System.Drawing.Point(230, 11);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(142, 48);
            this.btnConnect.TabIndex = 4;
            this.btnConnect.Text = "Anslut klienten";
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Click += new System.EventHandler(this.BtnConnect_Click);
            // 
            // lblShips
            // 
            this.lblShips.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblShips.AutoSize = true;
            this.lblShips.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblShips.Location = new System.Drawing.Point(154, 394);
            this.lblShips.Name = "lblShips";
            this.lblShips.Size = new System.Drawing.Size(117, 13);
            this.lblShips.TabIndex = 6;
            this.lblShips.Text = "Skepp placerade: 0 / 0";
            // 
            // btnStartaServer
            // 
            this.btnStartaServer.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStartaServer.Location = new System.Drawing.Point(86, 11);
            this.btnStartaServer.Name = "btnStartaServer";
            this.btnStartaServer.Size = new System.Drawing.Size(125, 48);
            this.btnStartaServer.TabIndex = 3;
            this.btnStartaServer.Text = "StartaServer";
            this.btnStartaServer.UseVisualStyleBackColor = true;
            this.btnStartaServer.Click += new System.EventHandler(this.BtnStartaServer_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label3.Location = new System.Drawing.Point(18, 11);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(35, 13);
            this.label3.TabIndex = 9;
            this.label3.Text = "Port 2";
            // 
            // TbxServerPort
            // 
            this.TbxServerPort.Location = new System.Drawing.Point(21, 27);
            this.TbxServerPort.Name = "TbxServerPort";
            this.TbxServerPort.Size = new System.Drawing.Size(50, 20);
            this.TbxServerPort.TabIndex = 0;
            this.TbxServerPort.Text = "7";
            // 
            // tbxLog
            // 
            this.tbxLog.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.tbxLog.Location = new System.Drawing.Point(277, 359);
            this.tbxLog.Name = "tbxLog";
            this.tbxLog.ReadOnly = true;
            this.tbxLog.Size = new System.Drawing.Size(321, 48);
            this.tbxLog.TabIndex = 10;
            this.tbxLog.Text = "";
            // 
            // btnRestart
            // 
            this.btnRestart.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRestart.Location = new System.Drawing.Point(12, 359);
            this.btnRestart.Name = "btnRestart";
            this.btnRestart.Size = new System.Drawing.Size(136, 48);
            this.btnRestart.TabIndex = 5;
            this.btnRestart.Text = "Börja om";
            this.btnRestart.UseVisualStyleBackColor = true;
            this.btnRestart.Click += new System.EventHandler(this.Restart_Click);
            // 
            // lblyourTurn
            // 
            this.lblyourTurn.AutoSize = true;
            this.lblyourTurn.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblyourTurn.Location = new System.Drawing.Point(112, 66);
            this.lblyourTurn.Name = "lblyourTurn";
            this.lblyourTurn.Size = new System.Drawing.Size(52, 13);
            this.lblyourTurn.TabIndex = 12;
            this.lblyourTurn.Text = "your Turn";
            // 
            // lblOpponentTurn
            // 
            this.lblOpponentTurn.AutoSize = true;
            this.lblOpponentTurn.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblOpponentTurn.Location = new System.Drawing.Point(387, 66);
            this.lblOpponentTurn.Name = "lblOpponentTurn";
            this.lblOpponentTurn.Size = new System.Drawing.Size(79, 13);
            this.lblOpponentTurn.TabIndex = 13;
            this.lblOpponentTurn.Text = "Opponent Turn";
            // 
            // FormKlient
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Navy;
            this.ClientSize = new System.Drawing.Size(622, 419);
            this.Controls.Add(this.lblOpponentTurn);
            this.Controls.Add(this.lblyourTurn);
            this.Controls.Add(this.btnRestart);
            this.Controls.Add(this.tbxLog);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.TbxServerPort);
            this.Controls.Add(this.btnStartaServer);
            this.Controls.Add(this.lblShips);
            this.Controls.Add(this.btnConnect);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.TbxKlientPort);
            this.Controls.Add(this.TbxAdress);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormKlient";
            this.Text = "Sänka Skepp";
            this.Load += new System.EventHandler(this.FormKlient_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox TbxAdress;
        private System.Windows.Forms.TextBox TbxKlientPort;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Label lblShips;
        private System.Windows.Forms.Button btnStartaServer;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox TbxServerPort;
        private System.Windows.Forms.RichTextBox tbxLog;
        private System.Windows.Forms.Button btnRestart;
        private System.Windows.Forms.Label lblyourTurn;
        private System.Windows.Forms.Label lblOpponentTurn;
    }
}

