using NUnit.Framework;
using System.Collections;
using UnityEngine;
using System.Collections.Generic;
public class OldUmbrellaScript : ItemScript
{
    [SerializeField] Vector2 spriteOffset = Vector2.zero;
    [SerializeField] float additionalDamping = 25f;
    [SerializeField] float umbrellaDuration = 2f;
    [SerializeField] float brokenDuration = 0.5f;
    [SerializeField] List<Sprite> sprites;
    [SerializeField] SpriteRenderer spriteRenderer;
    public override void PickUpItem(GameObject playerObject)
    {
        base.PickUpItem(playerObject);
        transform.localPosition = spriteOffset;
    }
    public override void UseItem(GameObject playerObject)
    {
        CharacterScript characterScript = playerObject.GetComponent<CharacterScript>();
        Rigidbody2D rb = playerObject.GetComponent<Rigidbody2D>();
        if (!characterScript.usingItem && characterScript.alive)
        {
            StartCoroutine(UmbrellaFloat(characterScript, rb));
        }
    }
    private IEnumerator UmbrellaFloat(CharacterScript characterScript, Rigidbody2D rb)
    {
        characterScript.usingItem = true;
        spriteRenderer.sprite = sprites[1]; // Umbrella Open
        // Massively increase drag for given duration
        rb.linearDamping += additionalDamping;
        float previousAccel = characterScript.accelerationMult;
        // Wait a given duration
        yield return new WaitForSeconds(umbrellaDuration);
        // Restore drag
        rb.linearDamping -= additionalDamping;
        spriteRenderer.sprite = sprites[2];
        yield return new WaitForSeconds(brokenDuration);
        characterScript.usingItem = false;
        characterScript.heldItem = null;
        Destroy(gameObject);
    }
}
