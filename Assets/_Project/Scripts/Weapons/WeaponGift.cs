namespace GunSurprise.Weapons
{
    public readonly struct WeaponGift
    {
        public WeaponData Data { get; }
        public float Charge { get; }

        public WeaponGift(WeaponData data, float charge)
        {
            Data = data;
            Charge = charge;
        }
    }
}