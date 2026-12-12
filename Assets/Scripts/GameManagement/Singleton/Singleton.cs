using UnityEngine;

public class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
    public static T _instace;
    public static T Instance 
    {
        get
        {
            if(_instace == null)
            {
                _instace = Object.FindAnyObjectByType<T>();

                if(_instace == null)
                {
                    GameObject singletonObject = new GameObject(typeof(T).Name + "Singleton");

                    _instace = singletonObject.AddComponent<T>();
                }
            }

            return _instace;

        }
    }

    protected virtual void Awake()
    {
        if(_instace == null)
        {
            _instace = this as T;
            DontDestroyOnLoad(gameObject);
        }
        else if(_instace != this)
        {
            Destroy(gameObject);
        }
    }
}
