using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace 퀘스트_창_1203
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
    }
}