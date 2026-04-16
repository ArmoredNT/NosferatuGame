using UnityEngine;

public class PickUpTest : Interactables
{
   public override void Interact(GameObject origin)
   {
      print("IT WORKS");
      Destroy(gameObject);
   }
}
