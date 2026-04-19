namespace SebiSchnebi
{
    internal class ConsoleRenderer
    {
        private object locker = new object();

        internal void Render(object? sender, FalldownThread.LetterFallenEventArgs e)
        {
            lock (locker)
            {
                Console.SetCursorPosition(e.letterObject.x, e.letterObject.y);
                Console.Write(e.letterObject.character);

                if (e.letterObject.oldY != null)
                {
                    Console.SetCursorPosition(e.letterObject.x, e.letterObject.oldY);
                    Console.Write(' ');
                }
            }
        }

        internal void Render(object? sender, RaisingThread.LetterRaisedEventArgs e)
        {
            lock (locker)
            {
                Console.SetCursorPosition(e.letterObject.x, e.letterObject.y);
                Console.Write(e.letterObject.character);
            }
        }
    }
}