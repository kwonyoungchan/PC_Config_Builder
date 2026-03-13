using PC_Config_Builder.Managers;
using PC_Config_Builder.Models;
using PC_Config_Builder.Views.Controls;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace PC_Config_Builder.Views
{
    public partial class MainForm : Form
    {
        private ProjectConfig currentConfig;
        private PcGroup selectedGroup;
        private PcNode selectedPc;
        private bool isBinding = false;

        public MainForm(ProjectConfig config)
        {
            InitializeComponent();
            currentConfig = config;
            this.Text = $"PC_ConfigBuilder - {currentConfig.Metadata.ProjectName}";
            RenderLeftPanel();
        }

        #region 좌측 패널 (가로 3개 배치 Wrap 적용)
        private void RenderLeftPanel()
        {
            flpLeft.SuspendLayout();
            flpLeft.Controls.Clear();

            foreach (var group in currentConfig.Groups)
            {
                // 1. 그룹 헤더
                Button btnGroupHeader = new Button
                {
                    Text = $"  ▼ {group.Name}",
                    Font = new Font("맑은 고딕", 11, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleLeft,
                    Size = new Size(240, 40),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.White,
                    Margin = new Padding(10, 10, 10, 0),
                    Cursor = Cursors.Hand,
                    Tag = group
                };
                btnGroupHeader.FlatAppearance.BorderSize = 0;
                btnGroupHeader.Paint += (s, pe) => { using (SolidBrush b = new SolidBrush(ColorTranslator.FromHtml(group.ColorHex))) pe.Graphics.FillRectangle(b, 0, 0, 5, btnGroupHeader.Height); };
                btnGroupHeader.Click += BtnGroupHeader_Click;
                flpLeft.Controls.Add(btnGroupHeader);

                // [NEW] 2. 카드들을 가로로 3개씩 감쌀 내부 FlowLayoutPanel
                // 카드 너비(220) * 3개 + 여백 고려하여 약 700px 너비 설정. WrapContents = true로 자동 줄바꿈
                FlowLayoutPanel groupCardContainer = new FlowLayoutPanel
                {
                    Width = 700,
                    AutoSize = true,
                    FlowDirection = FlowDirection.LeftToRight,
                    WrapContents = true,
                    Margin = new Padding(20, 5, 10, 10)
                };

                foreach (var pc in group.Pcs)
                {
                    PcCardControl card = new PcCardControl();
                    card.BindData(pc, group.ColorHex);
                    card.CardClicked += CardControl_CardClicked;
                    card.DeleteClicked += CardControl_DeleteClicked;
                    groupCardContainer.Controls.Add(card);
                }

                // '+ 새 PC 추가' 버튼 (카드와 같은 크기로 컨테이너 마지막에 배치)
                Button btnAddPc = new Button
                {
                    Text = "+ 새 PC 추가",
                    Font = new Font("맑은 고딕", 9, FontStyle.Regular),
                    ForeColor = Color.DimGray,
                    Size = new Size(220, 85),
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand,
                    Tag = group,
                    Margin = new Padding(5)
                };
                btnAddPc.Paint += (s, pe) => { ControlPaint.DrawBorder(pe.Graphics, btnAddPc.ClientRectangle, Color.DarkGray, ButtonBorderStyle.Dashed); };
                btnAddPc.Click += BtnAddPc_Click;
                groupCardContainer.Controls.Add(btnAddPc);

                flpLeft.Controls.Add(groupCardContainer);
            }

            Button btnAddGroup = new Button
            {
                Text = "+ 신규 그룹 추가하기",
                Font = new Font("맑은 고딕", 10, FontStyle.Bold),
                Size = new Size(240, 45),
                BackColor = Color.FromArgb(230, 230, 230),
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(10, 20, 10, 30),
                Cursor = Cursors.Hand
            };
            btnAddGroup.FlatAppearance.BorderSize = 0;
            btnAddGroup.Click += BtnAddGroup_Click;
            flpLeft.Controls.Add(btnAddGroup);

            flpLeft.ResumeLayout();
        }
        #endregion

        // ... 이벤트 매핑은 이전과 동일 ...
        private void BtnGroupHeader_Click(object sender, EventArgs e) { selectedGroup = (sender as Button).Tag as PcGroup; selectedPc = null; BindGroupProperties(); }
        private void CardControl_CardClicked(object sender, PcNode e) { selectedPc = e; selectedGroup = null; BindPcProperties(); }
        private void CardControl_DeleteClicked(object sender, PcNode pcToDelete) { foreach (var group in currentConfig.Groups) if (group.Pcs.Contains(pcToDelete)) { group.Pcs.Remove(pcToDelete); break; } if (selectedPc == pcToDelete) { pnlPcEdit.Visible = false; selectedPc = null; } RenderLeftPanel(); }
        private void BtnAddPc_Click(object sender, EventArgs e) { PcGroup targetGroup = (sender as Button).Tag as PcGroup; int newIndex = targetGroup.Pcs.Count + 1; targetGroup.Pcs.Add(new PcNode { Name = $"New_PC_{newIndex}", IpAddress = $"192.168.1.{100 + newIndex}" }); RenderLeftPanel(); }
        private void BtnAddGroup_Click(object sender, EventArgs e) { currentConfig.Groups.Add(new PcGroup { Name = $"new_group{currentConfig.Groups.Count + 1}", ColorHex = "#D3D3D3" }); RenderLeftPanel(); }

        #region 속성 창 바인딩
        private void BindGroupProperties()
        {
            if (selectedGroup == null) return;
            isBinding = true; pnlPcEdit.Visible = false; pnlGroupEdit.Visible = true;
            txtGroupName.Text = selectedGroup.Name; txtGroupDesc.Text = selectedGroup.Description;
            btnGroupColor.BackColor = ColorTranslator.FromHtml(selectedGroup.ColorHex);
            isBinding = false;
        }

        private void BindPcProperties()
        {
            if (selectedPc == null) return;
            isBinding = true; pnlGroupEdit.Visible = false; pnlPcEdit.Visible = true;
            txtPcName.Text = selectedPc.Name; txtPcIp.Text = selectedPc.IpAddress;
            txtPcDesc.Text = selectedPc.Description; // [NEW] 설명란 연동
            RenderEndpoints();
            isBinding = false;
        }

        private void RenderEndpoints()
        {
            flpEndpoints.SuspendLayout(); flpEndpoints.Controls.Clear();
            foreach (var ep in selectedPc.Endpoints)
            {
                EndpointRowControl epControl = new EndpointRowControl();
                epControl.BindData(ep); epControl.DeleteClicked += EndpointControl_DeleteClicked;
                flpEndpoints.Controls.Add(epControl);
            }
            flpEndpoints.ResumeLayout();
        }

        private void EndpointControl_DeleteClicked(object sender, EndpointConfig e) { selectedPc.Endpoints.Remove(e); RenderEndpoints(); }
        private void BtnAddEndpoint_Click(object sender, EventArgs e) { if (selectedPc != null) { selectedPc.Endpoints.Add(new EndpointConfig { Name = $"Sim_{selectedPc.Endpoints.Count + 1}", IpAddress = "192.168.1.0" }); RenderEndpoints(); } }

        // 데이터 동기화
        private void TxtGroupName_TextChanged(object sender, EventArgs e) { if (!isBinding && selectedGroup != null) { selectedGroup.Name = txtGroupName.Text; RenderLeftPanel(); } }
        private void TxtGroupDesc_TextChanged(object sender, EventArgs e) { if (!isBinding && selectedGroup != null) selectedGroup.Description = txtGroupDesc.Text; }
        private void BtnGroupColor_Click(object sender, EventArgs e) { if (selectedGroup != null) using (ColorDialog cd = new ColorDialog()) { cd.Color = btnGroupColor.BackColor; if (cd.ShowDialog() == DialogResult.OK) { btnGroupColor.BackColor = cd.Color; selectedGroup.ColorHex = ColorTranslator.ToHtml(cd.Color); RenderLeftPanel(); } } }
        private void TxtPcName_TextChanged(object sender, EventArgs e) { if (!isBinding && selectedPc != null) { selectedPc.Name = txtPcName.Text; RenderLeftPanel(); } }
        private void TxtPcIp_TextChanged(object sender, EventArgs e) { if (!isBinding && selectedPc != null) { selectedPc.IpAddress = txtPcIp.Text; RenderLeftPanel(); } }
        private void TxtPcDesc_TextChanged(object sender, EventArgs e) { if (!isBinding && selectedPc != null) selectedPc.Description = txtPcDesc.Text; } // [NEW] 설명란 
        #endregion

        #region 로그 및 상단 메뉴 (붉은색 에러 출력 추가)

        // [NEW] RichTextBox를 활용하여 isError가 true일 때 붉은색으로 폰트 색상을 변경합니다.
        private void LogMessage(string msg, bool isError = false)
        {
            string timePrefix = DateTime.Now.ToString("[HH:mm:ss] ");
            rtbLog.SelectionStart = rtbLog.TextLength;
            rtbLog.SelectionLength = 0;
            rtbLog.SelectionColor = isError ? Color.Crimson : Color.LimeGreen;
            rtbLog.AppendText(timePrefix + msg + Environment.NewLine);
            rtbLog.ScrollToCaret(); // 맨 아래로 자동 스크롤
        }

        private void TsmiSave_Click(object sender, EventArgs e)
        {
            if (ConfigManager.SaveTempConfig(currentConfig, currentConfig.Metadata.ProjectName))
            {
                LogMessage($"임시 저장 완료: {currentConfig.Metadata.ProjectName}_temp.xml");
                MessageBox.Show("현재 상태가 임시 저장되었습니다.", "저장 성공", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void TsmiValidate_Click(object sender, EventArgs e)
        {
            LogMessage("--- 연결 검증을 시작합니다 ---");
            foreach (var pc in currentConfig.Groups.SelectMany(g => g.Pcs)) pc.IsValid = true;

            var errors = ValidationManager.ValidateProject(currentConfig);

            if (errors.Count == 0) LogMessage("✅ 모든 검증을 통과했습니다! (오류 없음)");
            else
            {
                LogMessage($"❌ 검증 실패: 총 {errors.Count}개의 오류가 발견되었습니다.", true); // 붉은색 출력
                foreach (var err in errors) LogMessage("  -> " + err, true);
            }
            RenderLeftPanel();
        }

        private void TsmiBuild_Click(object sender, EventArgs e)
        {
            LogMessage("--- 빌드 전 검증을 수행합니다 ---");
            var errors = ValidationManager.ValidateProject(currentConfig);
            RenderLeftPanel();

            if (errors.Count > 0)
            {
                LogMessage("❌ 빌드 실패: 검증 오류가 존재합니다. 수정 후 다시 시도하세요.", true);
                MessageBox.Show("검증 오류가 있어 빌드할 수 없습니다.", "빌드 실패", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (ConfigManager.BuildFinalConfig(currentConfig))
            {
                LogMessage($"✅ 최종 빌드 완료: {currentConfig.Metadata.Version}.xml");
                MessageBox.Show($"프로젝트가 성공적으로 빌드되었습니다!\n\n파일명: {currentConfig.Metadata.Version}.xml", "빌드 성공", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else LogMessage("❌ 빌드 중 파일 쓰기 오류가 발생했습니다.", true);
        }
        #endregion
    }
}