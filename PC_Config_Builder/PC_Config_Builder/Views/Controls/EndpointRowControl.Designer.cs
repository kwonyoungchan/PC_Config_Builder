namespace PC_Config_Builder.Views.Controls
{
    partial class EndpointRowControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 구성 요소 디자이너에서 생성한 코드

        private void InitializeComponent()
        {
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.chkLoopback = new System.Windows.Forms.CheckBox();
            this.lblIp = new System.Windows.Forms.Label();
            this.txtIpAddress = new System.Windows.Forms.TextBox();
            this.lblDirection = new System.Windows.Forms.Label();
            this.cmbDirection = new System.Windows.Forms.ComboBox();
            this.lblRecv = new System.Windows.Forms.Label();
            this.txtRecvPort = new System.Windows.Forms.TextBox();
            this.lblSend = new System.Windows.Forms.Label();
            this.txtSendPort = new System.Windows.Forms.TextBox();
            this.btnDelete = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblName.Location = new System.Drawing.Point(10, 15);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(42, 15);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Name:";
            // 
            // txtName
            // 
            this.txtName.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txtName.Location = new System.Drawing.Point(55, 12);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(100, 23);
            this.txtName.TabIndex = 1;
            this.txtName.TextChanged += new System.EventHandler(this.TxtName_TextChanged);
            // 
            // chkLoopback
            // 
            this.chkLoopback.AutoSize = true;
            this.chkLoopback.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chkLoopback.Location = new System.Drawing.Point(165, 14);
            this.chkLoopback.Name = "chkLoopback";
            this.chkLoopback.Size = new System.Drawing.Size(74, 19);
            this.chkLoopback.TabIndex = 2;
            this.chkLoopback.Text = "내부통신";
            this.chkLoopback.UseVisualStyleBackColor = true;
            this.chkLoopback.CheckedChanged += new System.EventHandler(this.ChkLoopback_CheckedChanged);
            // 
            // lblIp
            // 
            this.lblIp.AutoSize = true;
            this.lblIp.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblIp.Location = new System.Drawing.Point(245, 15);
            this.lblIp.Name = "lblIp";
            this.lblIp.Size = new System.Drawing.Size(20, 15);
            this.lblIp.TabIndex = 3;
            this.lblIp.Text = "IP:";
            // 
            // txtIpAddress
            // 
            this.txtIpAddress.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txtIpAddress.Location = new System.Drawing.Point(270, 12);
            this.txtIpAddress.Name = "txtIpAddress";
            this.txtIpAddress.Size = new System.Drawing.Size(120, 23);
            this.txtIpAddress.TabIndex = 4;
            this.txtIpAddress.TextChanged += new System.EventHandler(this.TxtIpAddress_TextChanged);
            this.txtIpAddress.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TxtIpAddress_KeyPress);
            // 
            // lblDirection
            // 
            this.lblDirection.AutoSize = true;
            this.lblDirection.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblDirection.Location = new System.Drawing.Point(10, 50);
            this.lblDirection.Name = "lblDirection";
            this.lblDirection.Size = new System.Drawing.Size(34, 15);
            this.lblDirection.TabIndex = 5;
            this.lblDirection.Text = "방향:";
            // 
            // cmbDirection
            // 
            this.cmbDirection.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDirection.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cmbDirection.FormattingEnabled = true;
            this.cmbDirection.Items.AddRange(new object[] {
            "양방향 (Tx/Rx)",
            "단방향 (Tx Only)"});
            this.cmbDirection.Location = new System.Drawing.Point(55, 47);
            this.cmbDirection.Name = "cmbDirection";
            this.cmbDirection.Size = new System.Drawing.Size(120, 23);
            this.cmbDirection.TabIndex = 6;
            this.cmbDirection.SelectedIndexChanged += new System.EventHandler(this.CmbDirection_SelectedIndexChanged);
            // 
            // lblRecv
            // 
            this.lblRecv.AutoSize = true;
            this.lblRecv.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblRecv.Location = new System.Drawing.Point(190, 50);
            this.lblRecv.Name = "lblRecv";
            this.lblRecv.Size = new System.Drawing.Size(35, 15);
            this.lblRecv.TabIndex = 7;
            this.lblRecv.Text = "Recv:";
            // 
            // txtRecvPort
            // 
            this.txtRecvPort.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txtRecvPort.Location = new System.Drawing.Point(230, 47);
            this.txtRecvPort.Name = "txtRecvPort";
            this.txtRecvPort.Size = new System.Drawing.Size(60, 23);
            this.txtRecvPort.TabIndex = 8;
            this.txtRecvPort.TextChanged += new System.EventHandler(this.TxtRecvPort_TextChanged);
            this.txtRecvPort.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.PortTextBox_KeyPress);
            // 
            // lblSend
            // 
            this.lblSend.AutoSize = true;
            this.lblSend.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblSend.Location = new System.Drawing.Point(295, 50);
            this.lblSend.Name = "lblSend";
            this.lblSend.Size = new System.Drawing.Size(37, 15);
            this.lblSend.TabIndex = 9;
            this.lblSend.Text = "Send:";
            // 
            // txtSendPort
            // 
            this.txtSendPort.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txtSendPort.Location = new System.Drawing.Point(335, 47);
            this.txtSendPort.Name = "txtSendPort";
            this.txtSendPort.Size = new System.Drawing.Size(60, 23);
            this.txtSendPort.TabIndex = 10;
            this.txtSendPort.TextChanged += new System.EventHandler(this.TxtSendPort_TextChanged);
            this.txtSendPort.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.PortTextBox_KeyPress);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.DimGray;
            this.btnDelete.Location = new System.Drawing.Point(415, 27);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(30, 30);
            this.btnDelete.TabIndex = 11;
            this.btnDelete.Text = "X";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.BtnDelete_Click);
            // 
            // EndpointRowControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.txtSendPort);
            this.Controls.Add(this.lblSend);
            this.Controls.Add(this.txtRecvPort);
            this.Controls.Add(this.lblRecv);
            this.Controls.Add(this.cmbDirection);
            this.Controls.Add(this.lblDirection);
            this.Controls.Add(this.txtIpAddress);
            this.Controls.Add(this.lblIp);
            this.Controls.Add(this.chkLoopback);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblName);
            this.Margin = new System.Windows.Forms.Padding(3, 3, 3, 8);
            this.Name = "EndpointRowControl";
            this.Size = new System.Drawing.Size(460, 85);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.CheckBox chkLoopback;
        private System.Windows.Forms.Label lblIp;
        private System.Windows.Forms.TextBox txtIpAddress;
        private System.Windows.Forms.Label lblDirection;
        private System.Windows.Forms.ComboBox cmbDirection;
        private System.Windows.Forms.Label lblRecv;
        private System.Windows.Forms.TextBox txtRecvPort;
        private System.Windows.Forms.Label lblSend;
        private System.Windows.Forms.TextBox txtSendPort;
        private System.Windows.Forms.Button btnDelete;
    }
}