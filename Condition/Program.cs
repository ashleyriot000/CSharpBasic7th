namespace Condition
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //if문 ()안에 반환값이 True일 때 분기.
            Console.Write("현재 온도를 측정해주세요 : ");
            double temp = double.Parse(Console.ReadLine());
            string t = temp.ToString();

            if(temp >= 90)
            {
                Console.WriteLine("위험");
            }
            else if(temp >= 70)
            {
                Console.WriteLine("경고");
            }
            else
            {
                Console.WriteLine("정상");
            }


            Console.Write("아무 키나 눌러주세요 : ");
            ConsoleKeyInfo info = Console.ReadKey();
            
            //Switch문 => 정수나 문자 등의 값을 기준으로 분기
            switch(info.Key)
            {
                case ConsoleKey.A:
                    Console.WriteLine("당신은 A키를 눌렀네요");
                    break;
                case ConsoleKey.B:
                    Console.WriteLine("당신은 B키를 눌렀네요");
                    break;
                case ConsoleKey.C:
                    Console.WriteLine("당신은 C키를 눌렀네요");
                    break;
                case ConsoleKey.D:
                    Console.WriteLine("당신은 D키를 눌렀네요");
                    break;
                case ConsoleKey.E:
                    Console.WriteLine("당신은 E키를 눌렀네요");
                    break;
                case ConsoleKey.F:
                    Console.WriteLine("당신은 F키를 눌렀네요");
                    break;
                default:
                    Console.WriteLine("잘못 눌렀음");
                    break;
            }
        }
    }
}
