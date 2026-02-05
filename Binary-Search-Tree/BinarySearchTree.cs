namespace BinarySearchTree;

public class BinarySearchTree<T> where T : IComparable<T>
{
    private Node? _head;

    private class Node
    {
        public T Value;
        private Node? _left;
        private Node? _right;

        public Node(T value)
        {
            Value = value;
        }

        public void Insert(T value)
        {
            ref var branch = ref value.CompareTo(Value) < 0
                ? ref _left
                : ref _right;

            if (branch is null)
            {
                branch = new Node(value);
            }
            else
            {
                branch.Insert(value);
            }
        }

        public Node Min()
        {
            return _left is null ? this : _left.Min();
        }

        public Node Max()
        {
            return _right is null ? this : _right.Max();
        }

        public Node? Find(T value)
        {
            var comparison = value.CompareTo(Value);

            if (comparison == 0)
            {
                return this;
            }

            return comparison < 0
                ? _left?.Find(value)
                : _right?.Find(value);
        }

        public bool Remove(T value, out Node? root)
        {
            var comparison = value.CompareTo(Value);

            if (comparison < 0)
            {
                root = this;
                return _left?.Remove(value, out _left) ?? false;
            }

            if (comparison > 0)
            {
                root = this;
                return _right?.Remove(value, out _right) ?? false;
            }

            if (_left is null || _right is null)
            {
                root = _left ?? _right;
                return true;
            }

            var leftMax = _left.Max();
            _ = _left.Remove(leftMax.Value, out _left);
            Value = leftMax.Value;
            root = this;
            return true;
        }

        public void AddTo(ICollection<T> list)
        {
            _left?.AddTo(list);
            list.Add(Value);
            _right?.AddTo(list);
        }
    }

    public void Add(T value)
    {
        if (_head is null)
        {
            _head = new Node(value);
        }
        else
        {
            _head.Insert(value);
        }
    }

    public T Min()
    {
        if (_head is null)
        {
            throw new InvalidOperationException("The tree is empty.");
        }

        return _head.Min().Value;
    }

    public T Max()
    {
        if (_head is null)
        {
            throw new InvalidOperationException("The tree is empty.");
        }

        return _head.Max().Value;
    }

    public bool Contains(T value)
    {
        return _head?.Find(value) is not null;
    }

    public bool Remove(T value)
    {
        return _head?.Remove(value, out _head) ?? false;
    }

    public List<T> ToList()
    {
        var list = new List<T>();
        _head?.AddTo(list);

        return list;
    }
}
