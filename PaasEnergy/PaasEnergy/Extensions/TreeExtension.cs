namespace PaasEnergy.Extensions
{
    public class TreeExtension<T>
    {
        //递归查找所有符合条件的节点
        public static List<TreeViewItem<T>> FindAll(List<TreeViewItem<T>> root, Func<T, bool> predicate)
        {
            List<TreeViewItem<T>> results = new List<TreeViewItem<T>>();

            // 递归检查每个子节点  
            foreach (var child in root)
            {
                //检查当前节点是否匹配
                if (predicate(child.Value))
                {
                    results.Add(child);
                }

                results.AddRange(FindAll(child.Items, predicate));
            }

            return results;
        }
    }
}
