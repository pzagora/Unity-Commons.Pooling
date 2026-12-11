using System.Collections.Generic;
using Object = UnityEngine.Object;

namespace Commons
{
    internal interface IInspectablePool
    {
        int ActiveCount { get; }
        int Count { get; }
        int SecondsUntilDisposal { get; }
        IEnumerable<KeyValuePair<Object, ObjectPoolStatus>> InspectedInstances { get; }
    }
}
