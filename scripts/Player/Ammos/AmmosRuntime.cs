using Godot;

public class AmmosRuntime
{
    public AmmoData AmmoData;

    public float CurrentAmmo { get; private set; }

    public float ReserveAmmo { get; private set; }

    public bool IsReloading { get; private set; }
    public float ReloadTimer { get; private set; }


    public AmmosRuntime(AmmoData data)
    {
        AmmoData = data;
        CurrentAmmo = data.MagazineSize;
        ReserveAmmo = data.MaxReserveAmmo;
    }

    public bool CanShoot()
    {
        AmmoData.EmitStillReloading();
        return CurrentAmmo > 0 && !IsReloading;
    }

    public void Consume()
    {
        if (!CanShoot()) return;

        CurrentAmmo--;

        if (CurrentAmmo <= 0f)
            StartReload();
    }
  public bool ConsumeOverTime(float amount)
    {
        if (IsReloading)
            return false;

        CurrentAmmo -= amount;

        if (CurrentAmmo <= 0f)
        {
            CurrentAmmo = 0f;
                     StartReload();

            return false;
        }

        return true;
    }
    public void Reload()
    {
        if (IsReloading) return;
        if (CurrentAmmo >= AmmoData.MagazineSize) return;
        if (ReserveAmmo <= 0f) return;

        StartReload();
    }

    private void StartReload()
    {
        IsReloading = true;
        ReloadTimer = AmmoData.ReloadTime;
    }

    private void FinishReload()
    {
        float needed = AmmoData.MagazineSize - CurrentAmmo;

        if (needed <= 0f)
        {
            IsReloading = false;
            return;
        }

        float taken = Mathf.Min(needed, ReserveAmmo);
        CurrentAmmo += taken;
        ReserveAmmo -= taken;
        IsReloading = false;
    }

    public void Update(float dt)
    {

        if (!IsReloading) return;

        ReloadTimer -= dt;
        if (ReloadTimer <= 0f)
        {
            FinishReload();
        }
    }

    public float GetMagazinePercent()
    {
        if (AmmoData.MagazineSize <= 0f) return 0f;
        return CurrentAmmo / AmmoData.MagazineSize;
    }

    public float GetReservePercent()
    {
        if (AmmoData.MaxReserveAmmo <= 0f) return 0f;
        return ReserveAmmo / AmmoData.MaxReserveAmmo;
    }

    public bool IsEmpty()
    {
        return CurrentAmmo <= 0f && ReserveAmmo <= 0f;
    }

  
    public void Replenish(float amount)
    {
        ReserveAmmo += amount;
        if (AmmoData.MaxReserveAmmo > 0f)
            ReserveAmmo = Mathf.Min(ReserveAmmo, AmmoData.MaxReserveAmmo);

        // Only reload automatically if the magazine ran dry; never interrupt shooting
        // or restart a reload in progress just because ammo was picked up.
        if (CurrentAmmo <= 0f && !IsReloading && ReserveAmmo > 0f)
            StartReload();
    }
}