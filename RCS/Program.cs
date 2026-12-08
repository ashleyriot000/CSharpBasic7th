namespace RCS
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool isContinue = true;
            do
            {
                Title();
                Fight(out int user, out int com);
                Result(user, com);
                isContinue = Retry();
            }
            while (isContinue);
        }

        public static void Title()
        {
            Console.Clear();
            Console.WriteLine("================================================");
            Console.WriteLine("=                                              =");
            Console.WriteLine("=                   RCS Game                   =");
            Console.WriteLine("=                                              =");
            Console.WriteLine("================================================");
        }

        public static void Fight(out int user, out int com)
        {
            Random rnd = new Random();
            string text = "가위바위보 중에 내고 싶은 숫자를 입력하세요.\n(1:가위, 2:바위, 3:보) 입력 : ";
            string awlong = "잘못 입력하셨습니다. 다시 입력해 주세요.\n(1:가위, 2:바위, 3:보) 입력 : ";
            for (int i = 0; i < text.Length; i++)
            {
                Console.Write(text[i]);
                Thread.Sleep(30);
            }
            

            while (!int.TryParse(Console.ReadLine(), out user))
            {
                for (int i = 0; i < awlong.Length; i++)
                {
                    Console.Write(awlong[i]);
                    Thread.Sleep(30);
                }
                
            }

            string calc = "컴퓨터 계산중...";
            for (int i = 0; i < calc.Length; i++)
            {
                if(i == calc.Length - 1)
                    Console.WriteLine(calc[i]);
                else
                    Console.Write(calc[i]);

                Thread.Sleep(300);
            }

            com = rnd.Next(1, 4);
            string userText = NumberToText(user);
            string comText = NumberToText(com);

            Console.WriteLine($"유저:【{userText}】, 컴퓨터:【{comText}】");
        }

        public static string NumberToText(int num)
        {
            return num switch
            {
                1 => "가위",
                2 => "바위",
                3 => "보",
                _ => ""
            };
        }

        public static void Result(int user, int com)
        {
            if (user == com)
            {
                Console.WriteLine("컴퓨터와 비겼습니다.");
            }
            else if ((user == 1 && com == 3) ||
                    (user == 2 && com == 1) ||
                    (user == 3 && com == 2))
            {
                Console.WriteLine("유저가 이겼습니다.");
            }
            else
            {
                Console.WriteLine("컴퓨터가 이겼습니다.");
            }
        }

        public static bool Retry()
        {
            string text = "다시 해보시겠습니까? (Y/N)";
            for (int i = 0; i < text.Length; i++)
            {
                if (i == text.Length - 1)
                    Console.WriteLine(text[i]);
                else
                    Console.Write(text[i]);

                Thread.Sleep(30);
            }
            var key = Console.ReadKey();
            return key.Key switch
            {
                ConsoleKey.Y => true,
                _ => false
            };
        }
    }
}
