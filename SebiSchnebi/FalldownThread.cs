using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SebiSchnebi
{
    public class FalldownThread(LetterObject letterObject)
    {
        private bool running;

        public event EventHandler<LetterFallenEventArgs> LetterFallen;

        public Thread falldownthreadThread;

        public void Fall()
        {
            while (running && letterObject.y <= letterObject.finalY)
            {
                letterObject.oldY = letterObject.y;
                letterObject.y++;
                Thread.Sleep(letterObject.delay);
                LetterFallen.Invoke(this, new LetterFallenEventArgs(letterObject));
            }
        }

        public void Stop()
        {
            this.running = false;
        }

        public void Start()
        {
            this.running = true;
            falldownthreadThread = new Thread(this.Fall);
            falldownthreadThread.Start();
        }

        public class LetterFallenEventArgs : EventArgs
        {
            public LetterObject letterObject;

            public LetterFallenEventArgs(LetterObject letterObject)
            {
                this.letterObject = letterObject;
            }
        }

        public void WaitForThread()
        {
            falldownthreadThread.Join();
        }
    }
}