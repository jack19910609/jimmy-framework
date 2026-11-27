using System.Collections.Specialized;
using ObservableCollections;
using UnityEngine;
using UnityEngine.UI;

public class ObservableCollectionsSample : MonoBehaviour
{
    [SerializeField] Button prefab;
    [SerializeField] GameObject root;

    ObservableRingBuffer<int> collection;

    ISynchronizedView<int, GameObject> view;

    void Start()
    {
        collection = new ObservableRingBuffer<int>();
        view = collection.CreateView(x =>
            {
                var item = Instantiate(prefab, root.transform);
                item.GetComponentInChildren<Text>().text = x.ToString();

                item.transform.SetParent(root.transform);

                return item.gameObject;
            });
        view.ViewChanged += View_ViewChanged;
    }

    void View_ViewChanged(in SynchronizedViewChangedEventArgs<int, GameObject> eventArgs)
    {
        if(eventArgs.Action == NotifyCollectionChangedAction.Remove)
        {
             Destroy(eventArgs.OldItem.View);
        }
    }
    void OnDestroy()
    {
        view.Dispose();
    }
}