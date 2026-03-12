using PC_Config_Builder.Models;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PC_Config_Builder.Views.Controls
{
    public partial class PcCardControl : UserControl
    {
        // 현재 카드가 참조하고 있는 PC 데이터
        public PcNode BoundNode { get; private set; }

        // 메인 폼으로 이벤트를 전달하기 위한 델리게이트
        public event EventHandler<PcNode> CardClicked;
        public event EventHandler<PcNode> DeleteClicked;

        public PcCardControl()
        {
            InitializeComponent();
            WireUpClickEvents();
        }

        /// <summary>
        /// PC 데이터를 받아 카드의 UI를 업데이트합니다.
        /// </summary>
        public void BindData(PcNode pc, string groupColorHex)
        {
            BoundNode = pc;

            // 텍스트 바인딩
            lblName.Text = pc.Name;
            lblIpAddress.Text = pc.IpAddress;
            lblEndpointCount.Text = $"Endpoints: {pc.Endpoints.Count}";

            // 그룹 색상 바인딩 (상단 바)
            try
            {
                pnlGroupColor.BackColor = ColorTranslator.FromHtml(groupColorHex);
            }
            catch
            {
                pnlGroupColor.BackColor = Color.Gray; // 파싱 실패 시 기본값
            }

            // 검증 상태에 따른 LED 색상 (Valid: 녹색, Invalid: 빨간색)
            pnlStatusLed.BackColor = pc.IsValid ? Color.LimeGreen : Color.Crimson;
        }

        /// <summary>
        /// 카드의 배경이나 글자 등 어디를 클릭해도 선택되도록 클릭 이벤트를 통합합니다.
        /// 단, 삭제 버튼(btnDelete)은 제외합니다.
        /// </summary>
        private void WireUpClickEvents()
        {
            this.Click += OnCardClicked;
            lblName.Click += OnCardClicked;
            lblIpAddress.Click += OnCardClicked;
            lblEndpointCount.Click += OnCardClicked;
            pnlGroupColor.Click += OnCardClicked;
            pnlStatusLed.Click += OnCardClicked;
        }

        private void OnCardClicked(object sender, EventArgs e)
        {
            // 이벤트 구독자가 있으면 BoundNode를 전달하며 이벤트 발생
            CardClicked?.Invoke(this, BoundNode);
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            // 삭제 의사 확인 (실수 방지)
            DialogResult result = MessageBox.Show($"'{BoundNode.Name}' PC를 삭제하시겠습니까?", "PC 삭제", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                DeleteClicked?.Invoke(this, BoundNode);
            }
        }
    }
}