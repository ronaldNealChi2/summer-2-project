using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    
    void Awake()
    {
        // Make object a Singleton
       if(Instance == null)
       {
        Instance = this;
        DontDestroyOnLoad(gameObject);
        
       }
       else{
        Destroy(gameObject);
       }
    }
}
