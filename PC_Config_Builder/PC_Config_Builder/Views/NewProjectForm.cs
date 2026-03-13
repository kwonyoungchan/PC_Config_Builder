using PC_Config_Builder.Models;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PC_Config_Builder.Views
{
    public partial class NewProjectForm : Form
    {
        public ProjectConfig CreatedConfig { get; private set; }
        private int groupCounter = 1;

        public NewProjectForm()
        {
            InitializeComponent();
            SetupDataGridView();

            // 초기 그룹 1개 기본 추가 (Color.LightBlue를 넘기더라도 내부에서 Hex로 자동 변환됨)
            AddGroupRow($"new_group{groupCounter++}", Color.LightBlue);
        }

        private void SetupDataGridView()
        {
            // [수정 1] 표 꽉 채우기 및 헤더 스타일 (볼드, 중앙 정렬)
            dgvGroups.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGroups.ColumnHeadersDefaultCellStyle.Font = new Font("맑은 고딕", 10F, FontStyle.Bold);
            dgvGroups.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // 셀 내용들도 깔끔하게 중앙 정렬
            dgvGroups.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvGroups.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ColName",
                HeaderText = "그룹 이름",
                FillWeight = 50, // 비율 설정
                SortMode = DataGridViewColumnSortMode.NotSortable
            });

            dgvGroups.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "ColColor",
                HeaderText = "색상 설정",
                FillWeight = 30, // 비율 설정
                FlatStyle = FlatStyle.Flat,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });

            // [수정 2] 삭제 버튼 강조 (빨간 배경, 흰색 볼드체 X)
            DataGridViewButtonColumn deleteCol = new DataGridViewButtonColumn
            {
                Name = "ColDelete",
                HeaderText = "삭제",
                FillWeight = 20, // 비율 설정
                Text = "X",
                UseColumnTextForButtonValue = true,
                FlatStyle = FlatStyle.Flat
            };
            deleteCol.DefaultCellStyle.BackColor = Color.Crimson;
            deleteCol.DefaultCellStyle.ForeColor = Color.White;
            deleteCol.DefaultCellStyle.SelectionBackColor = Color.Crimson; // 클릭/선택 시에도 빨간색 유지
            deleteCol.DefaultCellStyle.SelectionForeColor = Color.White;
            deleteCol.DefaultCellStyle.Font = new Font("맑은 고딕", 10F, FontStyle.Bold);

            dgvGroups.Columns.Add(deleteCol);
        }

        private void AddGroupRow(string name, Color color)
        {
            int rowIndex = dgvGroups.Rows.Add();
            DataGridViewRow row = dgvGroups.Rows[rowIndex];

            row.Cells["ColName"].Value = name;

            // [수정 3] 색상 텍스트를 ColorName 대신 항상 Hex 코드(#...)로 변환하여 삽입
            string hexColor = ColorTranslator.ToHtml(color);

            row.Cells["ColColor"].Style.BackColor = color;
            row.Cells["ColColor"].Style.SelectionBackColor = color;
            row.Cells["ColColor"].Value = hexColor;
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
                    // 기존 셀의 Hex 문자열을 다시 Color 객체로 파싱하여 초기값 설정
                    string hexColor = dgvGroups.Rows[e.RowIndex].Cells["ColColor"].Value.ToString();
                    try
                    {
                        cd.Color = ColorTranslator.FromHtml(hexColor);
                    }
                    catch
                    {
                        cd.Color = Color.White; // 파싱 실패 시 기본값
                    }

                    if (cd.ShowDialog() == DialogResult.OK)
                    {
                        // 새로 선택한 색상을 Hex 코드로 변환하여 다시 저장
                        string newHexColor = ColorTranslator.ToHtml(cd.Color);
                        dgvGroups.Rows[e.RowIndex].Cells["ColColor"].Style.BackColor = cd.Color;
                        dgvGroups.Rows[e.RowIndex].Cells["ColColor"].Style.SelectionBackColor = cd.Color;
                        dgvGroups.Rows[e.RowIndex].Cells["ColColor"].Value = newHexColor;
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