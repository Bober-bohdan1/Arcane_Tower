
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EnergyUI : MonoBehaviour
{
    [Header("Система енергії")]
    [SerializeField] private EnergySystem energySystem;

    [Header("Елементи інтерфейсу")]
    [SerializeField] private Slider energyBar;
    [SerializeField] private TMP_Text energyText;

    void Start()
    {
        if (energySystem == null ||
            energyBar == null ||
            energyText == null)
        {
            Debug.LogError("EnergyUI: не всі поля підключені!");
            enabled = false;
            return;
        }

        energyBar.minValue = 0;
        energyBar.maxValue = energySystem.MaxEnergy;
        energyBar.wholeNumbers = true;
        energyBar.interactable = false;

        UpdateEnergyUI();
    }

    void Update()
    {
        UpdateEnergyUI();
    }

    private void UpdateEnergyUI()
    {
        int current = energySystem.CurrentEnergy;
        int maximum = energySystem.MaxEnergy;

        energyBar.value = current;

        energyText.text = current.ToString();
    }
}
