using UnityEngine;


    public class ControlVitals : MonoBehaviour
    {
        public void TakeDamage(int amount)
        {
            GameManager.Instance.TakeDamage(amount);
        }

        public void Heal(int amount)
        {
            GameManager.Instance.Heal(amount);
        }
    }
