using System.Collections;
using UnityEngine;

namespace SlotMachine.Animation
{
    /// <summary>
    /// A single persistent MonoBehaviour used to run coroutines on behalf of plain
    /// C# view objects, so the views do not each need to be MonoBehaviours.
    /// </summary>
    public sealed class CoroutineHost : MonoBehaviour
    {
        private static CoroutineHost _instance;

        public static CoroutineHost Instance
        {
            get
            {
                if (_instance != null) return _instance;
                var go = new GameObject("CoroutineHost");
                DontDestroyOnLoad(go);
                _instance = go.AddComponent<CoroutineHost>();
                return _instance;
            }
        }

        public Coroutine Run(IEnumerator routine) => StartCoroutine(routine);

        public void Stop(Coroutine routine)
        {
            if (routine != null) StopCoroutine(routine);
        }
    }
}
