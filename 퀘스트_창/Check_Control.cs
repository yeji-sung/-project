using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Text;
using System.Windows.Forms;

namespace 퀘스트_창
{
    public partial class Check_Control : UserControl
    {
        public Check_Control()
        {
            InitializeComponent();
        }
        int checking_button;
        public int getchecking_button()
        {
            return checking_button;
        }


        private void tranpTextBox1_TextChanged(object sender, EventArgs e)
        {
            string check_text = tranpTextBox1.Text;

            check_text = check_text.Replace("\r\n", "\n");
        }
        //tranpTextBox1에 작성된 문자를 set, get을 이용하여 Form1로 내보내야 한다.
        //프로퍼티를 사용하지 않아야 한다.
        //checkBox에 True인지 False인지 get, set 해야 한다.

        string GetTextBox() { return tranpTextBox1.Text; }
        void SetTextBox(string setTextBox)
        { tranpTextBox1.Text = setTextBox; }

        string GStextBox;

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            //if (checkBox1.Checked = true)
            //{

            //}
        }
    }
}