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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            //크기가 10인 문자열 배열 생성
            string[] arr = new string[10];
            //1번
            arr[1] = "동해 물과 백두산이".IndexOf("백두산").ToString();
            //2번
            arr[2] = "토요일에 먹는 토마토".LastIndexOf("토").ToString();
            //3번
            arr[3] = "질서 있는 퇴장".Contains("퇴").ToString();
            //4번
            arr[4] = "그 사람의 그림자는 그랬다.".Replace("그", "이").ToString();
            //5번
            arr[5] = "삼성 갤럭시".Insert(2, "애플");
            //6
            string s = "오늘은 왠지 더 배고프다";
            arr[6] = s.Remove(s.IndexOf("더"), 2);
            //7
            string[] parts = "이름, 나이, 전화번호".Split(',');
            arr[7] = parts[0].Trim();
            arr[8] = parts[1].Trim();
            arr[9] = parts[2].Trim();
            //8
            arr[9] = "우리 나라 만세".Substring(2, 4);

            textBox1.Clear();
            foreach(string item in arr)
            {
                textBox1.AppendText(item + Environment.NewLine);
            }
        }
    }
}
