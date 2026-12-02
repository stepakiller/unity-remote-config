using System;
using UnityEngine;

[Serializable]
public sealed class Weapon
{
    [SerializeField] private int damage = 8;
    [SerializeField] private float cooldown = 0.75f;

    public int Damage => damage;
    public float Cooldown => cooldown;

    public void Apply(int newDamage, float newCooldown)
    {
        damage = newDamage;
        cooldown = newCooldown;
    }
}
