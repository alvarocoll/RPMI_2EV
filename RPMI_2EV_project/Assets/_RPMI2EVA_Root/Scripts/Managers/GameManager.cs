using UnityEditorInternal;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    //Declaración Singleton
    private static GameManager instance; //Definición de la fortaleza de datos
    public static GameManager Instance
    {
        get 
        {
            if (instance == null) Debug.Log("No hay Game Manager!");
            return instance;
        }
    
    }
    //Fin del singleton

    //TODAS LAS VARIABLES DE LA FORTALEZA DEBEN SER PÚBLICAS
    public float playerHealth;
    public int playerPoints;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
