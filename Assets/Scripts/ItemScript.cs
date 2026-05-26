using UnityEngine;

public abstract class ItemScript : MonoBehaviour
{
    
    /* There is definitely a world in which I make items physical things with their own rigidbodies,
     * however, you guessed it, not enough time. for now theyll simply affect the players rigidbody,
     * though i may come back to this and try to give them their own rigidbody and attach them to the player via unitys joints,
     * similarly to how the seperate player and sprites work currently
    */
    public abstract void UseItem(GameObject playerObject);
    public virtual void PickUpItem(GameObject playerObject)
    {
        transform.parent = playerObject.transform;
        playerObject.GetComponent<CharacterScript>().heldItem = this;
    }
}