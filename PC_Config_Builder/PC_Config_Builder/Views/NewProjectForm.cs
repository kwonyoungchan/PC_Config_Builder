using PC_Config_Builder.Models;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PC_Config_Builder.Views
{
    public partial class NewProjectForm : Form
    {
        // 완료 시 메인 폼으로 전달될 완성된 설정 객체
        public ProjectConfig CreatedConfig { get; private set; }

        // 그룹 자동 네이밍을 위한 카운터
        private int groupCounter = 1;

        public NewProjectForm()
        {
            InitializeComponent();
            SetupDataGridView();

            // 초기 그룹 1개 기본 추가
            AddGroupRow($"new_group{groupCounter++}", Color.LightBlue);
        }

        private void SetupDataGridView()
        {
            // DataGridView 컬럼 동적 구성 (코드에서 구성하는 것이 관리가 편합니다)
            dgvGroups.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ColName",
                HeaderText = "그룹 이름",
                Width = 200,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });

            dgvGroups.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "ColColor",
                HeaderText = "색상 설정",
                Width = 120,
                FlatStyle = FlatStyle.Flat,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });

            dgvGroups.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "ColDelete",
                HeaderText = "삭제",
                Width = 80,
                Text = "X",
                UseColumnTextForButtonValue = true,
                FlatStyle = FlatStyle.Flat
            });
        }

        private void AddGroupRow(string name, Color color)
        {
            int rowIndex = dgvGroups.Rows.Add();
            DataGridViewRow row = dgvGroups.Rows[rowIndex];

            row.Cells["ColName"].Value = name;

            // 색상 컬럼 초기화 (배경색으로 힌트 표시)
            row.Cells["ColColor"].Style.BackColor = color;
            row.Cells["ColColor"].Style.SelectionBackColor = color;
            row.Cells["ColColor"].Value = ColorTranslator.ToHtml(color); // Hex 텍스트 보관
        }

        private void BtnAddGroup_Click(object sender, EventArgs e)
        {
            AddGroupRow($"new_group{groupCounter++}", Color.White);
        }

        private void DgvGroups_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string colName = dgvGroups.Columns[e.ColumnIndex].Name;

            // 색상 설정 버튼 클릭 시
            if (colName == "ColColor")
            {
                using (ColorDialog cd = new ColorDialog())
                {
                    // 기존 색상 유지하여 팝업
                    string hexColor = dgvGroups.Rows[e.RowIndex].Cells["ColColor"].Value.ToString();
                    cd.Color = ColorTranslator.FromHtml(hexColor);

                    if (cd.ShowDialog() == DialogResult.OK)
                    {
                        dgvGroups.Rows[e.RowIndex].Cells["ColColor"].Style.BackColor = cd.Color;
                        dgvGroups.Rows[e.RowIndex].Cells["ColColor"].Style.SelectionBackColor = cd.Color;
                        dgvGroups.Rows[e.RowIndex].Cells["ColColor"].Value = ColorTranslator.ToHtml(cd.Color);
                    }
                }
            }
            // 삭제 버튼 클릭 시
            else if (colName == "ColDelete")
            {
                dgvGroups.Rows.RemoveAt(e.RowIndex);
            }
        }

        private void BtnCreate_Click(object sender, EventArgs e)
        {
            // 유효성 검사
            if (string.IsNullOrWhiteSpace(txtProjectName.Text))
            {
                MessageBox.Show("프로젝트 이름을 입력해주세요.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvGroups.Rows.Count == 0)
            {
                MessageBox.Show("최소 1개 이상의 그룹이 필요합니다.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ProjectConfig 객체 생성 및 데이터 바인딩
            CreatedConfig = new ProjectConfig();
            CreatedConfig.Metadata.ProjectName = txtProjectName.Text.Trim();
            CreatedConfig.Metadata.Description = txtDescription.Text.Trim();

            foreach (DataGridViewRow row in dgvGroups.Rows)
            {
                string groupName = row.Cells["ColName"].Value?.ToString() ?? "Untitled";
                string hexColor = row.Cells["ColColor"].Value?.ToString() ?? "#FFFFFF";

                CreatedConfig.Groups.Add(new PcGroup
                {
                    Name = groupName,
                    ColorHex = hexColor
                });
            }

            // 다이얼로그 결과를 OK로 설정하고 창 닫기
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}