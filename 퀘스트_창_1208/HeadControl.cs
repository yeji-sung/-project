using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace 퀘스트_창_1208
{
    public partial class HeadControl : UserControl
    {
        Action func_close;

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(
            IntPtr hWnd,
            int Msg,
            IntPtr wParam,
            IntPtr lParam);

        private const int WM_NCLBUTTONDOWN = 0x00A1;
        private const int HTCAPTION = 0x0002;

        public HeadControl()
        {
            InitializeComponent();

            this.MouseDown += HeadControl_MouseDown;
        }

        private void HeadControl_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            ReleaseCapture();

            SendMessage(
                FindForm()!.Handle,
                WM_NCLBUTTONDOWN,
                (IntPtr)HTCAPTION,
                IntPtr.Zero);
        }

        private void HeadControl_Load(object sender, EventArgs e)
        {

        }

        public void setDelegateCloseFunc(Action func)
        {
            func_close = func;

        }

        private void Label_Exit_X_Click(object sender, EventArgs e)
        { // 창 닫기 버튼 X 누르면 나가짐
            func_close();
        }

        private void picture_Maximize_Click(object sender, EventArgs e)
        {//최대화 최소화 버튼
            Form? form = this.FindForm();

            if (form == null)
                return;

            if (form.WindowState == FormWindowState.Maximized)
            {
                form.WindowState = FormWindowState.Normal;
            }
            else
            {
                form.WindowState = FormWindowState.Maximized;
            }
        }

        private void Label_Lower_window__Click(object sender, EventArgs e)
        {
            Form? form = FindForm();

            if (form != null)
                form.WindowState = FormWindowState.Minimized;
        }
    }
}