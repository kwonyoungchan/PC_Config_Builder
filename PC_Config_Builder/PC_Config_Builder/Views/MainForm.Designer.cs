namespace PC_Config_Builder.Views
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.tsmiFile = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiSave = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiBuild = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiValidate = new System.Windows.Forms.ToolStripMenuItem();
            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.splitWorkspace = new System.Windows.Forms.SplitContainer();
            this.flpLeft = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.pnlPcEdit = new System.Windows.Forms.Panel();
            this.lblPcDesc = new System.Windows.Forms.Label();
            this.txtPcDesc = new System.Windows.Forms.TextBox();
            this.lblPcPropsTitle = new System.Windows.Forms.Label();
            this.lblPcName = new System.Windows.Forms.Label();
            this.txtPcName = new System.Windows.Forms.TextBox();
            this.lblPcIp = new System.Windows.Forms.Label();
            this.txtPcIp = new System.Windows.Forms.TextBox();
            this.flpEndpoints = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAddEndpoint = new System.Windows.Forms.Button();
            this.pnlGroupEdit = new System.Windows.Forms.Panel();
            this.lblGroupPropsTitle = new System.Windows.Forms.Label();
            this.lblGroupName = new System.Windows.Forms.Label();
            this.txtGroupName = new System.Windows.Forms.TextBox();
            this.lblGroupDesc = new System.Windows.Forms.Label();
            this.txtGroupDesc = new System.Windows.Forms.TextBox();
            this.lblGroupColor = new System.Windows.Forms.Label();
            this.btnGroupColor = new System.Windows.Forms.Button();
            this.rtbLog = new System.Windows.Forms.RichTextBox();
            this.pnlLogTop = new System.Windows.Forms.Panel();
            this.btnQuickBuild = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitWorkspace)).BeginInit();
            this.splitWorkspace.Panel1.SuspendLayout();
            this.splitWorkspace.Panel2.SuspendLayout();
            this.splitWorkspace.SuspendLayout();
            this.pnlRight.SuspendLayout();
            this.pnlPcEdit.SuspendLayout();
            this.pnlGroupEdit.SuspendLayout();
            this.pnlLogTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiFile,
            this.tsmiValidate});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1280, 24);
            this.menuStrip1.TabIndex = 1;
            // 
            // tsmiFile
            // 
            this.tsmiFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiSave,
            this.tsmiBuild});
            this.tsmiFile.Name = "tsmiFile";
            this.tsmiFile.Size = new System.Drawing.Size(57, 20);
            this.tsmiFile.Text = "파일(F)";
            // 
            // tsmiSave
            // 
            this.tsmiSave.Name = "tsmiSave";
            this.tsmiSave.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.tsmiSave.Size = new System.Drawing.Size(206, 22);
            this.tsmiSave.Text = "임시 저장 (Save)";
            this.tsmiSave.Click += new System.EventHandler(this.TsmiSave_Click);
            // 
            // tsmiBuild
            // 
            this.tsmiBuild.Name = "tsmiBuild";
            this.tsmiBuild.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.B)));
            this.tsmiBuild.Size = new System.Drawing.Size(206, 22);
            this.tsmiBuild.Text = "최종 빌드 (Build)";
            this.tsmiBuild.Click += new System.EventHandler(this.TsmiBuild_Click);
            // 
            // tsmiValidate
            // 
            this.tsmiValidate.Name = "tsmiValidate";
            this.tsmiValidate.ShortcutKeys = System.Windows.Forms.Keys.F5;
            this.tsmiValidate.Size = new System.Drawing.Size(92, 20);
            this.tsmiValidate.Text = "연결 검증(F5)";
            this.tsmiValidate.Click += new System.EventHandler(this.TsmiValidate_Click);
            // 
            // splitMain
            // 
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.Location = new System.Drawing.Point(0, 24);
            this.splitMain.Name = "splitMain";
            this.splitMain.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitMain.Panel1
            // 
            this.splitMain.Panel1.Controls.Add(this.splitWorkspace);
            // 
            // splitMain.Panel2
            // 
            this.splitMain.Panel2.Controls.Add(this.rtbLog);
            this.splitMain.Panel2.Controls.Add(this.pnlLogTop);
            this.splitMain.Size = new System.Drawing.Size(1280, 776);
            this.splitMain.SplitterDistance = 550;
            this.splitMain.TabIndex = 0;
            // 
            // splitWorkspace
            // 
            this.splitWorkspace.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitWorkspace.Location = new System.Drawing.Point(0, 0);
            this.splitWorkspace.Name = "splitWorkspace";
            // 
            // splitWorkspace.Panel1
            // 
            this.splitWorkspace.Panel1.Controls.Add(this.flpLeft);
            // 
            // splitWorkspace.Panel2
            // 
            this.splitWorkspace.Panel2.Controls.Add(this.pnlRight);
            this.splitWorkspace.Panel2MinSize = 600;
            this.splitWorkspace.Size = new System.Drawing.Size(1280, 550);
            this.splitWorkspace.SplitterDistance = 676;
            this.splitWorkspace.TabIndex = 0;
            // 
            // flpLeft
            // 
            this.flpLeft.AutoScroll = true;
            this.flpLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.flpLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpLeft.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpLeft.Location = new System.Drawing.Point(0, 0);
            this.flpLeft.Name = "flpLeft";
            this.flpLeft.Padding = new System.Windows.Forms.Padding(10);
            this.flpLeft.Size = new System.Drawing.Size(676, 550);
            this.flpLeft.TabIndex = 0;
            this.flpLeft.WrapContents = false;
            // 
            // pnlRight
            // 
            this.pnlRight.BackColor = System.Drawing.Color.White;
            this.pnlRight.Controls.Add(this.pnlPcEdit);
            this.pnlRight.Controls.Add(this.pnlGroupEdit);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Location = new System.Drawing.Point(0, 0);
            this.pnlRight.MinimumSize = new System.Drawing.Size(600, 0);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(600, 550);
            this.pnlRight.TabIndex = 0;
            // 
            // pnlPcEdit
            // 
            this.pnlPcEdit.Controls.Add(this.lblPcDesc);
            this.pnlPcEdit.Controls.Add(this.txtPcDesc);
            this.pnlPcEdit.Controls.Add(this.lblPcPropsTitle);
            this.pnlPcEdit.Controls.Add(this.lblPcName);
            this.pnlPcEdit.Controls.Add(this.txtPcName);
            this.pnlPcEdit.Controls.Add(this.lblPcIp);
            this.pnlPcEdit.Controls.Add(this.txtPcIp);
            this.pnlPcEdit.Controls.Add(this.flpEndpoints);
            this.pnlPcEdit.Controls.Add(this.btnAddEndpoint);
            this.pnlPcEdit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPcEdit.Location = new System.Drawing.Point(0, 0);
            this.pnlPcEdit.Name = "pnlPcEdit";
            this.pnlPcEdit.Size = new System.Drawing.Size(600, 550);
            this.pnlPcEdit.TabIndex = 0;
            this.pnlPcEdit.Visible = false;
            // 
            // lblPcDesc
            // 
            this.lblPcDesc.AutoSize = true;
            this.lblPcDesc.Location = new System.Drawing.Point(20, 135);
            this.lblPcDesc.Name = "lblPcDesc";
            this.lblPcDesc.Size = new System.Drawing.Size(50, 12);
            this.lblPcDesc.TabIndex = 0;
            this.lblPcDesc.Text = "PC 설명";
            // 
            // txtPcDesc
            // 
            this.txtPcDesc.Location = new System.Drawing.Point(85, 132);
            this.txtPcDesc.Name = "txtPcDesc";
            this.txtPcDesc.Size = new System.Drawing.Size(350, 21);
            this.txtPcDesc.TabIndex = 1;
            this.txtPcDesc.TextChanged += new System.EventHandler(this.TxtPcDesc_TextChanged);
            // 
            // lblPcPropsTitle
            // 
            this.lblPcPropsTitle.AutoSize = true;
            this.lblPcPropsTitle.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.lblPcPropsTitle.Location = new System.Drawing.Point(20, 20);
            this.lblPcPropsTitle.Name = "lblPcPropsTitle";
            this.lblPcPropsTitle.Size = new System.Drawing.Size(126, 25);
            this.lblPcPropsTitle.TabIndex = 2;
            this.lblPcPropsTitle.Text = "PC 상세 설정";
            // 
            // lblPcName
            // 
            this.lblPcName.AutoSize = true;
            this.lblPcName.Location = new System.Drawing.Point(20, 65);
            this.lblPcName.Name = "lblPcName";
            this.lblPcName.Size = new System.Drawing.Size(50, 12);
            this.lblPcName.TabIndex = 3;
            this.lblPcName.Text = "PC 이름";
            // 
            // txtPcName
            // 
            this.txtPcName.Location = new System.Drawing.Point(85, 62);
            this.txtPcName.Name = "txtPcName";
            this.txtPcName.Size = new System.Drawing.Size(200, 21);
            this.txtPcName.TabIndex = 4;
            this.txtPcName.TextChanged += new System.EventHandler(this.TxtPcName_TextChanged);
            // 
            // lblPcIp
            // 
            this.lblPcIp.AutoSize = true;
            this.lblPcIp.Location = new System.Drawing.Point(20, 100);
            this.lblPcIp.Name = "lblPcIp";
            this.lblPcIp.Size = new System.Drawing.Size(37, 12);
            this.lblPcIp.TabIndex = 5;
            this.lblPcIp.Text = "PC IP";
            // 
            // txtPcIp
            // 
            this.txtPcIp.Location = new System.Drawing.Point(85, 97);
            this.txtPcIp.Name = "txtPcIp";
            this.txtPcIp.Size = new System.Drawing.Size(200, 21);
            this.txtPcIp.TabIndex = 6;
            this.txtPcIp.TextChanged += new System.EventHandler(this.TxtPcIp_TextChanged);
            // 
            // flpEndpoints
            // 
            this.flpEndpoints.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flpEndpoints.AutoScroll = true;
            this.flpEndpoints.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpEndpoints.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpEndpoints.Location = new System.Drawing.Point(23, 175);
            this.flpEndpoints.Name = "flpEndpoints";
            this.flpEndpoints.Size = new System.Drawing.Size(1369, 300);
            this.flpEndpoints.TabIndex = 7;
            this.flpEndpoints.WrapContents = false;
            // 
            // btnAddEndpoint
            // 
            this.btnAddEndpoint.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnAddEndpoint.Location = new System.Drawing.Point(23, 485);
            this.btnAddEndpoint.Name = "btnAddEndpoint";
            this.btnAddEndpoint.Size = new System.Drawing.Size(150, 30);
            this.btnAddEndpoint.TabIndex = 8;
            this.btnAddEndpoint.Text = "+ 새 엔드포인트 추가";
            this.btnAddEndpoint.Click += new System.EventHandler(this.BtnAddEndpoint_Click);
            // 
            // pnlGroupEdit
            // 
            this.pnlGroupEdit.Controls.Add(this.lblGroupPropsTitle);
            this.pnlGroupEdit.Controls.Add(this.lblGroupName);
            this.pnlGroupEdit.Controls.Add(this.txtGroupName);
            this.pnlGroupEdit.Controls.Add(this.lblGroupDesc);
            this.pnlGroupEdit.Controls.Add(this.txtGroupDesc);
            this.pnlGroupEdit.Controls.Add(this.lblGroupColor);
            this.pnlGroupEdit.Controls.Add(this.btnGroupColor);
            this.pnlGroupEdit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGroupEdit.Location = new System.Drawing.Point(0, 0);
            this.pnlGroupEdit.Name = "pnlGroupEdit";
            this.pnlGroupEdit.Size = new System.Drawing.Size(600, 550);
            this.pnlGroupEdit.TabIndex = 1;
            this.pnlGroupEdit.Visible = false;
            // 
            // lblGroupPropsTitle
            // 
            this.lblGroupPropsTitle.AutoSize = true;
            this.lblGroupPropsTitle.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.lblGroupPropsTitle.Location = new System.Drawing.Point(20, 20);
            this.lblGroupPropsTitle.Name = "lblGroupPropsTitle";
            this.lblGroupPropsTitle.Size = new System.Drawing.Size(140, 25);
            this.lblGroupPropsTitle.TabIndex = 0;
            this.lblGroupPropsTitle.Text = "그룹 상세 설정";
            // 
            // lblGroupName
            // 
            this.lblGroupName.AutoSize = true;
            this.lblGroupName.Location = new System.Drawing.Point(20, 65);
            this.lblGroupName.Name = "lblGroupName";
            this.lblGroupName.Size = new System.Drawing.Size(57, 12);
            this.lblGroupName.TabIndex = 1;
            this.lblGroupName.Text = "그룹 이름";
            // 
            // txtGroupName
            // 
            this.txtGroupName.Location = new System.Drawing.Point(100, 62);
            this.txtGroupName.Name = "txtGroupName";
            this.txtGroupName.Size = new System.Drawing.Size(300, 21);
            this.txtGroupName.TabIndex = 2;
            this.txtGroupName.TextChanged += new System.EventHandler(this.TxtGroupName_TextChanged);
            // 
            // lblGroupDesc
            // 
            this.lblGroupDesc.AutoSize = true;
            this.lblGroupDesc.Location = new System.Drawing.Point(20, 100);
            this.lblGroupDesc.Name = "lblGroupDesc";
            this.lblGroupDesc.Size = new System.Drawing.Size(57, 12);
            this.lblGroupDesc.TabIndex = 3;
            this.lblGroupDesc.Text = "부연 설명";
            // 
            // txtGroupDesc
            // 
            this.txtGroupDesc.Location = new System.Drawing.Point(100, 97);
            this.txtGroupDesc.Name = "txtGroupDesc";
            this.txtGroupDesc.Size = new System.Drawing.Size(300, 21);
            this.txtGroupDesc.TabIndex = 4;
            this.txtGroupDesc.TextChanged += new System.EventHandler(this.TxtGroupDesc_TextChanged);
            // 
            // lblGroupColor
            // 
            this.lblGroupColor.AutoSize = true;
            this.lblGroupColor.Location = new System.Drawing.Point(20, 135);
            this.lblGroupColor.Name = "lblGroupColor";
            this.lblGroupColor.Size = new System.Drawing.Size(57, 12);
            this.lblGroupColor.TabIndex = 5;
            this.lblGroupColor.Text = "그룹 색상";
            // 
            // btnGroupColor
            // 
            this.btnGroupColor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGroupColor.Location = new System.Drawing.Point(100, 132);
            this.btnGroupColor.Name = "btnGroupColor";
            this.btnGroupColor.Size = new System.Drawing.Size(100, 25);
            this.btnGroupColor.TabIndex = 6;
            this.btnGroupColor.Click += new System.EventHandler(this.BtnGroupColor_Click);
            // 
            // rtbLog
            // 
            this.rtbLog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.rtbLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbLog.Font = new System.Drawing.Font("Consolas", 10F);
            this.rtbLog.ForeColor = System.Drawing.Color.LimeGreen;
            this.rtbLog.Location = new System.Drawing.Point(0, 35);
            this.rtbLog.Name = "rtbLog";
            this.rtbLog.ReadOnly = true;
            this.rtbLog.Size = new System.Drawing.Size(1280, 187);
            this.rtbLog.TabIndex = 0;
            this.rtbLog.Text = "시스템이 시작되었습니다. 프로젝트를 구성해주세요.\n";
            // 
            // pnlLogTop
            // 
            this.pnlLogTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.pnlLogTop.Controls.Add(this.btnQuickBuild);
            this.pnlLogTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLogTop.Location = new System.Drawing.Point(0, 0);
            this.pnlLogTop.Name = "pnlLogTop";
            this.pnlLogTop.Size = new System.Drawing.Size(1280, 35);
            this.pnlLogTop.TabIndex = 1;
            // 
            // btnQuickBuild
            // 
            this.btnQuickBuild.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnQuickBuild.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQuickBuild.FlatAppearance.BorderSize = 0;
            this.btnQuickBuild.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuickBuild.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.btnQuickBuild.ForeColor = System.Drawing.Color.White;
            this.btnQuickBuild.Location = new System.Drawing.Point(10, 3);
            this.btnQuickBuild.Name = "btnQuickBuild";
            this.btnQuickBuild.Size = new System.Drawing.Size(120, 28);
            this.btnQuickBuild.TabIndex = 0;
            this.btnQuickBuild.Text = "🚀 최종 빌드";
            this.btnQuickBuild.UseVisualStyleBackColor = false;
            this.btnQuickBuild.Click += new System.EventHandler(this.TsmiBuild_Click);
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(1280, 800);
            this.Controls.Add(this.splitMain);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PC_ConfigBuilder - 메인 작업 공간";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            this.splitWorkspace.Panel1.ResumeLayout(false);
            this.splitWorkspace.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitWorkspace)).EndInit();
            this.splitWorkspace.ResumeLayout(false);
            this.pnlRight.ResumeLayout(false);
            this.pnlPcEdit.ResumeLayout(false);
            this.pnlPcEdit.PerformLayout();
            this.pnlGroupEdit.ResumeLayout(false);
            this.pnlGroupEdit.PerformLayout();
            this.pnlLogTop.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem tsmiFile, tsmiSave, tsmiBuild, tsmiValidate;
        private System.Windows.Forms.SplitContainer splitMain, splitWorkspace;
        private System.Windows.Forms.FlowLayoutPanel flpLeft, flpEndpoints;
        private System.Windows.Forms.Panel pnlRight, pnlPcEdit, pnlGroupEdit, pnlLogTop;
        private System.Windows.Forms.Label lblGroupPropsTitle, lblGroupName, lblGroupDesc, lblGroupColor, lblPcPropsTitle, lblPcName, lblPcIp, lblPcDesc;
        private System.Windows.Forms.TextBox txtGroupName, txtGroupDesc, txtPcName, txtPcIp, txtPcDesc;
        private System.Windows.Forms.Button btnGroupColor, btnAddEndpoint, btnQuickBuild;
        private System.Windows.Forms.RichTextBox rtbLog;
    }
}