
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class NextCardUI : MonoBehaviour
{
    [Header("Посилання")]
    [SerializeField] private CardDeck cardDeck;
    [SerializeField] private CardAnimation cardAnimation;

    [Header("Інтерфейс")]
    [SerializeField] private Image cardImage;
    [SerializeField] private TMP_Text cardName;

    [Header("Зображення")]
    [SerializeField] private Sprite samuraiSprite;
    [SerializeField] private Sprite archerSprite;
    [SerializeField] private Sprite phoenixSprite;
    [SerializeField] private Sprite oniSprite;
    [SerializeField] private Sprite fireballSprite;
    [SerializeField] private Sprite healSprite;

    private int currentCardId = -1;

    void Start()
    {
        ApplyCardUpdate();
    }

    void OnEnable()
    {
        if (cardDeck != null)
            cardDeck.OnDeckChanged += UpdateCard;
    }

    void OnDisable()
    {
        if (cardDeck != null)
            cardDeck.OnDeckChanged -= UpdateCard;
    }

    private void UpdateCard()
    {
        if (cardDeck == null)
            return;

        int newCardId = cardDeck.GetNextCard();

        if (newCardId == currentCardId)
            return;

        if (cardAnimation != null)
            cardAnimation.PlayChangeAnimation(ApplyCardUpdate);
        else
            ApplyCardUpdate();
    }

    private void ApplyCardUpdate()
    {
        if (cardDeck == null)
            return;

        currentCardId = cardDeck.GetNextCard();

        if (cardImage != null)
            cardImage.sprite = GetSprite(currentCardId);

        if (cardName != null)
            cardName.text = GetCardName(currentCardId);
    }

    private Sprite GetSprite(int id)
    {
        switch (id)
        {
            case 1: return samuraiSprite;
            case 2: return archerSprite;
            case 3: return phoenixSprite;
            case 4: return oniSprite;
            case 5: return fireballSprite;
            case 6: return healSprite;
            default: return null;
        }
    }

    private string GetCardName(int id)
    {
        switch (id)
        {
            case 1: return "Самурай";
            case 2: return "Лучник";
            case 3: return "Фенікс";
            case 4: return "Оні";
            case 5: return "Fireball";
            case 6: return "Heal";
            default: return "";
        }
    }
}
