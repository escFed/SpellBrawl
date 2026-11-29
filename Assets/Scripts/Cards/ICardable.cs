using UnityEngine;
using UnityEngine.UI;

public interface ICardable
{
    string CardName { get; }
    string CardDescription { get; }
    CardType Type { get; }

    Sprite CardVisual { get; }
    string DamageableOrNot { get; }
    bool CanBeUsed(CharacterCoordinator user);
    void ExecuteCard(CharacterCoordinator character);
    void SetUI(Image uiImage);

    bool IsDirectionalCard { get; }
}

// Cards with this marker allow regular movement during their cast state.
public interface IMobileCard { }
