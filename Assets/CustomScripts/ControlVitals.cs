using Unity.VisualScripting;
using UnityEngine;
public class ControlVitals : MonoBehaviour
{
    Renderer aRenderer;
   
    
    public void TakeDamage(int amount)
    {
        GameManager.Instance.TakeDamage(amount);
    }

    public void Heal(int amount)
    {
        GameManager.Instance.Heal(amount);
    }
}
