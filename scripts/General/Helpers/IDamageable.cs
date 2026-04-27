

interface IDamageable
{
    public void OnShouldDie();
    public void OnTookDamage(float CurrentHeal, float MaxHealth);
    public void OnApplyDamage(float Damage);
}