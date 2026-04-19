namespace SebiSchnebi
{
    public class FallingStarsAnimation : IAnimation
    {
        private Settings settings;
        public List<FalldownThread> falldownThreads = new List<FalldownThread>();

        public FallingStarsAnimation(Settings settings)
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
                letter.y = 0;
                letter.x = (Console.WindowWidth / 2) - (this.settings.MainText.Length / 2) + i;
                letter.finalY = Console.WindowHeight / 2;
                letter.delay = random.Next(this.settings.Delay / 4, this.settings.Delay);

                letterObjects.Add(letter);
            }

            foreach (var letterObject in letterObjects)
            {
                var falldownThread = new FalldownThread(letterObject);
                falldownThread.Start();
                falldownThread.LetterFallen += consoleRenderer.Render;
                falldownThreads.Add(falldownThread);

            }

        }

        public void WaitForThread()
        {
            foreach (var thread in falldownThreads)
            {
                thread.falldownthreadThread.Join();
            }
        }
    }
}
