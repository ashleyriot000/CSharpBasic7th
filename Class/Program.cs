namespace Class
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<MachineParent> machineList = new List<MachineParent>();
            machineList.Add(new MachineHead());
            machineList.Add(new MachineArm());
            machineList.Add(new MachineLeg());

            foreach(var m in machineList)
            {
                m.Print();
            }
            while(true)
            {
                foreach (var m in machineList)
                {
                    m.Run();
                    IControlable? c = m as IControlable;
                    if (c != null)
                        c.Control();
                }

                Thread.Sleep(1000);
            }
        }
    }
}
