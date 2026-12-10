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
        public Form1()
        {
            InitializeComponent();

            DateTime today = DateTime.Today;
            //자리 바뀌었을 때 한번씩 교체 해야함 파일 위치가 달라질 수도 있음.
            string folder = "C:\\student\\성예지\\Text_store";
            file_name_Pass = folder + "\\" + "save_file" + ".txt";

            //string check_folder = "C:\\student\\성예지\\check_store";
            //file_check_pass = check_folder + "\\" + "save_check_file" + ".txt";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            headControl1.setDelegateCloseFunc(new Action(closeWindowEvent));

            string file_Load;
            file_Load = ""; //초기화
                            //X로 누른 후 아이콘을 눌렀을 때 생성 파일에서 글 불러오기

            if (File.Exists(file_name_Pass))
            {
                using (StreamReader Tx_R = new StreamReader(new FileStream(file_name_Pass, FileMode.Open)/*파일오픈*/))
                {
                    while (Tx_R.EndOfStream == false)
                    {
                        string file_put_in = Tx_R.ReadLine();

                        file_Load += file_put_in;// + "\r\n";
                    }
                }
                //저장한 글 불러오기
                //textBox1.Text = file_Load;
                var jsonText = file_Load;
                var user = JsonConvert.DeserializeObject<Form1>(jsonText);


            }
            // 엔터를 친 구간에 \n을 넣어 방지한다?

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
         * 
         */
        private void 실행ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openWindowEvent();
        }

        bool real_close = false;
        private void 종료ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            real_close = true;
            closeWindowEvent();
        }

        public void closeWindowEvent()
        {
            this.Close();
        }

        private void openWindowEvent()
        {
            //this.Visible = true;
            this.Show();
            this.WindowState = FormWindowState.Normal;
            this.Activate();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (real_close == false)
            {
                e.Cancel = true;//창 안닫음
                this.Hide();
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {//글을 작성한 후 X를 눌렀을 때 작성 했던 글을 저장시켜 프로그램을 실행 시켰을 시 작성한 글 불러오기?
         //textBox1에(예시: 단어 공부 하기) 쓴 글을 생성 파일에 저장.


            //저장하기 위해 파일 생성
            using (StreamWriter Tx_W = new StreamWriter(new FileStream(file_name_Pass, FileMode.Create)/*파일 생성*/))
            {
                //textBox1에 들어간 글을 string변수 에 저장
                 string save_text = textBox1.Text;

                //\r\n을 \n으로 바꾸기
                save_text = save_text.Replace("\r\n", "\n");

                JObject sonSpec = new JObject(
                     new JProperty("내용1", save_text)// save_text 이거 아닌거 같은데 하..........
                     //,
                     //new JProperty("내용2", save_text),
                     //new JProperty("내용3", save_text)
                     );
                //string변수를 생성된 파일에 저장.
                Tx_W.Write(sonSpec.ToString()); //쓰다

               // File.WriteAllText("C:\\student\\성예지\\check_store" + ".json", sonSpec.ToString());

            }
        }

        private void check_box_add_Click(object sender, EventArgs e)
        {// 누르면 체크박스가 나옴
            CCB();
        }

        /*
         * 체크박스가 나왔을 때 내가 삭제 할 때 까지 유지
         * 체크박스를 어떻게 유지하는가...
         * 
         * 왜 배경색과 같아지는 가?
         * 모르겠다...
         * 
         */
        private void CCB()
        {//체크박스 생성 코드
            Check_Control ccb = new();
            ccb.BackColor = Color.Transparent;
            ccb.Name = "ccb1";
            ccb.Size = new Size(373, 29);
            flowLayoutPanel1.Controls.Add(ccb);
        }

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
        //굵은 줄이 있을 때 밑줄이 지워짐 이 반대로도 똑같음
        //만약 밑줄이 눌려있는 상태에서 굵게 버튼을 눌렀을 때 밑줄은 지워지지 않아야함

        //체크 표시
        //작성한 할 일에 체크 표시를 넣을 수 있게 한다.
        //아이콘 목록을 만들어 체크표시 기능을 넣는다.
        //체크 표시 아이콘을 누르면 체크 표시 기능 생성

        //아이콘이 들어갈 툴박스 제작
        //클릭하면 체크박스 생성
    }
}