using UnityEngine;

public class PickUpTest : Interactables
{
   public override void Interact(GameObject origin)
   {
      Destroy(gameObject);
   }
}
