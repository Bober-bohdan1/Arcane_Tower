
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CardUI : MonoBehaviour
{
    [Header("Елементи картки")]
    [SerializeField] private Button cardButton;
    [SerializeField] private Image cardBackground;
    [SerializeField] private Image cardImage;
    [SerializeField] private TMP_Text costText;

    [Header("Посилання")]
    [SerializeField] private EnergySystem energySystem;
    [SerializeField] private UnitSpawner unitSpawner;
    [SerializeField] private CardDeck cardDeck;

    [Header("Позиція картки (0-3)")]
    [SerializeField] private int cardSlot = 0;

    [Header("Зображення карток")]
    [SerializeField] private Sprite samuraiSprite;
    [SerializeField] private Sprite archerSprite;
    [SerializeField] private Sprite phoenixSprite;
    [SerializeField] private Sprite oniSprite;
    [SerializeField] private Sprite fireballSprite;
    [SerializeField] private Sprite healSprite;

    [Header("Вартість")]
    [SerializeField] private int samuraiCost = 3;
    [SerializeField] private int archerCost = 4;
    [SerializeField] private int phoenixCost = 5;
    [SerializeField] private int oniCost = 6;
    [SerializeField] private int fireballCost = 4;
    [SerializeField] private int healCost = 3;

    [Header("Кольори")]
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color selectedColor = Color.yellow;
    [SerializeField] private Color disabledColor = Color.gray;
    [Header("Анімація")]
    [SerializeField] private CardAnimation cardAnimation;

    private int currentCardId;
    private int currentCost;

    void Start()
    {
        if (cardButton == null)
            cardButton = GetComponent<Button>();

        if (cardBackground == null)
            cardBackground = GetComponent<Image>();

        if (cardButton != null)
            cardButton.onClick.AddListener(SelectCard);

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

    void Update()
    {
        if (energySystem == null || cardBackground == null)
            return;

        bool enoughEnergy =
            energySystem.CanSpend(currentCost);

        bool selected =
            unitSpawner != null &&
            unitSpawner.SelectedUnitIndex == currentCardId;

        cardBackground.color = !enoughEnergy
            ? disabledColor
            : selected ? selectedColor : normalColor;

        if (cardButton != null)
            cardButton.interactable =
                currentCardId != 0 && enoughEnergy;
    }


    private void UpdateCard()
    {
        if (cardDeck == null)
            return;

        if (cardSlot < 0 ||
            cardSlot >= cardDeck.ActiveCards.Count)
            return;

        int newCardId = cardDeck.ActiveCards[cardSlot];

        // Якщо картка не змінилася — анімація не потрібна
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

        if (cardSlot < 0 ||
            cardSlot >= cardDeck.ActiveCards.Count)
            return;

        currentCardId = cardDeck.ActiveCards[cardSlot];

        currentCost = GetCardCost(currentCardId);

        if (costText != null)
            costText.text = currentCost.ToString();

        if (cardImage != null)
            cardImage.sprite = GetCardSprite(currentCardId);
    }


    private int GetCardCost(int id)
    {
        switch (id)
        {
            case 1: return samuraiCost;
            case 2: return archerCost;
            case 3: return phoenixCost;
            case 4: return oniCost;
            case 5: return fireballCost;
            case 6: return healCost;
            default: return 0;
        }
    }

    private Sprite GetCardSprite(int id)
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

    private void SelectCard()
    {
        if (unitSpawner == null || currentCardId == 0)
            return;

        switch (currentCardId)
        {
            case 1:
                unitSpawner.SelectSamurai();
                break;

            case 2:
                unitSpawner.SelectArcher();
                break;

            case 3:
                unitSpawner.SelectPhoenix();
                break;

            case 4:
                unitSpawner.SelectOni();
                break;

            case 5:
                unitSpawner.SelectFireball();
                break;

            case 6:
                unitSpawner.SelectHealing();
                break;
        }
    }
}
