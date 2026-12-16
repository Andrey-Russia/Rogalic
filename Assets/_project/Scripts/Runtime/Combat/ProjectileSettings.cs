using System;
using UnityEngine;

namespace Rogalik
{
    [Serializable]
    public struct ProjectileSettings
    {
        [Min(0f)] public float Damage;
        [Min(0.1f)] public float Speed;
        [Min(0.05f)] public float TravelDuration;
        [Min(0)] public int ExtraTargets;
        public bool Returns;
        public bool PiercesAll;
        public bool Slows;
        public bool Powder;
        public bool Shards;
        public bool IsGreat;
    }

    [Serializable]
    public sealed class WeaponUpgrade
    {
        public bool Returns;
        [Min(0)] public int ExtraTargets;
        public bool Slows;
        public bool Powder;
        public bool Shards;
        public bool Echo;
        public bool GreatPickaxe;
        public bool Crown;
    }
}
