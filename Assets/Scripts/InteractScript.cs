using UnityEngine;
using System.Collections.Generic;
public class InteractScript : MonoBehaviour
{
    // this scripts existance is an affront to all things holy, but here we go anyway
    [SerializeField] List<ItemScript> nearbyItems = new List<ItemScript>();
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<ItemScript>() != null)
        {
            nearbyItems.Add(collision.GetComponent<ItemScript>());
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.GetComponent<ItemScript>() != null)
        {
            nearbyItems.Remove(collision.GetComponent<ItemScript>());
        }
    }
    public void Interact()
    {
        float smallestDistance = Mathf.Infinity;
        ItemScript closestItem = null;
        for (int i = 0; i < nearbyItems.Count; i++)
        {
            float thisDistance = Vector2.Distance(nearbyItems[i].transform.position, transform.parent.position);
            if (thisDistance < smallestDistance)
            {
                smallestDistance = thisDistance;
                closestItem = nearbyItems[i];
            }
        }
        if (closestItem != null)
        {
            closestItem.PickUpItem(transform.parent.gameObject);

        }
    }
}