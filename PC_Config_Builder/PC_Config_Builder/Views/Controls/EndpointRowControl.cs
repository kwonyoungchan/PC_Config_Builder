using PC_Config_Builder.Models;
using System;
using System.Windows.Forms;
using System.Xml.Linq;

namespace PC_Config_Builder.Views.Controls
{
    public partial class EndpointRowControl : UserControl
    {
        // 이 UI 블록이 관리하는 데이터 모델
        public EndpointConfig BoundEndpoint { get; private set; }

        // 삭제 버튼 클릭 시 부모(MainForm)에게 알리는 이벤트
        public event EventHandler<EndpointConfig> DeleteClicked;

        // UI 이벤트 루프 방지 플래그
        private bool isBinding = false;

        public EndpointRowControl()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 데이터 모델을 받아 UI 요소들에 값을 채워 넣습니다.
        /// </summary>
        public void BindData(EndpointConfig endpoint)
        {
            isBinding = true;
            BoundEndpoint = endpoint;

            txtName.Text = endpoint.Name;
            chkLoopback.Checked = endpoint.IsLoopback;
            txtIpAddress.Text = endpoint.IpAddress;
            txtIpAddress.Enabled = !endpoint.IsLoopback; // 루프백이면 비활성화

            cmbDirection.SelectedIndex = endpoint.Direction == CommDirection.Duplex ? 0 : 1;

            txtRecvPort.Text = endpoint.RecvPort.ToString();
            txtSendPort.Text = endpoint.SendPort.ToString();

            // 단방향이면 Recv 포트를 사용하지 않으므로 비활성화 처리
            txtRecvPort.Enabled = endpoint.Direction == CommDirection.Duplex;

            isBinding = false;
        }

        #region 실시간 데이터 동기화 이벤트

        private void TxtName_TextChanged(object sender, EventArgs e)
        {
            if (isBinding || BoundEndpoint == null) return;
            BoundEndpoint.Name = txtName.Text;
        }

        private void TxtIpAddress_TextChanged(object sender, EventArgs e)
        {
            if (isBinding || BoundEndpoint == null) return;
            BoundEndpoint.IpAddress = txtIpAddress.Text;
        }

        private void TxtRecvPort_TextChanged(object sender, EventArgs e)
        {
            if (isBinding || BoundEndpoint == null) return;
            int.TryParse(txtRecvPort.Text, out int port);
            BoundEndpoint.RecvPort = port;
        }

        private void TxtSendPort_TextChanged(object sender, EventArgs e)
        {
            if (isBinding || BoundEndpoint == null) return;
            int.TryParse(txtSendPort.Text, out int port);
            BoundEndpoint.SendPort = port;
        }

        private void ChkLoopback_CheckedChanged(object sender, EventArgs e)
        {
            if (isBinding || BoundEndpoint == null) return;

            BoundEndpoint.IsLoopback = chkLoopback.Checked;
            txtIpAddress.Enabled = !chkLoopback.Checked;

            if (chkLoopback.Checked)
            {
                txtIpAddress.Text = "127.0.0.1";
            }
        }

        private void CmbDirection_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isBinding || BoundEndpoint == null) return;

            BoundEndpoint.Direction = cmbDirection.SelectedIndex == 0 ? CommDirection.Duplex : CommDirection.Simplex;

            // 단방향 통신인 경우 수신 포트(Recv) 입력 비활성화 및 0으로 초기화
            if (BoundEndpoint.Direction == CommDirection.Simplex)
            {
                txtRecvPort.Text = "0";
                txtRecvPort.Enabled = false;
            }
            else
            {
                txtRecvPort.Enabled = true;
            }
        }

        #endregion

        #region 입력 제한 로직 (Validation)

        // 포트 입력: 숫자와 백스페이스만 허용
        private void PortTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // IP 입력: 숫자, 점(.), 백스페이스만 허용
        private void TxtIpAddress_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        #endregion

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            // 이 행을 부모 패널에서 삭제하도록 이벤트를 발생시킵니다.
            DeleteClicked?.Invoke(this, BoundEndpoint);
        }
    }
}