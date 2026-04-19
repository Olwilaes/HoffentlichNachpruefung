using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Channels;

namespace SebiSchnebi
{
    public class RaisingRocksAnimation : IAnimation
    {
        private List<RaisingThread> raisingThreads = new List<RaisingThread>();
        private Settings settings;

        public RaisingRocksAnimation(Settings settings)
        {
            this.settings = settings;
        }

        public void Start()
        {
            List<LetterObject> letterObjects = new List<LetterObject>();
            var consoleRenderer = new ConsoleRenderer();

            for (int i = 0; i < this.settings.MainText.Length; i++)
            {

                var random = new Random();

                var letter = new LetterObject();
                letter.character = this.settings.MainText[i];
                letter.y = Console.WindowHeight;
                letter.x = (Console.WindowWidth / 2) - (this.settings.MainText.Length / 2) + i;
                letter.finalY = Console.WindowHeight / 2;
                letter.delay = random.Next(this.settings.Delay / 4, this.settings.Delay);

                letterObjects.Add(letter);
            }

            foreach (var letterObject in letterObjects)
            {
                var raisingThread = new RaisingThread(letterObject);
                raisingThread.Start();
                raisingThread.LetterRaised += consoleRenderer.Render;
                raisingThreads.Add(raisingThread);
            }

        }

        public void WaitForThread()
        {
            foreach (var thread in raisingThreads)
            {
                thread.raisngThreadThread.Join();
            }
        }
    }
}