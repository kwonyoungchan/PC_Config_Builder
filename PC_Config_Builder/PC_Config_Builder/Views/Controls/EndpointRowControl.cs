using PC_Config_Builder.Models;
using System;
using System.Windows.Forms;
using System.Xml.Linq;

namespace PC_Config_Builder.Views.Controls
{
    public partial class EndpointRowControl : UserControl
    {
        public EndpointConfig BoundEndpoint { get; private set; }
        public event EventHandler<EndpointConfig> DeleteClicked;
        private bool isBinding = false;

        public EndpointRowControl() { InitializeComponent(); }

        public void BindData(EndpointConfig endpoint)
        {
            isBinding = true;
            BoundEndpoint = endpoint;
            txtName.Text = endpoint.Name;
            chkLoopback.Checked = endpoint.IsLoopback;
            txtIpAddress.Text = endpoint.IpAddress;
            txtIpAddress.Enabled = !endpoint.IsLoopback;

            cmbDirection.SelectedIndex = endpoint.Direction == CommDirection.Duplex ? 0 : 1;
            cmbProtocol.SelectedIndex = endpoint.Protocol == CommProtocol.UDP ? 0 : 1; // [NEW] 프로토콜 바인딩

            txtRecvPort.Text = endpoint.RecvPort.ToString();
            txtSendPort.Text = endpoint.SendPort.ToString();
            txtRecvPort.Enabled = endpoint.Direction == CommDirection.Duplex;
            isBinding = false;
        }

        private void CmbProtocol_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isBinding || BoundEndpoint == null) return;
            BoundEndpoint.Protocol = cmbProtocol.SelectedIndex == 0 ? CommProtocol.UDP : CommProtocol.TCP;
        }

        private void TxtName_TextChanged(object sender, EventArgs e) { if (!isBinding) BoundEndpoint.Name = txtName.Text; }
        private void TxtIpAddress_TextChanged(object sender, EventArgs e) { if (!isBinding) BoundEndpoint.IpAddress = txtIpAddress.Text; }
        private void TxtRecvPort_TextChanged(object sender, EventArgs e) { if (!isBinding && int.TryParse(txtRecvPort.Text, out int port)) BoundEndpoint.RecvPort = port; }
        private void TxtSendPort_TextChanged(object sender, EventArgs e) { if (!isBinding && int.TryParse(txtSendPort.Text, out int port)) BoundEndpoint.SendPort = port; }

        private void ChkLoopback_CheckedChanged(object sender, EventArgs e)
        {
            if (isBinding || BoundEndpoint == null) return;
            BoundEndpoint.IsLoopback = chkLoopback.Checked;
            txtIpAddress.Enabled = !chkLoopback.Checked;
            if (chkLoopback.Checked) txtIpAddress.Text = "127.0.0.1";
        }

        private void CmbDirection_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isBinding || BoundEndpoint == null) return;
            BoundEndpoint.Direction = cmbDirection.SelectedIndex == 0 ? CommDirection.Duplex : CommDirection.Simplex;
            if (BoundEndpoint.Direction == CommDirection.Simplex)
            {
                txtRecvPort.Text = "0"; txtRecvPort.Enabled = false;
            }
            else txtRecvPort.Enabled = true;
        }

        private void BtnDelete_Click(object sender, EventArgs e) { DeleteClicked?.Invoke(this, BoundEndpoint); }
    }
}