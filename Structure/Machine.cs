using System;
using System.Collections.Generic;
using System.Runtime.Intrinsics.Arm;
using System.Security.Cryptography;
using System.Text;

namespace Structure
{
    internal struct Machine
    {
        //설비 이름
        public string MachineName;
        //설비 번호
        public string MachineVersion;
        //최대 회전수
        public int maxRpm;
        //공작물 지름
        public double radius;

        //생성자 (이름, 번호, 회전수, 지름)
        public Machine(string name, string version, int rpm, double radius)
        {
            MachineName = name;
            MachineVersion = version;
            maxRpm = rpm;
            this.radius = radius;
        }

        public void Print()
        {
            //Print() => [설비번호] 설비 이름 : 최대 회전수RPM, 지름mm
            Console.WriteLine($"《{MachineVersion}》 {MachineName} : {maxRpm}rpm, {radius}㎜");
        }
    }
}
