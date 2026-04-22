using UnityEngine;

public class StatsManager : Singleton<StatsManager>
{
    public float damageTaken;
    public float damageDealt;
    public float damageHealed;

    public int enemiesKilled;
    public int eliteEnemiesKilled;
    public int itemsDestroyed;
    
    public int shotsFired;
    public int weaponsSwung;
    public int consumablesUsed;
    public int consumablesPickedUp;
    public int weaponsPickedUp;
    
    public float timeSurvived;

}
