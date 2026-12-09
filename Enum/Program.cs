namespace Enum
{
    internal class Program
    {
        public enum ControlType
        {
            Manual = 100,
            SemiAuto = 10,
            Auto = 5
        }
        [System.Flags]
        public enum MachineState
        {
            OFF = 0,
            On =            0x0000001,  
            EmergencyStop = 0x0000010,
            Pause =         0x0000100,
            Warning =       0x0001000,
            Broken =        0x0010000,
            Error =         0x0100000,
            Normal = On | Pause,
            Max = int.MaxValue
        }

        static void Main(string[] args)
        {
            ControlType type = ControlType.Manual;
            MachineState state = MachineState.OFF;

            switch (type)
            {
                case ControlType.Manual:
                    break;
                case ControlType.SemiAuto:
                    break;
                case ControlType.Auto:
                    break;
            }

            Console.WriteLine($"{(int)state:X8}({state})");
            state |= MachineState.On;
            Console.WriteLine($"{(int)state:X8}({state} => 전원 켬)");
            state |= MachineState.EmergencyStop;
            Console.WriteLine($"{(int)state:X8}({state} => 긴급정지 버튼 누름)");
            state &= ~MachineState.EmergencyStop;
            Console.WriteLine($"{(int)state:X8}({state} => 긴급정지 버튼 뗌)");

            //001010
            //001000
            //001000
            //확인하고 싶은 열거형을 &비트연산하면 0이면 적용되지 않은 상태.
            //1이면 적용된 상태다.
            if((state & MachineState.EmergencyStop) != 0)
            {
                Console.WriteLine("긴급 정지 중이다!!! 모두 멈춰라.");
            }
        }
    }
}
