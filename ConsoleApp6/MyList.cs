using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    public class MyList<T>
    {
        private T[] _items;
        public int Count { get; private set; }
        public int Capacity => _items.Length;

        public MyList(int capacity = 4)
        {
            _items = new T[capacity];
        }

        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= Count)
                    throw new ArgumentOutOfRangeException(nameof(index));
                return _items[index];
            }
            set
            {
                if (index < 0 || index >= Count)
                    throw new ArgumentOutOfRangeException(nameof(index));
                _items[index] = value;
            }
        }

        public void Add(T item)
        {
            if (Count == Capacity)
                Resize();

            _items[Count++] = item;
        }

        private void Resize()
        {
            T[] newArr = new T[Capacity * 2];
            Array.Copy(_items, newArr, Count);
            _items = newArr;
        }

        public void Clear()
        {
            _items = new T[Capacity];
            Count = 0;
        }

        public bool Exist(T item)
        {
            for (int i = 0; i < Count; i++)
                if (Equals(_items[i], item))
                    return true;

            return false;
        }



        public bool Remove(T item)
        {
            int index = IndexOf(item);
            if (index == -1)
                return false;

            for (int i = index; i < Count - 1; i++)
                _items[i] = _items[i + 1];

            Count--;
            return true;
        }

        public int IndexOf(T item)
        {
            for (int i = 0; i < Count; i++)
                if (Equals(_items[i], item))
                    return i;
            return -1;
        }



        public int LastIndexOf(T item)
        {
            for(int i=Count-1;i>=0;i--)
            {
                if(Equals(_items[i], item))
                    return i;
            }
            return -1;
        }
    }


}

