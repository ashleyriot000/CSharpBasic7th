using System.Text;

namespace Structure
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Machine> machineList = new List<Machine>();
            Load(machineList);
            bool isContinue = true;

            do
            {
                Console.Clear();
                Console.WriteLine("==== 공장 설비 리스트 ====");
                UpdateList(machineList);
                Console.WriteLine("==========================");
                Console.Write("1:설비 등록, 2:설비 제거, 3:종료 ");
                var key = Console.ReadKey();
                Console.WriteLine("");
                switch (key.Key)
                {
                    case ConsoleKey.D1:
                    case ConsoleKey.NumPad1:
                        RegisterMachine(machineList);
                        break;
                    case ConsoleKey.D2:
                    case ConsoleKey.NumPad2:
                        RemoveMachine(machineList);
                        break;
                    case ConsoleKey.D3:
                    case ConsoleKey.NumPad3:
                        isContinue = Exit();
                        break;
                }
            } while (isContinue);
        }

        private static void UpdateList(List<Machine> machineList)
        {
            for (int i = 0; i < machineList.Count; i++)
            {
                Console.Write($"【{(i + 1).ToString().PadLeft(4):D3}】");
                machineList[i].Print();
            }
        }

        private static bool Exit()
        {
            return false;
        }

        private static void RemoveMachine(List<Machine> list)
        {
            Console.Write("제거하고 싶은 설비의 번호를 입력해주세요 : ");
            int index;
            while(!int.TryParse(Console.ReadLine(), out index))
            {
                Console.Write("잘못 입력하셨습니다. 다시 입력해주세요 : ");
            }
            index--;
            if(index < 0 || index >= list.Count  )
            {
                Console.WriteLine("제거할 수 없는 설비입니다.");
                return;
            }

            list.RemoveAt(index);
            Save(list);
        }

        private static void RegisterMachine(List<Machine> list)
        {
            Console.Write("등록할 설비의 이름을 입력해 주세요 : ");
            string name = Console.ReadLine();
            Console.Write("등록할 설비의 일련번호을 입력해 주세요 : ");
            string version = Console.ReadLine();
            Console.Write("등록할 설비의 최대 회전수를 입력해 주세요 : ");
            int rpm;
            while(!int.TryParse(Console.ReadLine(), out rpm))
            {
                Console.WriteLine("잘못 입력하셨습니다. 다시 입력해 주세요 : ");
            }
            Console.Write("등록할 설비의 지름을 입력해 주세요 : ");
            double radius;
            while (!double.TryParse(Console.ReadLine(), out radius))
            {
                Console.WriteLine("잘못 입력하셨습니다. 다시 입력해 주세요 : ");
            }

            Machine m = new Machine(name, version, rpm, radius);
            list.Add(m);
            Save(list);
        }

        /// <summary>
        /// 파일 저장 메서드
        /// </summary>
        /// <param name="list">저장에 사용될 리스트</param>
        public static void Save(List<Machine> list)
        {
            string path = Path.Combine(AppContext.BaseDirectory, "MachineData.csv");
            string[] lines = new string[list.Count + 1];
            lines[0] = $"설비이름,일련번호,최대회전수,지름";
            for(int i = 0; i < list.Count; i++)
            {
                lines[i + 1] = $"{list[i].MachineName},{list[i].MachineVersion},{list[i].maxRpm},{list[i].radius}";
            }

            File.WriteAllLines(path, lines, new UTF8Encoding(true));
        }

        /// <summary>
        /// 파일 불러오기 메서드
        /// </summary>
        /// <param name="list">불러와 적용할 리스트</param>
        public static void Load(List<Machine> list)
        {
            string path = Path.Combine(AppContext.BaseDirectory, "MachineData.csv");
            if (!File.Exists(path))
                return;

            string[] lines = File.ReadAllLines(path);
            for(int i = 1; i < lines.Length; i++ )
            {
                string[] datas = lines[i].Split(',');
                list.Add(new Machine(datas[0], datas[1], int.Parse(datas[2]), double.Parse(datas[3])));
            }
        }
    }
}
