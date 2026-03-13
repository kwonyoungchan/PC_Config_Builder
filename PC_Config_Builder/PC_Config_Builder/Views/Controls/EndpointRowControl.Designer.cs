namespace PC_Config_Builder.Views.Controls
{
    partial class EndpointRowControl
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.chkLoopback = new System.Windows.Forms.CheckBox();
            this.lblIp = new System.Windows.Forms.Label();
            this.txtIpAddress = new System.Windows.Forms.TextBox();
            this.lblDirection = new System.Windows.Forms.Label();
            this.cmbDirection = new System.Windows.Forms.ComboBox();
            this.lblProtocol = new System.Windows.Forms.Label();
            this.cmbProtocol = new System.Windows.Forms.ComboBox();
            this.lblRecv = new System.Windows.Forms.Label();
            this.txtRecvPort = new System.Windows.Forms.TextBox();
            this.lblSend = new System.Windows.Forms.Label();
            this.txtSendPort = new System.Windows.Forms.TextBox();
            this.btnDelete = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // lblName & txtName
            this.lblName.AutoSize = true; this.lblName.Location = new System.Drawing.Point(10, 15); this.lblName.Text = "Name:";
            this.txtName.Location = new System.Drawing.Point(55, 12); this.txtName.Size = new System.Drawing.Size(90, 21);
            this.txtName.TextChanged += new System.EventHandler(this.TxtName_TextChanged);

            // chkLoopback
            this.chkLoopback.AutoSize = true; this.chkLoopback.Location = new System.Drawing.Point(155, 14); this.chkLoopback.Text = "내부통신";
            this.chkLoopback.CheckedChanged += new System.EventHandler(this.ChkLoopback_CheckedChanged);

            // lblIp & txtIpAddress
            this.lblIp.AutoSize = true; this.lblIp.Location = new System.Drawing.Point(235, 15); this.lblIp.Text = "IP:";
            this.txtIpAddress.Location = new System.Drawing.Point(255, 12); this.txtIpAddress.Size = new System.Drawing.Size(110, 21);
            this.txtIpAddress.TextChanged += new System.EventHandler(this.TxtIpAddress_TextChanged);

            // lblProtocol & cmbProtocol (NEW)
            this.lblProtocol.AutoSize = true; this.lblProtocol.Location = new System.Drawing.Point(375, 15); this.lblProtocol.Text = "Type:";
            this.cmbProtocol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProtocol.Items.AddRange(new object[] { "UDP", "TCP" });
            this.cmbProtocol.Location = new System.Drawing.Point(415, 12); this.cmbProtocol.Size = new System.Drawing.Size(60, 20);
            this.cmbProtocol.SelectedIndexChanged += new System.EventHandler(this.CmbProtocol_SelectedIndexChanged);

            // lblDirection & cmbDirection
            this.lblDirection.AutoSize = true; this.lblDirection.Location = new System.Drawing.Point(10, 50); this.lblDirection.Text = "방향:";
            this.cmbDirection.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDirection.Items.AddRange(new object[] { "양방향 (Tx/Rx)", "단방향 (Tx Only)" });
            this.cmbDirection.Location = new System.Drawing.Point(55, 47); this.cmbDirection.Size = new System.Drawing.Size(120, 20);
            this.cmbDirection.SelectedIndexChanged += new System.EventHandler(this.CmbDirection_SelectedIndexChanged);

            // lblRecv & txtRecvPort
            this.lblRecv.AutoSize = true; this.lblRecv.Location = new System.Drawing.Point(190, 50); this.lblRecv.Text = "Recv:";
            this.txtRecvPort.Location = new System.Drawing.Point(230, 47); this.txtRecvPort.Size = new System.Drawing.Size(50, 21);
            this.txtRecvPort.TextChanged += new System.EventHandler(this.TxtRecvPort_TextChanged);

            // lblSend & txtSendPort
            this.lblSend.AutoSize = true; this.lblSend.Location = new System.Drawing.Point(295, 50); this.lblSend.Text = "Send:";
            this.txtSendPort.Location = new System.Drawing.Point(335, 47); this.txtSendPort.Size = new System.Drawing.Size(50, 21);
            this.txtSendPort.TextChanged += new System.EventHandler(this.TxtSendPort_TextChanged);

            // btnDelete
            this.btnDelete.BackColor = System.Drawing.Color.Crimson; this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.Location = new System.Drawing.Point(490, 27); this.btnDelete.Size = new System.Drawing.Size(30, 30);
            this.btnDelete.Text = "X"; this.btnDelete.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.btnDelete.Click += new System.EventHandler(this.BtnDelete_Click);

            // EndpointRowControl
            this.BackColor = System.Drawing.Color.White; this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.cmbProtocol); this.Controls.Add(this.lblProtocol);
            this.Controls.Add(this.btnDelete); this.Controls.Add(this.txtSendPort); this.Controls.Add(this.lblSend);
            this.Controls.Add(this.txtRecvPort); this.Controls.Add(this.lblRecv); this.Controls.Add(this.cmbDirection);
            this.Controls.Add(this.lblDirection); this.Controls.Add(this.txtIpAddress); this.Controls.Add(this.lblIp);
            this.Controls.Add(this.chkLoopback); this.Controls.Add(this.txtName); this.Controls.Add(this.lblName);
            this.Size = new System.Drawing.Size(530, 85); this.Margin = new System.Windows.Forms.Padding(3, 3, 3, 8);
            this.ResumeLayout(false); this.PerformLayout();
        }
        private System.Windows.Forms.Label lblName, lblIp, lblDirection, lblRecv, lblSend, lblProtocol;
        private System.Windows.Forms.TextBox txtName, txtIpAddress, txtRecvPort, txtSendPort;
        private System.Windows.Forms.CheckBox chkLoopback;
        private System.Windows.Forms.ComboBox cmbDirection, cmbProtocol;
        private System.Windows.Forms.Button btnDelete;
    }
}