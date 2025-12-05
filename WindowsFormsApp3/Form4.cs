using System;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public partial class Form4 : Form
    {
        // 랜덤 점수 생성용
        Random rand = new Random();

        public Form4()
        {
            InitializeComponent();

            // numericUpDown 기본값 세팅
            numericUpDown1.Minimum = 1;
            numericUpDown1.Maximum = 100;
            numericUpDown1.Value = 5;
        }

        // 과제 요구: "이름과 성적을 입력하면 위와 같은 문자열을 만들어주는 함수"
        string MakeScoreLine(string name, int score)
        {
            return $"{name}의 점수: {score}점";
        }

        // 버튼 클릭 시: 학생 n명의 가짜 성적 생성
        private void button1_Click(object sender, EventArgs e)
        {
            int n = (int)numericUpDown1.Value;   // 학생 수
            dataGridView1.Rows.Clear();         // 표 초기화

            StringBuilder sb = new StringBuilder();

            for (int i = 1; i <= n; i++)
            {
                string name = $"학생{i}";

                int kor = rand.Next(0, 101);
                int math = rand.Next(0, 101);
                int eng = rand.Next(0, 101);
                int sci = rand.Next(0, 101);
                int soc = rand.Next(0, 101);

                // 표에 한 줄 추가
                dataGridView1.Rows.Add(name, kor, math, eng, sci, soc);

                // 설명 텍스트 (여기선 국어 점수 기준 예시)
                sb.AppendLine(MakeScoreLine(name, kor));
            }

            
        }
    }
}
