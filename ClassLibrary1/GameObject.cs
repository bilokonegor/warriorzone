namespace GameEngine
{
    public abstract class GameObject
    {
        public abstract char Symbol { get; }
        public virtual void Draw() { }
    }

    public class Wall : GameObject { public override char Symbol => '#'; }
    public class BreakableWall : GameObject { public override char Symbol => '='; }
    public class FreezeAmmo : GameObject { public override char Symbol => '^'; }
    public class BoomAmmo : GameObject { public override char Symbol => '>'; }
    public class SpikeObj : GameObject { public override char Symbol => '&'; }
    public class BulletObj : GameObject { public override char Symbol => '*'; }
    public class EmptySpace : GameObject { public override char Symbol => '.'; }
    public static class GameObjectFactory
    {
        public static GameObject Create(char c)
        {
            switch (c)
            {
                case '#': return new Wall();
                case '=': return new BreakableWall();
                case 'X': return new Enemy(0, 0);
                case '@': return new Player(0, 0);

                case '^': return new FreezeAmmo();
                case '>': return new BoomAmmo();
                case '&': return new SpikeObj();
                case '*': return new BulletObj();
                default: return new EmptySpace();
            }
        }
    }
}