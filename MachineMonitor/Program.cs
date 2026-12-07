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
        }
    }
}
