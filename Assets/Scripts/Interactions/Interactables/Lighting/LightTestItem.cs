using UnityEngine;

public class LightTestItem : LightSourceItem
{
    public override void Interact(GameObject origin)
    {
        FlipLight();
        print("hi");
    }
}
