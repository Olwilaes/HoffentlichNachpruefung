namespace SebiSchnebi
{
    public class InputHandler()
    {
        public Settings Prompt()
        {
            var settings = new Settings();

            settings.MainText = this.GetInputString();
            settings.AnimationType = this.GetAnimationType();
            settings.Delay = this.GetDelay();

            return settings;
        }

        private string GetInputString()
        {
            while (true)
            {
                Console.WriteLine("Zeichenkette eingeben:");
                string? input = Console.ReadLine();

                if (input != null)
                {
                    return input;
                }
            }
        }

        private AnimationType GetAnimationType()
        {
            while (true)
            {
                Console.WriteLine("Animationstyp eingeben (1: Fallingstars, 2: RaisingRocks):");
                string? input = Console.ReadLine();

                int value = 0;

                if (input != null)
                {
                    int.TryParse(input, out value);
                }

                if (value == 1)
                {
                    return AnimationType.FallingStars;
                }
                else if (value == 2)
                {
                    return AnimationType.RaisingRocks;
                }
            }
        }

        private int GetDelay()
        {
            while (true)
            {
                Console.WriteLine("Maximales Delay angeben (100-10000):");
                string? input = Console.ReadLine();

                int value = 0;

                if (input != null)
                {
                    int.TryParse(input, out value);
                }

                if (value >= 100 && value <= 10000)
                {
                    return value;
                }
            }
        }
    }
}