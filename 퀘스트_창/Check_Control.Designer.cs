namespace 퀘스트_창
{
    partial class Check_Control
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

        #region 

        /// <summary> 
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            checkBox1 = new CheckBox();
            tranpTextBox1 = new TranPTextBox();
            SuspendLayout();
            // 
            // checkBox1
            // 
            checkBox1.AllowDrop = true;
            checkBox1.AutoSize = true;
            checkBox1.Font = new Font("맑은 고딕", 50F);
            checkBox1.Location = new Point(3, 8);
            checkBox1.Name = "checkBox1";
            checkBox1.RightToLeft = RightToLeft.No;
            checkBox1.Size = new Size(15, 14);
            checkBox1.TabIndex = 0;
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // tranpTextBox1
            // 
            tranpTextBox1.AllowDrop = true;
            tranpTextBox1.BackColor = Color.Transparent;
            tranpTextBox1.ForeColor = Color.Black;
            tranpTextBox1.Location = new Point(24, 3);
            tranpTextBox1.Multiline = true;
            tranpTextBox1.Name = "tranpTextBox1";
            tranpTextBox1.Size = new Size(345, 23);
            tranpTextBox1.TabIndex = 2;
            tranpTextBox1.TextChanged += tranpTextBox1_TextChanged;
            // 
            // Check_Control
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            Controls.Add(tranpTextBox1);
            Controls.Add(checkBox1);
            Name = "Check_Control";
            Size = new Size(373, 29);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox checkBox1;
        private TranPTextBox tranpTextBox1;
    }
}