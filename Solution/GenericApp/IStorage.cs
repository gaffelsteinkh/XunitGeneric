using System;

namespace GenericApp;

public interface IStorage<T>
{
    T Add(T item);
    T[] CheckList();
    void Remove(T item);
    T GetByIndex(int index);
}
