using System;
using System.Collections.Generic;
using System.Text;
using WP = System.Windows.Forms.CreateParams;

namespace 퀘스트_창_1208
{
    public class TranPTextBox : TextBox
    {
        public TranPTextBox()
        {//Check_Control투명화 코드
            this.SetStyle(
                   ControlStyles.SupportsTransparentBackColor |
                   ControlStyles.OptimizedDoubleBuffer |
                   ControlStyles.AllPaintingInWmPaint |
                   ControlStyles.ResizeRedraw |
                   ControlStyles.UserPaint
                   , true
                   );

            this.BackColor = Color.Transparent;
            // this.ForeColor = Color.Blue;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            using (Brush b = new SolidBrush(this.ForeColor))
            {
                e.Graphics.DrawString(Text, this.Font, b, 0, 0);
            }
        }

    }
}