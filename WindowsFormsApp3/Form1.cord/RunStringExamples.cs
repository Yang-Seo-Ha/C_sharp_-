using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp3
{
    internal class RunStringExamples
    {
        public static string BuildResult()
        {
            string[] arr = new string[10];

            // 1번
            arr[1] = "동해 물과 백두산이".IndexOf("백두산").ToString();
            // 2번
            arr[2] = "토요일에 먹는 토마토".LastIndexOf("토").ToString();
            // 3번
            arr[3] = "질서 있는 퇴장".Contains("퇴").ToString();
            // 4번
            arr[4] = "그 사람의 그림자는 그랬다.".Replace("그", "이");
            // 5번
            arr[5] = "삼성 갤럭시".Insert(2, "애플");
            // 6번
            string s = "오늘은 왠지 더 배고프다";
            arr[6] = s.Remove(s.IndexOf("더"), 2);
            // 7번
            string[] parts = "이름, 나이, 전화번호".Split(',');
            arr[7] = parts[0].Trim();
            arr[8] = parts[1].Trim();
            arr[9] = parts[2].Trim();
            // 8번 (마지막 값 덮어쓰기)
            arr[9] = "우리 나라 만세".Substring(2, 4);

            // 배열을 줄바꿈으로 합쳐서 한 문자열로 리턴
            return string.Join(Environment.NewLine, arr);
        }
    }
}

