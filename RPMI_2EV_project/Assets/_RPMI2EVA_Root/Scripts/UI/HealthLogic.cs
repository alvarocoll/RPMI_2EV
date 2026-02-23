using UnityEngine;
using UnityEngine.UI;

public class HealthLogic : MonoBehaviour
{
    [SerializeField] Image healthUI;

    // Update is called once per frame
    void Update()
    {
        HealthUpdater();
    }

    void HealthUpdater()
    {
        healthUI.fillAmount = GameManager.Instance.playerHealth;
    }
}
