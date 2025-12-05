using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp3
{

    public partial class Form3 : Form
    {
        
        

        
        public Form3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Text = "월래 출근하기 싫다";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text = "화가 나도 출근해야 한다";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Text = "수도없이 출근하기 싫음";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Text = "목말라서 출근하기 싫음";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox1.Text = "금요일만 버티자";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            textBox1.Text = "집안일 DAY";
        }
        private void button7_Click(object sender, EventArgs e)
        {
            textBox1.Text = "일요일 저녁부턴 준월요일ㅜ";
        }

    }
}

