using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.InteropServices.JavaScript;
using System.Text;
using System.Windows.Forms;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace 퀘스트_창
{
    public partial class Form1 : Form
    {
        string file_name_Pass;
        string file_check_pass;
        /// <summary>
        /// 동작
        /// </summary>
        public Form1()
        {
            InitializeComponent();

            DateTime today = DateTime.Today;
            //자리 바뀌었을 때 한번씩 교체 해야함 파일 위치가 달라질 수도 있음.
            string folder = "C:\\student\\성예지\\C#\\퀘스트_창\\Text_store";
            file_name_Pass = folder + "\\" + "save_file" + ".txt";
        }
        /// <summary>
        /// load
        /// </summary>
        private void Form1_Load(object sender, EventArgs e)
        {
            headControl1.setDelegateCloseFunc(new Action(closeWindowEvent));

            string file_Load;
            file_Load = ""; //초기화
                            //X로 누른 후 아이콘을 눌렀을 때 생성 파일에서 글 불러오기

            if (File.Exists(file_name_Pass))
            {
                //저장한 글 불러오기
                var jsonText = file_Load;
                using (StreamReader Tx_R = new StreamReader(new FileStream(file_name_Pass, FileMode.Open)))
                {
                    {
                        using (JsonTextReader reader = new JsonTextReader(Tx_R))
                        {
                            JObject json = (JObject)JToken.ReadFrom(reader);

                            string _db = (string)json["내용1"].ToString();

                            file_Load += _db;// + "\r\n";
                        }
                        textBox1.Text = file_Load;
                    }
                    Tx_R.Close();
                }
            }

            string checkfile_Load;
            checkfile_Load = ""; //초기화

            if (File.Exists(file_check_pass))
            {

            }
        }

        /*
         * 체크박스 저장은?
         * 파일을 하나하나 만들어야하나?
         * 리스트를 이용해야 할까?
         * 내가 체크박스를 추가해 문장을 썼을 때 종료 후 다시 들어와도 추가한 체크박스가 남아 있어야 한다.
         */
        /// <summary>
        /// 동작
        /// </summary>
        private void 실행ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openWindowEvent();
        }

        bool real_close = false;
        /// <summary>
        /// 동작
        /// </summary>
        private void 종료ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            real_close = true;
            closeWindowEvent();
        }
        /// <summary>
        /// 동작
        /// </summary>
        public void closeWindowEvent()
        {
            this.Close();
        }
        /// <summary>
        /// 동작
        /// </summary>
        private void openWindowEvent()
        {
            this.Show();
            this.WindowState = FormWindowState.Normal;
            this.Activate();
        }
        /// <summary>
        /// 동작
        /// </summary>
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (real_close == false)
            {
                e.Cancel = true;//창 안닫음
                this.Hide();
            }
        }
        /// <summary>
        /// save
        /// </summary>
        private void textBox1_TextChanged(object sender, EventArgs e)
        {//글을 작성한 후 X를 눌렀을 때 작성 했던 글을 저장시켜 프로그램을 실행 시켰을 시 작성한 글 불러오기?
         //textBox1에(예시: 단어 공부 하기) 쓴 글을 생성 파일에 저장.

            //저장하기 위해 파일 생성
            using (StreamWriter Tx_W = new StreamWriter(new FileStream(file_name_Pass, FileMode.Create)/*파일 생성*/))
            {
                //textBox1에 들어간 글을 string변수 에 저장
                 string save_text = textBox1.Text;

                //\r\n을 \n으로 바꾸기 T1
                save_text = save_text.Replace("\r\n", "\n");

                JObject sonSpec = new JObject();
                sonSpec.Add(new JProperty("내용1", save_text));

                //T2
                int chkCount = 1;

                JArray jArray = new JArray();
                JObject jcheckob = new JObject();

                foreach (Control control in flowLayoutPanel1.Controls)
                {
                    //jcheckob.Add(new JProperty("chk" + i, "aaa"));
                    if (control is Check_Control ccb)
                    {
                        jcheckob.Add(new JProperty(
                            "chk" + chkCount,
                            ccb.Controls.OfType<TextBox>().FirstOrDefault()?.Text ?? ""
                            ));
                        
                        jArray.Add(jcheckob);
                    }
                }

                sonSpec.Add(new JProperty("체크박스내용", jArray));

                Tx_W.Write(sonSpec.ToString()); //쓰다
                Tx_W.Close();
            }
        }
        /// <summary>
        /// 동작
        /// </summary>
        private void check_box_add_Click(object sender, EventArgs e)
        {// 누르면 체크박스가 나옴
            CCB();

        }
        /// <summary>
        /// 동작
        /// </summary>
        private void CCB()
        {//체크박스 생성 코드
            Check_Control ccb = new();
            ccb.BackColor = Color.Transparent;
            ccb.Name = "ccb" + (flowLayoutPanel1.Controls.Count + 1);
            ccb.Size = new Size(373, 29);
            flowLayoutPanel1.Controls.Add(ccb);
        }
        /// <summary>
        /// 동작
        /// </summary>
        private void thichly_text_Click(object sender, EventArgs e)
        {
            Font Ft_B = new Font(textBox1.Font, FontStyle.Bold);
            //FontStyle Ft_B = FontStyle.Bold;
            if (textBox1.Font.Bold)
            {
                textBox1.Font = new Font(textBox1.Font, FontStyle.Regular);
            }
            else
            {
                textBox1.Font = Ft_B;
            }
        }
        /// <summary>
        /// 동작
        /// </summary>
        private void line_down_Click(object sender, EventArgs e)
        {
            Font Ft_U = new Font(textBox1.Font, FontStyle.Underline);
            if (textBox1.Font.Underline)
            {
                textBox1.Font = new Font(textBox1.Font, FontStyle.Regular);
            }
            else
            {
                textBox1.Font = Ft_U;
            }
        }
    }
}