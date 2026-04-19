namespace SebiSchnebi
{
    public class AnimationSpawner(Settings settings)
    {
        private readonly Settings settings = settings;

        public IAnimation Spawn(AnimationType animationType)
        {
            switch (animationType)
            {
                case AnimationType.FallingStars:
                    return new FallingStarsAnimation(this.settings);
                case AnimationType.RaisingRocks:
                    return new RaisingRocksAnimation(this.settings);
                default:
                    throw new ArgumentException(null, nameof(animationType));
            }
        }
    }
}