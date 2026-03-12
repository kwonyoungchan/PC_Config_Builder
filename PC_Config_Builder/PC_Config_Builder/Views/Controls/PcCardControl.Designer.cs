namespace PC_Config_Builder.Views.Controls
{
    partial class PcCardControl
    {
        /// <summary> 
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 구성 요소 디자이너에서 생성한 코드

        /// <summary> 
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlGroupColor = new System.Windows.Forms.Panel();
            this.pnlStatusLed = new System.Windows.Forms.Panel();
            this.lblName = new System.Windows.Forms.Label();
            this.lblIpAddress = new System.Windows.Forms.Label();
            this.lblEndpointCount = new System.Windows.Forms.Label();
            this.btnDelete = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // pnlGroupColor
            // 
            this.pnlGroupColor.BackColor = System.Drawing.Color.DodgerBlue;
            this.pnlGroupColor.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlGroupColor.Location = new System.Drawing.Point(0, 0);
            this.pnlGroupColor.Name = "pnlGroupColor";
            this.pnlGroupColor.Size = new System.Drawing.Size(220, 5);
            this.pnlGroupColor.TabIndex = 0;
            // 
            // pnlStatusLed
            // 
            this.pnlStatusLed.BackColor = System.Drawing.Color.LimeGreen;
            this.pnlStatusLed.Location = new System.Drawing.Point(12, 17);
            this.pnlStatusLed.Name = "pnlStatusLed";
            this.pnlStatusLed.Size = new System.Drawing.Size(12, 12);
            this.pnlStatusLed.TabIndex = 1;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblName.Location = new System.Drawing.Point(28, 13);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(73, 20);
            this.lblName.TabIndex = 2;
            this.lblName.Text = "PC_Main";
            // 
            // lblIpAddress
            // 
            this.lblIpAddress.AutoSize = true;
            this.lblIpAddress.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblIpAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblIpAddress.Location = new System.Drawing.Point(11, 40);
            this.lblIpAddress.Name = "lblIpAddress";
            this.lblIpAddress.Size = new System.Drawing.Size(89, 17);
            this.lblIpAddress.TabIndex = 3;
            this.lblIpAddress.Text = "192.168.1.10";
            // 
            // lblEndpointCount
            // 
            this.lblEndpointCount.AutoSize = true;
            this.lblEndpointCount.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblEndpointCount.ForeColor = System.Drawing.Color.Gray;
            this.lblEndpointCount.Location = new System.Drawing.Point(11, 62);
            this.lblEndpointCount.Name = "lblEndpointCount";
            this.lblEndpointCount.Size = new System.Drawing.Size(74, 13);
            this.lblEndpointCount.TabIndex = 4;
            this.lblEndpointCount.Text = "Endpoints: 2";
            // 
            // btnDelete
            // 
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnDelete.ForeColor = System.Drawing.Color.Gray;
            this.btnDelete.Location = new System.Drawing.Point(192, 8);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(22, 22);
            this.btnDelete.TabIndex = 5;
            this.btnDelete.Text = "X";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.BtnDelete_Click);
            // 
            // PcCardControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.lblEndpointCount);
            this.Controls.Add(this.lblIpAddress);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.pnlStatusLed);
            this.Controls.Add(this.pnlGroupColor);
            this.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "PcCardControl";
            this.Size = new System.Drawing.Size(220, 85);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlGroupColor;
        private System.Windows.Forms.Panel pnlStatusLed;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblIpAddress;
        private System.Windows.Forms.Label lblEndpointCount;
        private System.Windows.Forms.Button btnDelete;
    }
}