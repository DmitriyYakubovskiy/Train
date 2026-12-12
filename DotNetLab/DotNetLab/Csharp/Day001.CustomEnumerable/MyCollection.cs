using System.Collections;

public class MyCollection<T> : IEnumerable<T>
{
    private readonly T[] _items;

    public MyCollection(T[] items)
    {
        _items = items;
    }

    public IEnumerator<T> GetEnumerator()
    {
        return new MyEnumerator<T>(_items);
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}

public class MyEnumerator<T> : IEnumerator<T>
{
    private readonly T[] _items;
    private int _index = -1;

    public T Current
    {
        get
        {
            if (_index < 0 || _index >= _items.Length)
            {
                throw new InvalidOperationException();
            }
            return _items[_index];
        }
    }

    object IEnumerator.Current => Current;

    public MyEnumerator(T[] items)
    {
        _items = items; 
    }

    public void Dispose()
    {

    }

    public bool MoveNext()
    {
        if (_index < _items.Length - 1)
        {
            _index++;
            return true;
        }
        else if (_index == _items.Length - 1)
        {
            _index++;
            return false;
        }
        else
        {
            return false;
        }
    }

    public void Reset()
    {
        _index = -1;
    }
}