using System.IO.Pipes;

namespace SebiSchnebi
{
    public class App
    {
        internal void Start()
        {
            var inputHandler = new InputHandler();
            var settings = inputHandler.Prompt();
            var animationSpawner = new AnimationSpawner(settings);
            var animation = animationSpawner.Spawn(settings.AnimationType);
            animation.Start();

            animation.WaitForThread();

            Console.SetCursorPosition(0,0);
        }
    }
}