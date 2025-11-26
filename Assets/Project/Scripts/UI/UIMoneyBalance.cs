using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIMoneyBalance : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI balanceTxt;
    public void Initialize(int currentBalance)
    {
        balanceTxt.SetText(currentBalance.ToString());

        EventBus.Subscribe<MoneyAdded_event>(OnMoneyChanged);
    }
    private void OnMoneyChanged(MoneyAdded_event e)
    {
        balanceTxt.SetText(e.currentBalance.ToString());
    }
}
