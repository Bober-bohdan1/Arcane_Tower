
using UnityEngine;
using UnityEngine.InputSystem;

public class TowerTester : MonoBehaviour
{
    [SerializeField] private Tower tower;

    void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            tower.TakeDamage(500);
        }
        if (Keyboard.current.hKey.wasPressedThisFrame)
        {
            tower.Heal(300);
        }
    }
}
