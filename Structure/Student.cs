using System;
using System.Collections.Generic;
using System.Text;

namespace Structure
{
    //struct 구조체 : 사용자 정의 자료형
    internal struct Student
    {
        
        public int id;          //학생 ID        
        public string name;     //학생 이름
        public int age;         //학생 나이
        public float weight;    //학생의 몸무게
        public float height;    //학생의 키
        public int korean;      //국어점수
        public int english;     //영어점수
        public int math;        //수학점수
        public float average;   //평균점수

        public Student(int id, string name)
        {
            this.id = id;
            this.name = name;
        }

        public void Print()
        {
            Console.WriteLine($"[{id.ToString().PadLeft(4):D3}] {name.PadRight(10)} : " +
                $"국어[{korean.ToString().PadLeft(4):D3}], " +
                $"영어[{english.ToString().PadLeft(4):D3}], " +
                $"수학[{math.ToString().PadLeft(4):D3}]");
        }
    }
}
