namespace Delegate
{
    internal class Program
    {

        static void Main(string[] args)
        {
            ButtonEvent evt = new ButtonEvent();
            Console.WriteLine("이벤트 생성");
            evt.Register();
            Console.WriteLine("이벤트 등록");
            evt.onClick?.Invoke();
            Console.WriteLine("이벤트 1번째 호출");
            evt.Release();
            Console.WriteLine("이벤트 해제");
            evt.onClick?.Invoke();
            Console.WriteLine("이벤트 2번째 호출");
        }
    }
}
