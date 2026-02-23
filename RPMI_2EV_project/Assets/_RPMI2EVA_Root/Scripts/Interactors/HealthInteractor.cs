using UnityEngine;

public class HealthInteractor : MonoBehaviour
{
    [SerializeField] bool isPositive;
    [SerializeField] float quantity;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (isPositive)
            {
                GameManager.Instance.playerHealth += quantity;
                gameObject.SetActive(false);
            }
            else
            {
                GameManager.Instance.playerHealth -= quantity;
                gameObject.SetActive(false);
            }
            
        }
    }
}
