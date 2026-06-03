using System;

namespace GameCore
{
    /// <summary>
    /// Stores the core numerical state every playable or non-playable character needs.
    /// </summary>
    public class CharacterStats
    {
        public CharacterStats(string characterName, int maxHP, int attack, int defense, int speed, int energy = 0)
        {
            if (string.IsNullOrWhiteSpace(characterName))
            {
                throw new ArgumentException("Character name cannot be empty.", nameof(characterName));
            }

            CharacterName = characterName;
            MaxHP = Math.Max(1, maxHP);
            CurrentHP = MaxHP;
            Attack = Math.Max(0, attack);
            Defense = Math.Max(0, defense);
            Speed = Math.Max(0, speed);
            Energy = Math.Max(0, energy);
        }

        public string CharacterName { get; }

        public int MaxHP { get; private set; }

        public int CurrentHP { get; private set; }

        public int Attack { get; private set; }

        public int Defense { get; private set; }

        public int Speed { get; private set; }

        public int Energy { get; private set; }

        public bool IsDead => CurrentHP <= 0;

        public int TakeDamage(int damage)
        {
            if (damage <= 0 || IsDead)
            {
                return 0;
            }

            int finalDamage = Math.Max(1, damage - Defense);
            CurrentHP = Math.Max(0, CurrentHP - finalDamage);
            return finalDamage;
        }

        public int Heal(int amount)
        {
            if (amount <= 0 || IsDead)
            {
                return 0;
            }

            int previousHP = CurrentHP;
            CurrentHP = Math.Min(MaxHP, CurrentHP + amount);
            return CurrentHP - previousHP;
        }

        public void Revive(int hpAmount)
        {
            CurrentHP = Math.Min(MaxHP, Math.Max(1, hpAmount));
        }

        public void RestoreToFull()
        {
            CurrentHP = MaxHP;
        }
    }
}
