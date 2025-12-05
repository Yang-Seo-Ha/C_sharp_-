using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Cache;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    enum Game
    {
        Rock,
        Scissors,
        Papers
    }
    public partial class Form2 : Form
    {
        //전역변수 생성
        Game game;
        Random rand = new Random();
        int heroScore = 0;  
        int bossScore = 0;
        public Form2()
        {
           
            //시작
            InitializeComponent();
            textBox1.Text = "게임을 시작하세요!";
            

        }

        //버튼 클릭시 
        private void button1_Click(object sender, EventArgs e)
        {
            // 가위 눌렀을 때 기능
            game = Game.Scissors;
            Play(game);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // 바위 눌렀을 때 기능
            game = Game.Rock;
            Play(game);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // 보 눌렀을 때 기능
            game = Game.Papers;
            Play(game);
        }



        //마왕의 선택
        Game GetComputer()
        {
            int r = rand.Next(0, 3);
            return (Game)r;
        }


        //게임플레이
        void Play(Game user)
        {
            Game boss = GetComputer();
        
            int result = Judge(user, boss);


            if (result == 0)
            {
                textBox1.Text = $"마왕의 선택 = {boss}\r\n비겼습니다!";
                textBox2.Text = heroScore.ToString();
                textBox3.Text = bossScore.ToString();
                return;
            }

            else if (result == 1)
            {
                textBox1.Text = $"마왕의 선택 = {boss}\r\n마왕의 승리..! 으아아 분하다!!";
                bossScore += 1;
                textBox2.Text = heroScore.ToString();
                textBox3.Text = bossScore.ToString();

            }

            else
            {
                textBox1.Text = $"마왕의 선택 = {boss}\r\n용사의 승리!";
                heroScore += 1;
                textBox2.Text = heroScore.ToString();
                textBox3.Text = bossScore.ToString();

            }
            // 점수 표시
            textBox2.Text = heroScore.ToString();
            textBox3.Text = bossScore.ToString();

            // 3점 되면 초기화
            if ( bossScore >= 3)
            {
                textBox1.Text += "\r\n마왕이 우주를 정복했다ㅜㅜㅜ";
                heroScore = 0;
                bossScore = 0;
                textBox2.Text = "0";
                textBox3.Text = "0";
            }

            if(heroScore >= 3)
            {
                textBox1.Text += "\r\n용사가 우주를 구했다~~";
                heroScore = 0;
                bossScore = 0;
                textBox2.Text = "0";
                textBox3.Text = "0";
            }


        }


        //가위바위보 판정 로직
        int Judge(Game user, Game boss)
        {
            // user, boss는 enum이지만 내부적으로 숫자(int)이므로 바로 계산 가능
            int result = ((int)user - (int)boss + 3) % 3;

            return result;
            // 0 = 비김
            // 1 = 사용자 패
            // 2 = 사용자 승
        }
    }
}
/*
private System.Windows.Forms.TextBox textBox1; -> 전체 창/ 
"게임을 시작해보세요!" 띄우기
사용자가 가위, 바위, 보 중에서 하나를 선택하면
마왕의 선택: 가위
비겼습니다!
이렇게 출력. 
이긴 쪽에 1점 추가. 무승부는 변화 없음. 
한쪽이 3점을 얻으면 점수 초기화 하기
private System.Windows.Forms.Label label1; -> 용사 글자
private System.Windows.Forms.Label label2; -> 마왕 글자
private System.Windows.Forms.TextBox textBox2; -> 용사 점수/ 업데이트 필요
private System.Windows.Forms.TextBox textBox3; -> 마왕 점수/ 업데이트 필요
private System.Windows.Forms.Button button1; -> 가위
private System.Windows.Forms.Button button2; -> 바위
private System.Windows.Forms.Button button3; -> 보
*/