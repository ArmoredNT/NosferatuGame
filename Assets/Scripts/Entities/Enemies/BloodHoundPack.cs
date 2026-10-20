using System.Collections.Generic;
using UnityEngine;

public class BloodhoundPack : PackBase
{
    [SerializeField] private float timeBetweenAttackers = 2f;

    private readonly List<Bloodhound> members = new();

    private Bloodhound currentAttacker;
    private float nextAttackerTime;

    void Start()
    {
        foreach (Bloodhound bh in GetComponentsInChildren<Bloodhound>())
        {
            Register(bh);
            bh.target = target;
        }
    }
    public void Register(Bloodhound hound)
    {
        if (!members.Contains(hound))
            members.Add(hound);
    }

    public void Unregister(Bloodhound hound)
    {
        members.Remove(hound);

        if (currentAttacker == hound)
            currentAttacker = null;
    }

    private void Update()
    {
        members.RemoveAll(x => x == null);

        if (members.Count == 0)
            return;
        
        if (currentAttacker != null && currentAttacker.IsAttacking)
            return;

        if (Time.time < nextAttackerTime)
            return;

        ChooseNextAttacker();
    }

    private void ChooseNextAttacker()
    {
        List<Bloodhound> available = members.FindAll(
            x => x != null && x != currentAttacker
        );

        if (available.Count == 0)
            available = members;

        Bloodhound next =
            available[Random.Range(0, available.Count)];

        currentAttacker = next;
        currentAttacker.BeginAttackRun();

        nextAttackerTime = Time.time + timeBetweenAttackers;
    }
}