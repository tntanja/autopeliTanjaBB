using UnityEngine;

public class Checkpoints : MonoBehaviour
{
   public int orderIndex = 0;
   private void OnTriggerEnter(Collider other)
    {
        if(other.name == "PelaajaYELLOW")
        {
            Debug.Log($"Portti {orderIndex} osui: {other.name}");
            var kierrostarkistaja = other.GetComponentInParent<PelaajanKierrokset>();
        
            if (kierrostarkistaja != null)
            {
                kierrostarkistaja.MarkVisited(orderIndex);
            }
        }
    } 
}
