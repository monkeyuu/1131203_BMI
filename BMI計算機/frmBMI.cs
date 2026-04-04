using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace BMI計算機
{
    public partial class frmBMI : Form
    {
        bool isChinese = true;
        public frmBMI()
        {
            InitializeComponent();
        }


        private void btnRun_Click(object sender, EventArgs e)
        {
            double heightValue, weightValue;

            // 驗證身高
            if (!double.TryParse(txtHeight.Text, out heightValue) || heightValue <= 0)
            {
                MessageBox.Show(isChinese ? "請輸入有效的身高數值。" : "Please enter a valid height.",
                                isChinese ? "輸入錯誤" : "Input Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 驗證體重
            if (!double.TryParse(txtWeight.Text, out weightValue) || weightValue <= 0)
            {
                MessageBox.Show(isChinese ? "請輸入有效的體重數值。" : "Please enter a valid weight.",
                                isChinese ? "輸入錯誤" : "Input Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            double heightInMeters = heightValue / 100.0;
            double bmi = weightValue / (heightInMeters * heightInMeters);

            string status = "";
            Color displayColor = Color.Black;

            // 判斷等級與語言
            if (bmi < 18.5)
            {
                status = isChinese ? "體重過輕" : "Underweight";
                displayColor = Color.Blue;
            }
            else if (bmi < 24)
            {
                status = isChinese ? "健康體位" : "Normal";
                displayColor = Color.Green;
            }
            else if (bmi < 27)
            {
                status = isChinese ? "過重" : "Overweight";
                displayColor = Color.LightCoral;
            }
            else if (bmi < 30)
            {
                status = isChinese ? "輕度肥胖" : "Mild Obesity";
                displayColor = Color.IndianRed;
            }
            else if (bmi < 35)
            {
                status = isChinese ? "中度肥胖" : "Moderate Obesity";
                displayColor = Color.Red;
            }
            else
            {
                status = isChinese ? "重度肥胖" : "Severe Obesity";
                displayColor = Color.DarkRed;
            }

            lblResult.Text = $"{bmi:F2} {status}";
            lblResult.ForeColor = displayColor;
        }

        private void btnzero_Click(object sender, EventArgs e)
        {
            txtHeight.Text = "";
            txtWeight.Text = "";
            lblResult.Text = "";
            
        }

        private void btnchi_Click(object sender, EventArgs e)
        {
            isChinese = true;
            UpdateUI();
        }

        // 英文按鈕邏輯
        private void btneng_Click(object sender, EventArgs e)
        {
            isChinese = false;
            UpdateUI();
        }

        // 統一更新介面文字的方法
        private void UpdateUI()
        {
            if (isChinese)
            {
                this.Text = "BMI計算機";
                lblHeight.Text = "身高(cm)"; // 根據你實際的 Label 名稱修改
                lblWeight.Text = "體重(kg)";
                lblBMI.Text = "身體質量指數(BMI)：";
                grpInput.Text = "輸入";
                grpOutput.Text = "計算結果";
                btnRun.Text = "計算";
                btnzero.Text = "歸零";
                btnRun.Width = 75;
                btnzero.Width = 60;
                lblResult.Location = new Point(173, 35);
                lblResult.Width = 145;
                lblBMI.Location = new Point(6, 42);
            }
            else
            {
                this.Text = "BMI Calculator";
                lblHeight.Text = "Height(cm)";
                lblWeight.Text = "Weight(kg)";
                lblBMI.Text = "BMI：";
                grpInput.Text = "Input";
                grpOutput.Text = "Result";
                btnRun.Text = "Calculate";
                btnzero.Text = "Reset";
                btnRun.Width = 90;
                btnzero.Width = 60;
                lblBMI.Location = new Point(30, 42);
                lblResult.Location = new Point(85, 35);
                lblResult.Width = 200;
            }

            // 如果切換語言時已經有計算結果，觸發重新計算以更新文字語言
            if (!string.IsNullOrEmpty(lblResult.Text))
            {
                btnRun.PerformClick();
            }
        }
        private void txtWeight_KeyDown(object sender, KeyEventArgs e)
        {
            // 檢查按下的是否為 Enter 鍵
            if (e.KeyCode == Keys.Enter)
            {
                // 執行計算按鈕的點擊事件
                btnRun.PerformClick();

                // 抑制原本的嗶聲（選用）
                e.SuppressKeyPress = true;
            }
        }

        private void grpOutput_Enter(object sender, EventArgs e)
        {

        }

        private void lblResult_Click(object sender, EventArgs e)
        {

        }
    }
}
