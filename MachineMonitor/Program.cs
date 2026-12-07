using System.Security.Cryptography;

namespace MachineMonitor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //설비 모니터링 시스템 출력
            Console.WriteLine("==== 설비 모니터링 시스템 ====");
            //설비이름 입력받기
            Console.Write("설비 이름 : ");
            string name = Console.ReadLine();
            //설비번호 입력받기
            Console.Write("설비 번호 : ");
            string num = Console.ReadLine();
            //[등록] 번호 이름 메시지 출력
            //Console.WriteLine("[등록] " + num + " " + name);
            Console.WriteLine($"[등록] {num} {name}");

            Console.WriteLine("---- 사양 카드 ----");
            Console.WriteLine($"설비 : {num} {name}");
            Console.Write("최대 회전수 : ");
            int rpm;
            double radius;
            while(!int.TryParse(Console.ReadLine(), out rpm))
            {
                Console.Write("잘못 입력하셨습니다. 다시 입력해주세요");
            }
            Console.Write("공작물 지름 : ");

            while (!double.TryParse(Console.ReadLine(), out radius))
            {
                Console.Write("잘못 입력하셨습니다. 다시 입력해주세요");
            }
            Console.WriteLine($"절삭 속도 : { Math.PI * rpm * radius / 1000:F2}m/min");

            //설비 명령을 내려주세요 (1:기동, 2:정지, 3:점검모드, 잘못된 명령)
            //숫자 1~3 중에서 하나를 입력받음.
            //1 -> 설비 기동하겠습니다.
            //2 -> 설비 정지시키겠습니다.
            //3 -> 점검 모드로 돌아갑니다.
            //그외 명령 -> 잘못된 명령입니다.


            //온도와 진동으로 설비 상태를 판정합니다.
            //1. 베어링 온도와 진동(mm/s) 입력받기
            //2. 위험(온도 >= 90 또는 진동 >= 7.1)
            //3. 메세지 출력(현재 온도와 진동 수치를 출력하기)
        }
    }
}
