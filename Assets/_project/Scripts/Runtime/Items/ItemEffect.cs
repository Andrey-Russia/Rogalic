using UnityEngine;

namespace Rogalik
{
    public abstract class ItemEffect : ScriptableObject
    {
        public abstract void Apply(PlayerContext player);
    }
}
