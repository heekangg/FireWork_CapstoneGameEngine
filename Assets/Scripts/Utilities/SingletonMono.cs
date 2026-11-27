using UnityEngine;

// 씬에 하나만 존재하는 매니저용 기반 클래스. 처음 접근할 때 없으면 자동으로 만들어요.
public class SingletonMono<T> : MonoBehaviour where T : Component
{
	static T singleton;
	static bool appClosed;

	public static T Singleton
	{
		get
		{
			if (appClosed) return null;
			if (singleton != null) return singleton;

			singleton = FindFirstObjectByType<T>();
			if (singleton == null)
				singleton = new GameObject(typeof(T).Name).AddComponent<T>();

			DontDestroyOnLoad(singleton.gameObject);
			return singleton;
		}
	}

	protected virtual void Awake()
	{
		if (singleton == null)
		{
			singleton = this as T;
			DontDestroyOnLoad(gameObject);
		}
		else if (singleton != this)
		{
			Destroy(gameObject);
		}
	}

	protected virtual void OnDestroy()
	{
		if (singleton == this) singleton = null;
	}

	protected virtual void OnApplicationQuit()
	{
		appClosed = true;
	}
}
