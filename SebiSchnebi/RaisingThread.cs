using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SebiSchnebi
{
    public class RaisingThread(LetterObject letterObject)
    {
        private bool running;

        public event EventHandler<LetterRaisedEventArgs> LetterRaised;

        public Thread raisngThreadThread;

        public void Fall()
        {
            while (running && letterObject.y >= letterObject.finalY)
            {
                letterObject.y--;
                Thread.Sleep(letterObject.delay);
                LetterRaised.Invoke(this, new LetterRaisedEventArgs(letterObject));
            }
        }

        public void Stop()
        {
            this.running = false;
        }

        public void Start()
        {
            this.running = true;
            raisngThreadThread = new Thread(this.Fall);
            raisngThreadThread.Start();
        }

        public class LetterRaisedEventArgs : EventArgs
        {
            public LetterObject letterObject;

            public LetterRaisedEventArgs(LetterObject letterObject)
            {
                this.letterObject = letterObject;
            }
        }
    }
}