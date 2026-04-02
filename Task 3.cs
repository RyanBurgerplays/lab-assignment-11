using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Task3 : MonoBehaviour
{
    //      \u2660  \u2663  \u2665  \u2666
    public bool HasWinner = false;
    public bool IsOver = false;
   
    public class CardData
    {
        public string CardFace;
        public string CardSuite;

        public override string ToString()
        {
            return $"{CardFace} {CardSuite}";
        }
    }

    public List<CardData> shuffledDeck = new List<CardData>();
    public List<CardData> cardDeck = new List<CardData>();
    public List<CardData> myHand = new List<CardData>();
    private void Awake()
    {
        cardDeck.Add(new CardData { CardFace = "K", CardSuite = "\u2660"});
        cardDeck.Add(new CardData { CardFace = "Q", CardSuite = "\u2660"});
        cardDeck.Add(new CardData { CardFace = "J", CardSuite = "\u2660" });
        cardDeck.Add(new CardData { CardFace = "A", CardSuite = "\u2660" });
        cardDeck.Add(new CardData { CardFace = "K", CardSuite = "\u2663" });
        cardDeck.Add(new CardData { CardFace = "Q", CardSuite = "\u2663" });
        cardDeck.Add(new CardData { CardFace = "J", CardSuite = "\u2663" });
        cardDeck.Add(new CardData { CardFace = "A", CardSuite = "\u2663" });
        cardDeck.Add(new CardData { CardFace = "K", CardSuite = "\u2665" });
        cardDeck.Add(new CardData { CardFace = "Q", CardSuite = "\u2665" });
        cardDeck.Add(new CardData { CardFace = "J", CardSuite = "\u2665" });
        cardDeck.Add(new CardData { CardFace = "A", CardSuite = "\u2665" });
        cardDeck.Add(new CardData { CardFace = "K", CardSuite = "\u2666" });
        cardDeck.Add(new CardData { CardFace = "Q", CardSuite = "\u2666" });
        cardDeck.Add(new CardData { CardFace = "J", CardSuite = "\u2666" });
        cardDeck.Add(new CardData { CardFace = "A", CardSuite = "\u2666" });

        //Run a while loop until the game is won or the deck is empty
        //If the hand is not a winning hand, discard a random card from the hand and draw another one from the deck. "I discarded A and drew A. My hand is: K, K, A, J. This is not a winning hand. I will attempt to play another round."
        //If the hand is a winning hand, log the win and break: "I discarded K and drew Q. My hand is: K, Q, A, J¨. The game is WON."
        //If the deck is empty, log the loss and break: "The deck is empty. The game is LOST."

    }
    private void Start()
    {
        shuffledDeck = cardDeck.OrderBy(x => Random.value).ToList();
        FirstDraw();
    }
    public void FirstDraw()
    {
        for (int i = 0; i < 4; i++)
        {
            myHand.Add(shuffledDeck[1]);
            shuffledDeck.Remove(shuffledDeck[1]);
        }
        Debug.Log("I made the initial deck and draw. My hand is: " + string.Join(", ", myHand));
        StartCoroutine(TheGame());
        //CheckHand();
}



    IEnumerator TheGame()
    {
        while(IsOver == false || HasWinner == false)
        {
            if(HasWinner == true || IsOver == true) { StopCoroutine(TheGame()); }
            yield return new WaitForSeconds(1f);
            int randomint = Random.Range(0,myHand.Count);
            Debug.Log($"I discarded {myHand[randomint]} and drew {shuffledDeck[0]}.");
            myHand.Remove(myHand[randomint]);
            myHand.Add(shuffledDeck[0]);
            shuffledDeck.Remove(shuffledDeck[0]);
            Debug.Log($"My hand is: {string.Join(", ", myHand)}.");
            CheckHand();
        
        }
        yield break;
    }
    public void CheckHand()
    {
        if(myHand.GroupBy(card => card.CardSuite).Any(g => g.Count() >= 3))
        {
            HasWinner = true;
            StopCoroutine(TheGame());
        }

        if (HasWinner)
        {
           Debug.Log("The game is WON.");
            IsOver = true;
            StopCoroutine(TheGame());
        }
        if (shuffledDeck.Count < 1)
        {
            Debug.Log("The deck is empty. The game is LOST.");
            IsOver = true;

            StopCoroutine(TheGame());
        }
       // if (HasWinner == false || IsOver == false) { StartCoroutine(TheGame()); }
    }



}
