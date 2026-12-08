using System.Security.Cryptography;

namespace MachineMonitor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool hasContinue = true;
            string menu = "1)사양  2)판정  3)시뮬레이션  0)종료";
            string exit = "프로그램을 종료합니다.";
            string anykey = "아무키나 누르면 진행됩니다.";
            string select = "선택 : ";
            string wrongInput = "잘못 입력하셨습니다. 다시 입력해주세요.";

            Console.ReadKey();
            do
            {
                Console.Clear();
                for(int i = 0; i < menu.Length; i++)
                {
                    if(i == menu.Length - 1)
                    {
                        Console.WriteLine(menu[i]);
                    }
                    else
                    {
                        Console.Write(menu[i]);
                    }                        
                    Thread.Sleep(50);
                }
                Console.Write(select);
                int order;
                while(!int.TryParse(Console.ReadLine(), out order))
                {
                    for (int i = 0; i < wrongInput.Length; i++)
                    {
                        if (i == wrongInput.Length - 1)
                        {
                            Console.WriteLine(wrongInput[i]);
                        }
                        else
                        {
                            Console.Write(wrongInput[i]);
                        }
                        Thread.Sleep(50);
                    }
                    Console.Write(menu);
                }

                switch(order)
                {
                    case 0:
                        Exit(exit, anykey);
                        hasContinue = false;
                        break;
                    case 1:
                        Spec(anykey);
                        break;
                    case 2:
                        Check(anykey);
                        break;
                    case 3:
                        Simulation(anykey);
                        break;
                    default:
                        break;
                }
            } while (hasContinue);
        }

        static void Exit(string exit, string anykey)
        {
            Console.WriteLine(exit);
            Console.Write(anykey);
            Console.ReadKey();
        }

        static void Spec(string anykey)
        {
            Console.WriteLine("---- 사양 카드 ----");
            Console.Write("설비 이름 : ");
            string name = Console.ReadLine() ?? "";
            Console.Write("설비 번호 : ");
            string num = Console.ReadLine() ?? "";
            Console.WriteLine($"설비 : {num} {name}");
            Console.Write("최대 회전수 : ");
            int rpm;
            double radius;
            while (!int.TryParse(Console.ReadLine(), out rpm))
            {
                Console.Write("잘못 입력하셨습니다. 다시 입력해주세요");
            }
            Console.Write("공작물 지름 : ");

            while (!double.TryParse(Console.ReadLine(), out radius))
            {
                Console.Write("잘못 입력하셨습니다. 다시 입력해주세요");
            }
            Console.WriteLine($"절삭 속도 : {Math.PI * rpm * radius / 1000:F2}m/min");
            Console.Write(anykey);
            Console.ReadKey();
        }

        static void Check(string anykey)
        {
            //온도와 진동으로 설비 상태를 판정합니다.
            //1. 베어링 온도와 진동(mm/s) 입력받기
            //2. 위험(온도 >= 90 또는 진동 >= 7.1)
            //3. 메세지 출력(현재 온도와 진동 수치를 출력하기)

            Console.WriteLine("설비의 온도와 진동 상태를 확인합니다");
            Console.Write("현재 설비 온도를 측정해주세요 : ");
            float temp;
            while(!float.TryParse(Console.ReadLine(), out temp))
            {
                Console.Write("잘못 입력하셨습니다. 다시 입력해주세요.\n현재 설비 온도를 측정해주세요 : ");
            }
            Console.Write("현재 설비의 미세진동을 측정해주세요 : ");
            float bib;
            while (!float.TryParse(Console.ReadLine(), out bib))
            {
                Console.Write("잘못 입력하셨습니다. 다시 입력해주세요.\n현재 설비의 미세진동을 측정해주세요 : ");
            }

            if (temp >= 90f || bib >= 7.1f)
            {
                Console.WriteLine("설비를 즉시 멈추십시오. 위험한 상태입니다");
            }
            else
            {
                Console.WriteLine("설비가 매우 안정된 상태입니다");
            }

            Console.WriteLine(anykey);
            Console.ReadKey();
        }


        static void Simulation(string anykey)
        {
            Console.Write("가동 시간(분) : ");
            int max;
            while(!int.TryParse(Console.ReadLine(), out max))
            {
                Console.Write("잘못 입력하셨습니다. 다시 입력해주세요.\n가동 시간(분) : ");
            }
            Random rnd = new Random();
            int count = max / 5;
            double temp = 25f;
            for (int i = 0; i < count; i++)
            {
                temp += 15f * rnd.NextSingle();
                if(temp > 90f)
                {
                    Console.WriteLine($"[{(i * 5 + 5):D3}분] 과열! 자동 정지 {temp:F1}C");
                    break;
                }
                else
                {
                    Console.WriteLine($"[{(i * 5 + 5):D3}분] 온도 {temp:F1}C");
                }
                
                Thread.Sleep(1000);
            }
            Console.WriteLine(anykey);
            Console.ReadKey();
        }
    }
}
