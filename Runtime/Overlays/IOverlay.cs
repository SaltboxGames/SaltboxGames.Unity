using System.Threading.Tasks;

namespace SaltboxGames.Unity.Overlays
{
    public interface IOverlay
    {
        ValueTask TransitionIn();
        ValueTask TransitionOut();
    }
    
    public interface IOverlay<in T>
    {
        ValueTask TransitionIn(T value);
        ValueTask TransitionOut();
    }
}
