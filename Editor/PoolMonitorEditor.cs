using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace Commons.Editor
{
    [CustomEditor(typeof(PoolMonitor))]
    internal sealed class PoolMonitorEditor : UnityEditor.Editor
    {
        private readonly List<PoolView> _views = new();

        private VisualElement _pools;

        public override bool UseDefaultMargins() => false;

        public override VisualElement CreateInspectorGUI()
        {
            var root = InspectorLayout.Create();
            _pools = new VisualElement();
            InspectorLayout.AddSection(root, TITLE).Add(_pools);

            Refresh();
            root.schedule.Execute(Refresh).Every(REFRESH_INTERVAL_MS);
            return root;
        }

        private void Refresh()
        {
            var monitor = target as PoolMonitor;
            var pools = monitor ? monitor.Pools : null;
            var count = pools?.Count ?? 0;

            if (count != _views.Count || count == 0 && _pools.childCount == 0)
                Rebuild(count);

            for (var i = 0; i < count; i++)
                _views[i].Update(pools[i]);
        }

        private void Rebuild(int count)
        {
            _pools.Clear();
            _views.Clear();

            if (count == 0)
            {
                _pools.Add(InspectorLayout.Hint(NO_POOLS));
                return;
            }

            for (var i = 0; i < count; i++)
            {
                var view = new PoolView();
                _views.Add(view);
                _pools.Add(view.Root);
            }
        }

        private sealed class PoolView
        {
            public VisualElement Root { get; } = new();

            private readonly List<Object> _items = new();
            private readonly ListView _list;
            private readonly Label _expiry;

            public PoolView()
            {
                _list = new ListView(_items, -1, MakeItem, BindItem)
                {
                    headerTitle = INSTANCES_TITLE,
                    showFoldoutHeader = true,
                    showBoundCollectionSize = true,
                    showAddRemoveFooter = false,
                    reorderable = false,
                    selectionType = SelectionType.None,
                    virtualizationMethod = CollectionVirtualizationMethod.DynamicHeight
                };

                var size = _list.Q<TextInputBaseField<int>>();
                if (size != null)
                    size.isReadOnly = true;

                _expiry = InspectorLayout.Hint(string.Empty);
                Root.Add(_list);
                Root.Add(_expiry);
            }

            public void Update(IInspectablePool pool)
            {
                var items = pool.InspectedInstances
                    .Where(instance => instance.Key)
                    .OrderBy(instance => instance.Value)
                    .Select(instance => instance.Key)
                    .ToList();

                if (!items.SequenceEqual(_items))
                {
                    _items.Clear();
                    _items.AddRange(items);
                    _list.RefreshItems();
                }

                var seconds = pool.SecondsUntilDisposal;
                _expiry.text = seconds < 0 ? string.Empty : string.Format(EXPIRY_FORMAT, seconds);
                _expiry.style.display = seconds < 0 ? DisplayStyle.None : DisplayStyle.Flex;
            }

            private static VisualElement MakeItem()
            {
                var field = new ObjectField { allowSceneObjects = true };
                field.RegisterValueChangedCallback(change => field.SetValueWithoutNotify(change.previousValue));
                return field;
            }

            private void BindItem(VisualElement element, int index)
            {
                var field = (ObjectField)element;
                var item = _items[index];
                field.objectType = item ? item.GetType() : typeof(Object);
                field.SetValueWithoutNotify(item);
            }
        }

        private const string TITLE = "Object Pool";
        private const string INSTANCES_TITLE = "Instances";
        private const string NO_POOLS = "No pool is attached to this object.";
        private const string EXPIRY_FORMAT = "Disposes in {0} s while unused.";
        private const long REFRESH_INTERVAL_MS = 500;
    }
}
