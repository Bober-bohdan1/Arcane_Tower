
using UnityEngine;
using System;
using System.Collections.Generic;

public class CardDeck : MonoBehaviour
{
    private Queue<int> deck = new Queue<int>();
    private List<int> activeCards = new List<int>();

    public IReadOnlyList<int> ActiveCards => activeCards;

    public event Action OnDeckChanged;

    void Awake()
    {
        activeCards.AddRange(new int[] { 1, 2, 3, 4 });

        deck.Enqueue(5); // Fireball
        deck.Enqueue(6); // Heal
    }

    public bool IsCardActive(int cardId)
    {
        return activeCards.Contains(cardId);
    }

    public int GetNextCard()
    {
        return deck.Count > 0 ? deck.Peek() : 0;
    }

    public void UseCard(int cardId)
    {
        int index = activeCards.IndexOf(cardId);

        if (index == -1 || deck.Count == 0)
            return;

        deck.Enqueue(cardId);
        activeCards[index] = deck.Dequeue();

        OnDeckChanged?.Invoke();

        Debug.Log("Використано картку: " + cardId);
    }
}
