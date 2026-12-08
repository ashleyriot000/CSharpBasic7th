using System.Numerics;

namespace Iterator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //for문 => 원하는 횟수만큼 반복.

            //100000번 반복이 아닌 원하는 반복 횟수를 입력받아서 원하는 만큼만 반복되게 하세요.
            //Console.Write("원하는 반복 횟수를 입력해 주세요 : ");
            //int count = int.Parse(Console.ReadLine());
            //for(int i = 0; i < count;  i++)
            //{
            //    Console.WriteLine($"{i + 1}번째 Hello, World!");
            //    Thread.Sleep(10);
            //}

            Console.Write("시험본 학생의 수는 총 몇명입니까? ");
            int num = int.Parse(Console.ReadLine());


            Random rnd = new Random();
            ////Array 배열 => 정해진 타입의 묶음. 크기가 처음 만들 때 고정됨.
            //int[] points = new int[num];
            int[,] totalPoints = new int[num, 3];
            for(int i = 0; i < num; i++)
            {
                totalPoints[i, 0] = rnd.Next(0, 101);
                totalPoints[i, 1] = rnd.Next(0, 101);
                totalPoints[i, 2] = rnd.Next(0, 101);
                Console.WriteLine($"{i + 1}번째 " +
                    $"국어:{totalPoints[i,0]}점, " +
                    $"영어 : {totalPoints[i, 1]}점, " +
                    $"수학 : {totalPoints[i, 2]}점");
            }


            //for (int i = 0; i < num; i++)
            //{
            //    points[i] = rnd.Next(1, 101);
            //}

            ////foreach 배열 안에 모든 요소들을 딱 한번씩 전부 반복.
            //int index = 0;
            //foreach (int p in points)
            //{
            //    index++;
            //    Console.WriteLine($"{index}번째 {p}점");
            //}


            //List => 제네릭 일반화 데이터를 묶음. 크기가 자유자재로 변경가능. 순서도 변경가능.

            List<int> mathList = new List<int>();
            Console.WriteLine($"현재 등록된 수학점수 갯수는 {mathList.Count}개입니다.");
            Console.WriteLine($"등록순 점수 리스트");

            for(int i = 0; i < num; i++)
            {
                int p = rnd.Next(0, 101);
                if (p < 40)
                    continue;

                mathList.Add(p);
                Console.WriteLine($"{mathList.Count}번째 {mathList[mathList.Count - 1]}점");
            }

            //정렬이 가능함.
            mathList.Sort();
            Console.WriteLine($"성적순 점수 리스트");
            for (int i = 0; i < mathList.Count; i++)
            {
                Console.WriteLine($"{i + 1}번째 {mathList[i]}점");
            }

            Console.WriteLine($"현재 등록된 수학점수 갯수는 {mathList.Count}개입니다.");
            //for (int i = 0; i < num; i++)
            //{
            //    mathList.RemoveAt(0);
            //}
            //Console.WriteLine($"현재 등록된 수학점수 갯수는 {mathList.Count}개입니다.");


            // while 문 : 조건이 만족할 때까지 반복
            while (true)
            {
                if (mathList.Count <= 0)
                    break;

                mathList.RemoveAt(0);
            }

            //do while 문 => 한번은 반드시 실행하고 그 이후 조건에 따라서 반복
            do
            {
                Console.WriteLine($"수학 점수를 삭제 실행합니다.");
                if (mathList.Count > 0)
                {
                    Console.WriteLine($"삭제중인 수학 점수 {mathList[0]}");
                    mathList.RemoveAt(0);
                }
            }
            while(mathList.Count > 0);


            Console.WriteLine($"현재 등록된 수학점수 갯수는 {mathList.Count}개입니다.");
        }
    }
}
