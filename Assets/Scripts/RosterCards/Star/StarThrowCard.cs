using UnityEngine;
using UnityEngine.UI;

public class StarThrowCard : MonoBehaviour, ICardable
{
    [Header("Card Info")]
    [SerializeField] private string cardName = "Star Throw";
    [SerializeField, TextArea(3, 5)] private string cardDescription = "Throws a star at the enemy";
    [SerializeField] private string damageOrNot = "Damage";

    [Header("Settings")]
    [SerializeField] private GameObject starPrefab;
    [SerializeField] private float spawnHeight = 12f;

    [Header("Visual")]
    [SerializeField] private Sprite cardSprite;
    [SerializeField] private Image cardUI;

    public string DamageableOrNot => damageOrNot;
    public string CardName => cardName;
    public string CardDescription => cardDescription;
    public CardType Type => CardType.Offensive;
    public Sprite CardVisual => cardSprite;

    public bool IsDirectionalCard => false;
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
            Vector3 spawnPosition = new Vector3(character.transform.position.x, character.transform.position.y + spawnHeight, 0f);

            GameObject starObj = Instantiate(starPrefab, spawnPosition, Quaternion.identity);
            GetComponent<MatchCardUse>()?.CopyTo(starObj);

            if (starObj.TryGetComponent(out StarProjectile starProjectile))
            {
                starProjectile.Init(character.gameObject, target.transform);
            }
        }

        Destroy(gameObject);
    }
}
