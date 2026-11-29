using UnityEngine;
using UnityEngine.UI;

public class ThunderStrikeCard : MonoBehaviour, ICardable
{
    [Header("Card Info")]
    [SerializeField] private string cardName = "ThunderStrike Card";
    [SerializeField, TextArea(3, 5)] private string cardDescription = "Unleashes a powerful thunder strike.";
    [SerializeField] private string damageOrNot = "8";

    [Header("Settings")]
    [SerializeField] private GameObject tsPrefab;

    public string CardName => cardName;
    public string CardDescription => cardDescription;
    public CardType Type => CardType.Offensive;
    public string DamageableOrNot => damageOrNot;

    // Cambiado a Sprite para coincidir con ICardable.CardVisual
    public Sprite CardVisual => cardSprite;

    public bool IsDirectionalCard => false;

    [Header("Visual")]
    [SerializeField] public Sprite cardSprite;
    [SerializeField] private Image cardUI;

    public void SetUI(Image uiImage)
    {
        cardUI = uiImage;

        if (cardUI != null)
        {
            cardUI.sprite = cardSprite;

            cardUI.enabled = true;
        }
    }

    public bool CanBeUsed(CharacterCoordinator user) => true;

    public void ExecuteCard(CharacterCoordinator character)
    {
        CharacterCoordinator target = null;

        CharacterCoordinator[] allPlayers = FindObjectsByType<CharacterCoordinator>(FindObjectsSortMode.None);

        foreach (CharacterCoordinator p in allPlayers)
        {
            if (p.gameObject != character.gameObject)
            {
                target = p;
                break;
            }
        }

        if (target != null)
        {
            GameObject th = Instantiate(tsPrefab, target.transform.position, Quaternion.identity);
            GetComponent<MatchCardUse>()?.CopyTo(th);

            if (th.TryGetComponent(out ThunderProjectile tProj))
            {
                tProj.Init(character.gameObject);
            }
        }

        Destroy(gameObject);
    }
}
