using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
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
        //그냥 여기에 쓰기, 저장을 추가해서 떨까...?
    }
}