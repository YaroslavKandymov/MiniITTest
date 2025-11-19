using ObservableCollections;
using R3;

namespace MiniITTest.Extensions
{
    public static class ObservableExtensions
    {
        public static Observable<T> ObserveAddWithExisting<T>(this IObservableCollection<T> collection)
        {
            return collection.ObserveAdd()
                .Select(evt => evt.Value)
                .Prepend(collection);
        }
    }
}