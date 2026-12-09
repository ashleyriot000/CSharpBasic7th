using System;
using System.Collections.Generic;
using System.Text;

namespace Delegate
{
    delegate void OnClickHandler();

    internal class ButtonEvent
    {
        public OnClickHandler onClick;
        public Action<bool> onCompleted;
        public Action<bool, string> onFailed;

        public void Register()
        {
            onClick += OnClick;
            onClick += () => { 
                Console.WriteLine("나도 클릭됐어요!!!");
                Console.WriteLine("1회용이에요.");
            };

            onCompleted += OnComplete;
            onCompleted += (x) => OnClick();

            onFailed += (a, b) => OnClick();
        }

        public void Release()
        {
            onClick -= OnClick;
        }

        public void OnClick()
        {
            Console.WriteLine("나 클릭했대");
        }

        public void OnComplete(bool success)
        {

        }
    }
}
