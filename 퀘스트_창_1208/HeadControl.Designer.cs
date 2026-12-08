namespace 퀘스트_창_1208
{
    partial class HeadControl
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

        #region 구성 요소 디자이너에서 생성한 코드

        /// <summary> 
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            Label_Exit_X = new Label();
            label_Maximize = new Label();
            Label_Lower_window_ = new Label();
            SuspendLayout();
            // 
            // Label_Exit_X
            // 
            Label_Exit_X.Dock = DockStyle.Right;
            Label_Exit_X.Font = new Font("휴먼둥근헤드라인", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 129);
            Label_Exit_X.ForeColor = SystemColors.ButtonFace;
            Label_Exit_X.Location = new Point(374, 0);
            Label_Exit_X.Name = "Label_Exit_X";
            Label_Exit_X.Size = new Size(50, 50);
            Label_Exit_X.TabIndex = 1;
            Label_Exit_X.Text = "X";
            Label_Exit_X.TextAlign = ContentAlignment.MiddleCenter;
            Label_Exit_X.Click += Label_Exit_X_Click;
            // 
            // label_Maximize
            // 
            label_Maximize.Dock = DockStyle.Right;
            label_Maximize.Font = new Font("휴먼둥근헤드라인", 36F, FontStyle.Regular, GraphicsUnit.Point, 129);
            label_Maximize.ForeColor = SystemColors.ButtonFace;
            label_Maximize.Location = new Point(324, 0);
            label_Maximize.Name = "label_Maximize";
            label_Maximize.Size = new Size(50, 50);
            label_Maximize.TabIndex = 2;
            label_Maximize.Text = "◻";
            label_Maximize.TextAlign = ContentAlignment.MiddleCenter;
            label_Maximize.Click += picture_Maximize_Click;
            // 
            // Label_Lower_window_
            // 
            Label_Lower_window_.Dock = DockStyle.Right;
            Label_Lower_window_.Font = new Font("휴먼둥근헤드라인", 36F, FontStyle.Regular, GraphicsUnit.Point, 129);
            Label_Lower_window_.ForeColor = SystemColors.ButtonFace;
            Label_Lower_window_.Location = new Point(274, 0);
            Label_Lower_window_.Name = "Label_Lower_window_";
            Label_Lower_window_.Size = new Size(50, 50);
            Label_Lower_window_.TabIndex = 3;
            Label_Lower_window_.Text = "-";
            Label_Lower_window_.TextAlign = ContentAlignment.MiddleCenter;
            Label_Lower_window_.Click += Label_Lower_window__Click;
            // 
            // HeadControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.CornflowerBlue;
            Controls.Add(Label_Lower_window_);
            Controls.Add(label_Maximize);
            Controls.Add(Label_Exit_X);
            Name = "HeadControl";
            Size = new Size(424, 50);
            Load += HeadControl_Load;
            ResumeLayout(false);
        }

        #endregion
        private Label Label_Exit_X;
        private Label label_Maximize;
        private Label Label_Lower_window_;
    }
}