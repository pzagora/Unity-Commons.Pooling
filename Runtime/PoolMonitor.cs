#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;

namespace Commons
{
    [AddComponentMenu("")]
    [DisallowMultipleComponent]
    internal sealed class PoolMonitor : MonoBehaviour
    {
        private readonly List<IInspectablePool> _pools = new();

        public IReadOnlyList<IInspectablePool> Pools => _pools;

        public static void Attach(Transform parent, IInspectablePool pool)
        {
            if (!parent)
                return;

            if (!parent.TryGetComponent<PoolMonitor>(out var monitor))
            {
                monitor = parent.gameObject.AddComponent<PoolMonitor>();
                monitor.hideFlags = HideFlags.DontSave;
            }

            monitor._pools.Add(pool);
        }
    }
}
#endif
