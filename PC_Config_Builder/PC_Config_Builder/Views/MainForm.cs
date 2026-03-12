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

        // 현재 우측 패널에서 편집 중인 대상 추적
        private PcGroup selectedGroup;
        private PcNode selectedPc;

        // UI 이벤트 루프 방지
        private bool isBinding = false;

        public MainForm(ProjectConfig config)
        {
            InitializeComponent();
            currentConfig = config;

            this.Text = $"PC_ConfigBuilder - {currentConfig.Metadata.ProjectName}";

            RenderLeftPanel();
        }

        #region UI 렌더링 (좌측 패널)

        /// <summary>
        /// 데이터 모델(CurrentConfig)을 바탕으로 좌측의 그룹과 PC 카드들을 다시 그립니다.
        /// </summary>
        private void RenderLeftPanel()
        {
            flpLeft.SuspendLayout();
            flpLeft.Controls.Clear();

            foreach (var group in currentConfig.Groups)
            {
                // 1. 그룹 헤더 버튼 (클릭 시 그룹 설정 창 띄움)
                Button btnGroupHeader = new Button
                {
                    Text = $"  ▼ {group.Name}",
                    Font = new Font("맑은 고딕", 11, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleLeft,
                    Size = new Size(240, 40),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.White,
                    Margin = new Padding(10, 10, 10, 5),
                    Cursor = Cursors.Hand,
                    Tag = group // 데이터 바인딩
                };
                btnGroupHeader.FlatAppearance.BorderSize = 0;
                // 그룹 색상으로 왼쪽 테두리 흉내
                btnGroupHeader.Paint += (s, pe) => {
                    using (SolidBrush b = new SolidBrush(ColorTranslator.FromHtml(group.ColorHex)))
                        pe.Graphics.FillRectangle(b, 0, 0, 5, btnGroupHeader.Height);
                };
                btnGroupHeader.Click += BtnGroupHeader_Click;
                flpLeft.Controls.Add(btnGroupHeader);

                // 2. 그룹 내 PC 카드들
                foreach (var pc in group.Pcs)
                {
                    PcCardControl card = new PcCardControl();
                    card.BindData(pc, group.ColorHex);
                    card.CardClicked += CardControl_CardClicked;
                    card.DeleteClicked += CardControl_DeleteClicked;
                    flpLeft.Controls.Add(card);
                }

                // 3. '+ 새 PC 추가' 점선 버튼
                Button btnAddPc = new Button
                {
                    Text = "+ 새 PC 추가",
                    Font = new Font("맑은 고딕", 9, FontStyle.Regular),
                    ForeColor = Color.DimGray,
                    Size = new Size(220, 40),
                    FlatStyle = FlatStyle.Flat,
                    Margin = new Padding(20, 5, 10, 15),
                    Cursor = Cursors.Hand,
                    Tag = group // 어느 그룹에 추가할지 알기 위해 Tag 사용
                };
                // 점선 테두리 그리기
                btnAddPc.Paint += (s, pe) => {
                    ControlPaint.DrawBorder(pe.Graphics, btnAddPc.ClientRectangle, Color.DarkGray, ButtonBorderStyle.Dashed);
                };
                btnAddPc.Click += BtnAddPc_Click;
                flpLeft.Controls.Add(btnAddPc);
            }

            // 4. 제일 아래에 '+ 신규 그룹 추가하기' 버튼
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

        #region 좌측 패널 이벤트 (추가/선택/삭제)

        private void BtnGroupHeader_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            selectedGroup = btn.Tag as PcGroup;
            selectedPc = null;

            BindGroupProperties();
        }

        private void CardControl_CardClicked(object sender, PcNode e)
        {
            selectedPc = e;
            selectedGroup = null;

            BindPcProperties();
        }

        private void CardControl_DeleteClicked(object sender, PcNode pcToDelete)
        {
            // PC가 속한 그룹을 찾아 삭제
            foreach (var group in currentConfig.Groups)
            {
                if (group.Pcs.Contains(pcToDelete))
                {
                    group.Pcs.Remove(pcToDelete);
                    break;
                }
            }

            // 삭제한 PC가 현재 우측에서 편집 중이던 PC라면 우측 패널 숨김
            if (selectedPc == pcToDelete)
            {
                pnlPcEdit.Visible = false;
                selectedPc = null;
            }

            RenderLeftPanel();
        }

        private void BtnAddPc_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            PcGroup targetGroup = btn.Tag as PcGroup;

            int newIndex = targetGroup.Pcs.Count + 1;
            PcNode newNode = new PcNode
            {
                Name = $"New_PC_{newIndex}",
                IpAddress = $"192.168.1.{100 + newIndex}"
            };
            targetGroup.Pcs.Add(newNode);

            RenderLeftPanel();
        }

        private void BtnAddGroup_Click(object sender, EventArgs e)
        {
            int nextGroupNum = currentConfig.Groups.Count + 1;
            currentConfig.Groups.Add(new PcGroup
            {
                Name = $"new_group{nextGroupNum}",
                ColorHex = "#D3D3D3" // 기본 회색
            });
            RenderLeftPanel();
        }

        #endregion

        #region 우측 패널 (속성 창) 데이터 바인딩 및 동기화

        private void BindGroupProperties()
        {
            if (selectedGroup == null) return;

            isBinding = true;
            pnlPcEdit.Visible = false;
            pnlGroupEdit.Visible = true;

            txtGroupName.Text = selectedGroup.Name;
            txtGroupDesc.Text = selectedGroup.Description;
            btnGroupColor.BackColor = ColorTranslator.FromHtml(selectedGroup.ColorHex);

            isBinding = false;
        }

        private void BindPcProperties()
        {
            if (selectedPc == null) return;

            isBinding = true;
            pnlGroupEdit.Visible = false;
            pnlPcEdit.Visible = true;

            txtPcName.Text = selectedPc.Name;
            txtPcIp.Text = selectedPc.IpAddress;

            // 엔드포인트 목록 다시 그리기
            RenderEndpoints();

            isBinding = false;
        }

        private void RenderEndpoints()
        {
            flpEndpoints.SuspendLayout();
            flpEndpoints.Controls.Clear();

            foreach (var ep in selectedPc.Endpoints)
            {
                EndpointRowControl epControl = new EndpointRowControl();
                epControl.BindData(ep);
                epControl.DeleteClicked += EndpointControl_DeleteClicked;
                flpEndpoints.Controls.Add(epControl);
            }
            flpEndpoints.ResumeLayout();
        }

        private void EndpointControl_DeleteClicked(object sender, EndpointConfig e)
        {
            selectedPc.Endpoints.Remove(e);
            RenderEndpoints();
        }

        private void BtnAddEndpoint_Click(object sender, EventArgs e)
        {
            if (selectedPc == null) return;

            selectedPc.Endpoints.Add(new EndpointConfig
            {
                Name = $"Sim_{selectedPc.Endpoints.Count + 1}",
                IpAddress = "192.168.1.0"
            });
            RenderEndpoints();
        }

        // --- 텍스트 변경 시 모델 업데이트 ---

        private void TxtGroupName_TextChanged(object sender, EventArgs e)
        {
            if (isBinding || selectedGroup == null) return;
            selectedGroup.Name = txtGroupName.Text;
            RenderLeftPanel(); // 왼쪽 메뉴 이름 갱신을 위해 재렌더링
        }

        private void TxtGroupDesc_TextChanged(object sender, EventArgs e)
        {
            if (isBinding || selectedGroup == null) return;
            selectedGroup.Description = txtGroupDesc.Text;
        }

        private void BtnGroupColor_Click(object sender, EventArgs e)
        {
            if (selectedGroup == null) return;

            using (ColorDialog cd = new ColorDialog())
            {
                cd.Color = btnGroupColor.BackColor;
                if (cd.ShowDialog() == DialogResult.OK)
                {
                    btnGroupColor.BackColor = cd.Color;
                    selectedGroup.ColorHex = ColorTranslator.ToHtml(cd.Color);
                    RenderLeftPanel(); // 카드 상단 색상 갱신
                }
            }
        }

        private void TxtPcName_TextChanged(object sender, EventArgs e)
        {
            if (isBinding || selectedPc == null) return;
            selectedPc.Name = txtPcName.Text;
            RenderLeftPanel(); // 카드 이름 갱신
        }

        private void TxtPcIp_TextChanged(object sender, EventArgs e)
        {
            if (isBinding || selectedPc == null) return;
            selectedPc.IpAddress = txtPcIp.Text;
            RenderLeftPanel(); // 카드 IP 갱신
        }

        #endregion

        #region 상단 메뉴 (저장, 검증, 빌드)

        private void LogMessage(string msg, bool isError = false)
        {
            string timePrefix = DateTime.Now.ToString("[HH:mm:ss] ");
            txtLog.AppendText(timePrefix + msg + Environment.NewLine);
        }

        private void TsmiSave_Click(object sender, EventArgs e)
        {
            bool success = ConfigManager.SaveTempConfig(currentConfig, currentConfig.Metadata.ProjectName);
            if (success)
            {
                LogMessage($"임시 저장 완료: {currentConfig.Metadata.ProjectName}_temp.xml");
                MessageBox.Show("현재 상태가 임시 저장되었습니다.", "저장 성공", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void TsmiValidate_Click(object sender, EventArgs e)
        {
            LogMessage("--- 연결 검증을 시작합니다 ---");

            // 모든 PC의 IsValid 상태를 먼저 true로 초기화
            foreach (var pc in currentConfig.Groups.SelectMany(g => g.Pcs))
            {
                pc.IsValid = true;
            }

            var errors = ValidationManager.ValidateProject(currentConfig);

            if (errors.Count == 0)
            {
                LogMessage("✅ 모든 검증을 통과했습니다! (오류 없음)");
            }
            else
            {
                LogMessage($"❌ 검증 실패: 총 {errors.Count}개의 오류가 발견되었습니다.", true);
                foreach (var err in errors)
                {
                    LogMessage("  -> " + err, true);
                }
            }

            // 오류가 난 PC에 빨간 LED를 띄우기 위해 좌측 패널 새로고침
            RenderLeftPanel();
        }

        private void TsmiBuild_Click(object sender, EventArgs e)
        {
            LogMessage("--- 빌드 전 검증을 수행합니다 ---");

            var errors = ValidationManager.ValidateProject(currentConfig);
            RenderLeftPanel();

            if (errors.Count > 0)
            {
                LogMessage("❌ 빌드 실패: 검증 오류가 존재합니다. 하단 로그를 확인하고 수정 후 다시 시도하세요.");
                MessageBox.Show("검증 오류가 있어 빌드할 수 없습니다.", "빌드 실패", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            bool success = ConfigManager.BuildFinalConfig(currentConfig);
            if (success)
            {
                LogMessage($"✅ 최종 빌드 완료: {currentConfig.Metadata.Version}.xml");
                MessageBox.Show($"프로젝트가 성공적으로 빌드되었습니다!\n\n파일명: {currentConfig.Metadata.Version}.xml", "빌드 성공", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                LogMessage("❌ 빌드 중 파일 쓰기 오류가 발생했습니다.", true);
            }
        }

        #endregion
    }
}