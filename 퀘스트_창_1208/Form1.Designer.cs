using System.Xml.Linq;

namespace 퀘스트_창_1208
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            panel1 = new Panel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            menuStrip1 = new MenuStrip();
            check_box_add = new ToolStripMenuItem();
            thichly_text = new ToolStripMenuItem();
            line_down = new ToolStripMenuItem();
            headControl1 = new HeadControl();
            textBox1 = new TextBox();
            notifyIcon_Quest = new NotifyIcon(components);
            contextMenuStrip1 = new ContextMenuStrip(components);
            실행ToolStripMenuItem = new ToolStripMenuItem();
            종료ToolStripMenuItem = new ToolStripMenuItem();
            panel1.SuspendLayout();
            menuStrip1.SuspendLayout();
            contextMenuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.SkyBlue;
            panel1.Controls.Add(flowLayoutPanel1);
            panel1.Controls.Add(menuStrip1);
            panel1.Controls.Add(headControl1);
            panel1.Controls.Add(textBox1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(474, 575);
            panel1.TabIndex = 1;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = Color.Transparent;
            flowLayoutPanel1.Location = new Point(12, 280);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(388, 283);
            flowLayoutPanel1.TabIndex = 3;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { check_box_add, thichly_text, line_down });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(474, 24);
            menuStrip1.TabIndex = 2;
            menuStrip1.Text = "menuStrip1";
            // 
            // check_box_add
            // 
            check_box_add.Name = "check_box_add";
            check_box_add.Size = new Size(58, 20);
            check_box_add.Text = "tickBox";
            check_box_add.Click += check_box_add_Click;
            // 
            // thichly_text
            // 
            thichly_text.Font = new Font("맑은 고딕", 9F, FontStyle.Bold, GraphicsUnit.Point, 129);
            thichly_text.Name = "thichly_text";
            thichly_text.Size = new Size(43, 20);
            thichly_text.Text = "굵게";
            thichly_text.Click += thichly_text_Click;
            // 
            // line_down
            // 
            line_down.Font = new Font("맑은 고딕", 9F, FontStyle.Underline, GraphicsUnit.Point, 129);
            line_down.Name = "line_down";
            line_down.Size = new Size(43, 20);
            line_down.Text = "밑줄";
            line_down.Click += line_down_Click;
            // 
            // headControl1
            // 
            headControl1.BackColor = Color.CornflowerBlue;
            headControl1.Dock = DockStyle.Top;
            headControl1.Location = new Point(0, 0);
            headControl1.Name = "headControl1";
            headControl1.Size = new Size(474, 50);
            headControl1.TabIndex = 1;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(12, 89);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(388, 185);
            textBox1.TabIndex = 0;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // notifyIcon_Quest
            // 
            notifyIcon_Quest.ContextMenuStrip = contextMenuStrip1;
            notifyIcon_Quest.Icon = (Icon)resources.GetObject("notifyIcon_Quest.Icon");
            notifyIcon_Quest.Text = "notifyIcon1";
            notifyIcon_Quest.Visible = true;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { 실행ToolStripMenuItem, 종료ToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(99, 48);
            // 
            // 실행ToolStripMenuItem
            // 
            실행ToolStripMenuItem.Name = "실행ToolStripMenuItem";
            실행ToolStripMenuItem.Size = new Size(98, 22);
            실행ToolStripMenuItem.Text = "실행";
            실행ToolStripMenuItem.Click += 실행ToolStripMenuItem_Click;
            // 
            // 종료ToolStripMenuItem
            // 
            종료ToolStripMenuItem.Name = "종료ToolStripMenuItem";
            종료ToolStripMenuItem.Size = new Size(98, 22);
            종료ToolStripMenuItem.Text = "종료";
            종료ToolStripMenuItem.Click += 종료ToolStripMenuItem_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(474, 575);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            contextMenuStrip1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private HeadControl headControl1;
        private Panel panel1;
        private TextBox textBox1;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem 실행ToolStripMenuItem;
        private ToolStripMenuItem 종료ToolStripMenuItem;
        protected internal NotifyIcon notifyIcon_Quest;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem check_box_add;
        private ToolStripMenuItem thichly_text;
        private ToolStripMenuItem line_down;
        private FlowLayoutPanel flowLayoutPanel1;
    }
}