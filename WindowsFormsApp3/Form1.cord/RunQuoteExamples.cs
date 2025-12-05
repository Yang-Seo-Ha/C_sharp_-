using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp3
{
    internal class RunQuoteExamples
    {
        public static string BuildResult()
        {
            string st = "멈추지 않는 한 얼마나 천천히 가는지는 중요하지 않다. -공자";

            //1-1
            int hyphenIndex = st.IndexOf('-');
            string noAuthor = st.Remove(hyphenIndex).Trim();

            //1-2
            int start = st.IndexOf("얼마나");
            int end = st.IndexOf("가는지");
            string phrase = st.Substring(start, end - start);

            string[] words = phrase.Split(' ');
            string wordsLine = $"{words[0]}, {words[1]}, {words[2]}";

            //1-3
            string cleaned = st.Replace(".", "").Replace("-", "");
            string Comma_result = cleaned.Replace(' ', ',');

            // 여러 줄 문자열로 합쳐서 하나의 string으로 반환
            string[] lines = { noAuthor, wordsLine, Comma_result };
            return string.Join(Environment.NewLine, lines);
        }
    }
}
