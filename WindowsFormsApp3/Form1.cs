using System;
using System.Drawing.Text;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // 여러 줄 사용
            textBox1.Multiline = true;

            // 1번 과제
            textBox1.AppendText(RunStringExamples.BuildResult());
            textBox1.AppendText(Environment.NewLine + Environment.NewLine);

            // 2번 과제
            textBox1.AppendText(RunQuoteExamples.BuildResult());
            textBox1.AppendText(Environment.NewLine + Environment.NewLine);

            // 3번 과제
            int a = 17;
            int b = 5;
            int[] results = MyFunctions.DivideInts(a, b);
            int quotient = results[0];
            int remainder = results[1];

            textBox1.AppendText($"첫 번째 수: {a}{Environment.NewLine}");
            textBox1.AppendText($"두 번째 수: {b}{Environment.NewLine}");
            textBox1.AppendText($"몫: {quotient}{Environment.NewLine}");
            textBox1.AppendText($"나머지: {remainder}{Environment.NewLine}");
            textBox1.AppendText(Environment.NewLine);



        }
        // 4번 과제: 동전 던지기 
        private void button1_Click(object sender, EventArgs e)
        {

        }

        //5번 과제
        private void buttonRun_Click(object sender, EventArgs e)
        {
            bool finalValue;
            if (!string.IsNullOrWhiteSpace(textBoxInput.Text))
            {
                bool parsed;
                if (!bool.TryParse(textBoxInput.Text, out parsed))
                {
                    textBoxResult.Text = "true 또는 false만 입력 가능";
                    return;
                }
                finalValue = parsed;

            }
            else
            {
                //text가 비어잇으면 라디오
                if (radioTrue.Checked)
                    finalValue = true;
                else if (radioFalse.Checked)
                    finalValue = false;
                else
                {
                    textBoxResult.Text = "값을 입력하거나 true/false 중 하나 선택 ㄱ";
                    return;

                }
            }
            bool gameResult = IF.CoinGame(finalValue);

            // --- 4) 결과 출력 ---
            textBoxResult.Text = gameResult ? "승리" : "패배";

        }

    }
}
