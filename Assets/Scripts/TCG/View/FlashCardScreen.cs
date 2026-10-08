using TMPro;
using UnityEngine;

namespace TCG.View
{
    public class FlashCardScreen: MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI cardName;
        [SerializeField] private TextMeshProUGUI cardId;
        [SerializeField] private TextMeshProUGUI attack;
        [SerializeField] private TextMeshProUGUI health;
        private CardSnapshot _cardSnapshot;
        
        public void SetData(CardSnapshot data)
        {
            _cardSnapshot = data;
            cardName.text = data.CardName;
            cardId.text =  data.InstanceId.ToString();
            attack.text = data.Attack.ToString();
            health.text = data.CurrentHealth.ToString();
        }
    }
}