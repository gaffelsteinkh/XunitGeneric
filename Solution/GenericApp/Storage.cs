using System;


namespace GenericApp;

public class Storage<T> : IStorage<T>
{
    public List<T> StorageList = new();
    public T Add(T item)
    {
        StorageList.Add(item);
        return item;
    } 
    public T[] CheckList() => StorageList.ToArray();

    public void Remove(T item) => StorageList.Remove(item);
    
    public T GetByIndex(int index)
    {
        if (index < 0 || index >= StorageList.Count)
        {
            throw new IndexOutOfRangeException("Nothing in the list");
        }
        return StorageList[index];
    }
   


}
