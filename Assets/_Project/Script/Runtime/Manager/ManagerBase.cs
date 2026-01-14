using UnityEngine;

public abstract class ManagerBase<T> : MonoBehaviour where T : ManagerBase<T>
{
    #region Singleton

    private static T _instance;
    public static T Instance
    {
        get
        {
            if (_instance is not null) return _instance;
            _instance = FindAnyObjectByType<T>();
            if (_instance is not null) return _instance;
            var obj = new GameObject(typeof(T).Name);
            _instance = obj.AddComponent<T>();
            DontDestroyOnLoad(obj);
            return _instance;
        }
    }
    
    #endregion
    
    private void Awake()
    {
        _instance ??= this as T;

        DontDestroyOnLoad(gameObject);
    }
}
