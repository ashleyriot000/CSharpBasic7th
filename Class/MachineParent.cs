using System;
using System.Collections.Generic;
using System.Text;

namespace Class
{
    internal abstract class MachineParent
    {
        public string name = "Machine";
        public string version = "M-10";
        public virtual void Print()
        {
            Console.WriteLine($"[{version}] {name} 동작을 시작하겠습니다.");
        }

        public abstract void Run();

    }

    internal class MachineHead : MachineParent, IControlable
    {
        public void Control()
        {
            Console.WriteLine("머리가 마음대로 움직여. 누군가 나를 제어하고 있어....");
        }

        public override void Print()
        {
            Console.Write("머리파츠 => ");
            base.Print();
        }

        public override void Run()
        {
            Console.WriteLine("전방을 주시해 도구를 탐색합니다.");
        }
    }
    internal class MachineArm : MachineParent
    {
        public override void Print()
        {
            Console.Write("팔 => ");
            base.Print();
        }

        public override void Run()
        {
            Console.WriteLine("팔을 들어 도구를 잡습니다.");
        }
    }

    internal class MachineLeg : MachineParent, IControlable
    {
        public void Control()
        {
            Console.WriteLine("다리가 지멋대로 움직여. 누군가 나를 제어하고 있어....");
        }

        public override void Print()
        {
            Console.Write("다리 => ");
            base.Print();
        }

        public override void Run()
        {
            Console.WriteLine("도구를 향해 걸어갑니다.");
        }
    }

}
