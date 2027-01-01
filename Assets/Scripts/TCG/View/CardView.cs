using TCG.Model.Enums;
using TMPro;
using UnityEngine;

namespace TCG.View
{
    public class CardView : MonoBehaviour
    {
        [SerializeField] private MeshRenderer artwork;
        [SerializeField] private TextMeshPro cardName;
        [SerializeField] private TextMeshPro cardId;
        [SerializeField] private TextMeshPro attack;
        [SerializeField] private TextMeshPro health;
        [SerializeField] private TextMeshPro cost;
        
        public CardSnapshot CardSnapshot;
        public ICardViewContainer CurrentViewContainer;
        
        public void MoveTo(ICardViewContainer newViewContainer)
        {
            CurrentViewContainer?.RemoveCard(this);

            newViewContainer?.AddCard(this);

            CurrentViewContainer = newViewContainer;
        }
        

        public void SetData(CardSnapshot data, bool detailed = false)
        {
            CardSnapshot = data;
            CardArtwork.Bind(artwork, data, detailed);
            cardName.text = data.IsHidden ? string.Empty : data.CardName;
            cardId.text = data.IsHidden ? string.Empty : data.InstanceId.ToString();
            attack.text = data.IsHidden ? string.Empty : data.Attack.ToString();
            health.text = data.IsHidden ? string.Empty : data.Health.ToString();
            cost.text = data.IsHidden ? string.Empty : $"Cost {data.Cost}";
        }

        public void ChangeStat(StatType type, int newValue)
        {
            switch (type)
            {
                case StatType.Attack:
                    CardSnapshot.Attack = newValue;
                    attack.text = newValue.ToString();
                    break;
                case StatType.Health:
                    CardSnapshot.Health = newValue;
                    health.text = newValue.ToString();
                    break;
            }
        }

        public void DecreaseHealth(int amount)
        {
            CardSnapshot.Health -= amount;
            if (CardSnapshot.Health < 0)
                CardSnapshot.Health = 0;
            health.text = CardSnapshot.Health.ToString();
        }
    }
}
