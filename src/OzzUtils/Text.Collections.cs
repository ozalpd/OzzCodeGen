using System.Collections.Generic;

namespace OzzUtils
{
    public static partial class Text
    {
        public static ICollection<string> AddUnique(this ICollection<string> collection, string item)
        {
            if (!string.IsNullOrEmpty(item) && !collection.Contains(item))
                collection.Add(item);
            return collection;
        }

        public static ICollection<string> AddUnique(this ICollection<string> collection, params string[] items)
        {
            foreach (var item in items)
            {
                collection.AddUnique(item);
            }

            return collection;
        }

        public static ICollection<string> AddUnique(this ICollection<string> collection, string item, char separator)
        {
            if (!string.IsNullOrEmpty(item))
            {
                var items = item.Split(separator);
                foreach (var i in items)
                {
                    collection.AddUnique(i);
                }
            }
            return collection;
        }
    }
}
