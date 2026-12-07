namespace CSharpBasic7th
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Ctrl + K + C 선액 영역 주석 처리
            //Ctrl + K + U 선택 영역 주석 해제
            /* 주석된 내용 */ 
            //Alt + 위 아래 방향키 줄바꿈
            //Shift + Alt + 방향키 블록 선택

            //Console.Write(""); => 화면에 문자열 출력후 커서 유지.
            //Console.WriteLine(""); => 화면에 문자열 출력 후 다음줄로.
            //Console.ReadLine(""); => 키보드 입력을 기다린 뒤 Enter키를 기준으로 입력받음
            //Console.Clear(); => 화면 지우기

            string name = Console.ReadLine();
            Console.WriteLine("안녕하세요. 당신의 이름은 무엇입니까?");
            Console.Clear();
            Console.Write("반갑습니다 " + name + "님");
            Console.ReadLine();
        }
    }
}
