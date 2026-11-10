using UnityEngine;

public class Player : MonoBehaviour, IDamagable
{
    [SerializeField] private float maxHealth = 100;
    [SerializeField] private float currentHealth;
    [SerializeField] private HealthBar health;
    
    Inventory inventory;
    Interaction interaction;
    Movement movement;
    CameraFollow cameraFollow;
    
    private ActionMap input;
    private bool isDead;

    private void Awake()
    {
        input = new ActionMap();
    }
   
    void Start()
    {
        inventory = GetComponent<Inventory>();
        interaction = GetComponent<Interaction>();
        inventory._player = this;
        
        currentHealth = maxHealth;
    }

    void Update()
    {
        //StatsManager.Instance.timeSurvived += Time.deltaTime;
    }

    public void TakeDamage(int damage)
    {
        if (isDead || damage <= 0)
            return;

        CameraFollow.Instance.Shake(0.4f, damage * 4);
        currentHealth = Mathf.Max(0f, currentHealth - damage);
        StatsManager.Instance.damageTaken += damage;
        float percent = currentHealth / maxHealth;
        health.ChangeHealth(percent);
        if (currentHealth <= 0) Die();
    }
    
    public void HealDamage(int damage)
    {
        if (isDead)
            return;

        currentHealth += damage;
        if (currentHealth > maxHealth) currentHealth = maxHealth;
        //StatsManager.Instance.damageTaken += damage;
        float percent = currentHealth / maxHealth;
        health.ChangeHealth(percent);
    }

    public void Die()
    {
        if (isDead)
            return;

        isDead = true;
        input.Disable();
        UIManager.Instance.EndGame();
    }
    
    private void OnEnable()
    {
        input.Enable();
        
        input.Player.UseWeapon.performed += ctx => inventory.UseActiveWeapon();
        input.Player.UseItem.performed += ctx => inventory.UseActiveItem();
        input.Player.Reload.performed += ctx => inventory.ReloadActiveWeapons();
        input.Player.ChangeConsumable.performed += ctx => inventory.NextItem();
        input.Player.ChangeWeaponButton.performed += ctx => inventory.NextWeapon();
        input.Player.ChangeWeapon.performed += ctx => inventory.OnChangeWeapon(ctx);
        
        //input.Player.Interact.performed += ctx => interaction.InteractWith();
        input.Player.Light.started += ctx => inventory.InteractPressed();
        input.Player.Light.canceled += ctx => inventory.InteractReleased();
        input.Player.Interact.performed += ctx => interaction.InteractWith();

        input.Player.Menu.performed += ctx => UIManager.Instance.ChangeMenu();
    }

    private void OnDisable()
    {
        input.Player.UseWeapon.performed -= ctx => inventory.UseActiveWeapon();
        input.Player.UseItem.performed -= ctx => inventory.UseActiveItem();
        input.Player.Reload.performed -= ctx => inventory.ReloadActiveWeapons();
        input.Player.ChangeConsumable.performed -= ctx => inventory.NextItem();
        input.Player.ChangeWeaponButton.performed -= ctx => inventory.NextWeapon();
        input.Player.ChangeWeapon.performed -= ctx => inventory.OnChangeWeapon(ctx);
        
        input.Player.Interact.performed -= ctx => interaction.InteractWith();
        input.Player.Light.started -= ctx => inventory.InteractPressed();
        input.Player.Light.canceled -= ctx => inventory.InteractReleased();
        
        input.Player.Menu.performed -= ctx => UIManager.Instance.ChangeMenu();
        
        input.Disable();
    }
}
