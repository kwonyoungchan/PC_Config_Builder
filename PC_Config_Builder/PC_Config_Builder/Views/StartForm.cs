using PC_Config_Builder.Managers;
using PC_Config_Builder.Models;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace PC_Config_Builder.Views
{
    public partial class StartForm : Form
    {
        public StartForm()
        {
            // Designer.cs에 정의된 컨트롤들을 초기화합니다.
            InitializeComponent();

            // 폼이 생성될 때 저장된 프로젝트 파일이 있는지 검사합니다.
            CheckSavedProjects();
        }

        private void CheckSavedProjects()
        {
            // ConfigManager를 통해 Projects 폴더 내의 xml 파일 목록을 가져옵니다.
            List<string> savedFiles = ConfigManager.GetSavedProjectFiles();

            if (savedFiles.Count > 0)
            {
                btnLoad.Enabled = true;
                cmbProjects.Items.AddRange(savedFiles.ToArray());
                cmbProjects.SelectedIndex = 0; // 첫 번째 항목 기본 선택
            }
            else
            {
                btnLoad.Enabled = false;
                btnLoad.Text = "불러오기 (저장된 파일 없음)";
            }
        }

        private void BtnNew_Click(object sender, EventArgs e)
        {
            NewProjectForm newProjForm = new NewProjectForm();
            if (newProjForm.ShowDialog() == DialogResult.OK)
            {
                // 여기서 newProjForm.CreatedConfig 를 MainForm으로 넘기면 됩니다!
                MessageBox.Show($"[{newProjForm.CreatedConfig.Metadata.ProjectName}] 프로젝트 설정 완료. 메인 폼으로 이동합니다.");

                MainForm mainForm = new MainForm(newProjForm.CreatedConfig);
                mainForm.Show();
                this.Hide();
            }
        }

        private void BtnLoad_Click(object sender, EventArgs e)
        {
            // 불러오기 버튼을 숨기고, 콤보박스와 열기 버튼을 보여줌 (UI 전환)
            btnLoad.Visible = false;
            cmbProjects.Visible = true;
            btnConfirmLoad.Visible = true;
        }

        private void BtnConfirmLoad_Click(object sender, EventArgs e)
        {
            string selectedFile = cmbProjects.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(selectedFile)) return;

            ProjectConfig config = ConfigManager.LoadConfig(selectedFile);
            if (config != null)
            {
                MessageBox.Show($"[{selectedFile}] 프로젝트를 성공적으로 불러왔습니다!", "성공", MessageBoxButtons.OK, MessageBoxIcon.Information);

                MainForm mainForm = new MainForm(config);
                mainForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("파일을 불러오는 중 오류가 발생했습니다.", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}