using UnityEngine;
using UnityEngine.UI;

public class FireBallCard : MonoBehaviour, ICardable
{
    [Header("Card Info")]
    [SerializeField] private string cardName = "FireBall";
    [SerializeField, TextArea(3, 5)] private string cardDescription = "Throws a fireball";
    [SerializeField] private string damageOrNot = "10";

    [Header("Settings")]
    [SerializeField] private GameObject fbPrefab;

    [Header("Visual")]
    [SerializeField] private Sprite cardSprite;
    [SerializeField] private Image cardUI;

    public string DamageableOrNot => damageOrNot;
    public CardType Type => CardType.Offensive;
    public string CardName => cardName;
    public string CardDescription => cardDescription;
    public Sprite CardVisual => cardSprite;

    public bool IsDirectionalCard => true;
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
        Transform spawnPoint = character.Grab != null && character.Grab.throwPoint != null ? character.Grab.throwPoint : character.transform;

        GameObject fireball = Instantiate(fbPrefab, spawnPoint.position, Quaternion.identity);
        GetComponent<MatchCardUse>()?.CopyTo(fireball);

        Vector2 direction = character.Combat.FacingSign > 0f ? Vector2.right : Vector2.left;
        if (fireball.TryGetComponent(out FireProjectile script))
        {
            script.Init(direction, character.gameObject);
            DirectionalCardPlayed.ReportLaunch(character, direction.x, this);
        }

        Destroy(gameObject);



       
           
        
    }
}
