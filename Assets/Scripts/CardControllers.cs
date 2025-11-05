using UnityEngine;

public class CardControllers : MonoBehaviour
{
    public Sprite frontSprite;
    public Sprite BackSprite;
    public float uncoverTime = 12.0f;
}

// Use this for initialization
    void Start()
    {
        GameObject card = new GameObject("Card");
        GameObject cardFront = new GameObject("CardFront");
        GameObject cardBack = new GameObject("CardBack");

        cardFront.transform.parent = card.transform; // make front child of card
        cardBack.transform.parent = card.transform; // make back child of card

        // front (motive)
        cardFront.AddComponent<SpriteRenderer>();
        cardFront.GetComponent<SpriteRenderer>().sprite = frontSprite;
        cardFront.GetComponent<SpriteRenderer>().sortingOrder = -1;
        
        // back 
        cardBack.AddComponent<SpriteRenderer>();
        cardBack.GetComponent<SpriteRenderer>().sprite = backSprite;
        cardBack.GetComponent<SpriteRenderer>().sortingOrder = 1;

        int cardWidth = (int)frontSprite.rect.width;
        int cardHeight = (int)frontSprite.rect.height;

    ;

    private List<Sprite> spritePairs;
    
    
    
}

    // Update is called once per frame
   private void PrepareSprites()
   {
       spritePairs = new List<Sprite>();
       for (int i=0;i<Sprites>.Length)
   }
}
