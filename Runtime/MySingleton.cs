using UnityEngine;

namespace MyCore
{
    /// <summary>
    /// Lazy MonoBehaviour singleton. Auto-creates on first <see cref="Instance"/> access,
    /// finds an existing instance in the scene once, survives scene loads
    /// (DontDestroyOnLoad), and guards against re-spawn after destruction.
    ///
    /// Self-contained — depends only on UnityEngine. Subclass it:
    ///   <c>public class AudioManager : MySingleton&lt;AudioManager&gt; { }</c>
    /// then access via <c>AudioManager.Instance</c>. Override Awake/OnDestroy with
    /// <c>base.Awake()</c> / <c>base.OnDestroy()</c> when you need lifecycle hooks.
    /// </summary>
    public class MySingleton<T> : MonoBehaviour where T : MonoBehaviour
    {
        private static T _instance;
        private static bool _destroyed;     // prevents recreation after destroy
        private static bool _initialized;   // ensures the scene lookup runs only once

        public static T Instance
        {
            get
            {
                if (_destroyed)
                {
                    Debug.LogWarning(typeof(T) + " was destroyed. No new instance created.");
                    return null;
                }

                if (_instance != null)
                    return _instance;

                if (!_initialized)
                {
                    _instance = FindObjectOfType<T>();
                    _initialized = true;
                }

                if (_instance == null)
                {
                    var obj = new GameObject(typeof(T).Name);
                    _instance = obj.AddComponent<T>();
                    DontDestroyOnLoad(obj);
                }

                return _instance;
            }
        }

        /// <summary>True when a live instance exists and has not been destroyed.</summary>
        public static bool IsActive => _instance != null && !_destroyed;

        protected virtual void Awake()
        {
            if (_instance == null)
            {
                _instance = this as T;
                DontDestroyOnLoad(gameObject);
            }
            else if (_instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _destroyed = false;
        }

        protected virtual void OnDestroy()
        {
            // Do NOT use the Instance getter here — it would recreate the object mid-teardown.
            if (_instance == this)
            {
                _instance = null;
                _destroyed = true;
            }
        }
    }
}
