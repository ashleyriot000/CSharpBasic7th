namespace CSharpBasic7th
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("안녕하세요. 당신의 이름은 무엇입니까?");
            string name = Console.ReadLine();
            Console.Clear();
            Console.Write("반갑습니다 " + name + "님");
            Console.ReadLine();
            
        }
    }
}
