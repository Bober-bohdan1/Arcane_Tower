
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Image fillImage;

    private Enemy unit;
    private Tower tower;

    void Awake()
    {
        unit = GetComponentInParent<Enemy>();
        tower = GetComponentInParent<Tower>();
    }

    void LateUpdate()
    {
        if (unit != null)
        {
            SetHealth(
                unit.GetCurrentHealth(),
                unit.GetMaxHealth()
            );

            if (!unit.IsAlive())
                gameObject.SetActive(false);
        }
        else if (tower != null)
        {
            SetHealth(
                tower.GetCurrentHealth(),
                tower.GetMaxHealth()
            );

            if (!tower.IsAlive())
                gameObject.SetActive(false);
        }

        transform.rotation = Quaternion.identity;
    }

    public void SetHealth(int currentHealth, int maxHealth)
    {
        if (fillImage == null || maxHealth <= 0)
            return;

        fillImage.fillAmount = Mathf.Clamp01(
            (float)currentHealth / maxHealth
        );
    }
}
