namespace Avl;


public class AvlTree<T> where T : IComparable<T>
{
    private Node? _head;

    private class Node
    {
        public T Value;
        private int _height;
        private Node? _left;
        private Node? _right;

        public Node(T value)
        {
            Value = value;
        }

        private void UpdateHeight()
        {
            var maxHeight = Math.Max(
                _left?._height ?? -1,
                _right?._height ?? -1
            );

            _height = maxHeight + 1;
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

            UpdateHeight();
        }

        public Node Min()
        {
            return _left is null ? this : _left.Min();
        }

        public Node Max()
        {
            return _right is null ? this : _right.Max();
        }

        public Node Find(T value)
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

        public void AddTo(ICollection<T> list)
        {
            _left?.AddTo(list);
            list.Add(Value);
            _right?.AddTo(list);
        }

        private static void Swap(Node a, Node b)
        {
            (a.Value, b.Value) = (b.Value, a.Value);
        }

        private void RotateRight()
        {
            if (_left is null)
            {
                throw new InvalidOperationException(
                    "Could not rotate to the right!"
                );
            }

            Swap(this, _left);
            var formerRight = _right;
            _right = _left;
            _left = _right._left;
            _right._left = _right._right;
            _right._right = formerRight;
            _right.UpdateHeight();
            UpdateHeight();
        }

        private void RotateLeft()
        {
            if (_right is null)
            {
                throw new InvalidOperationException(
                    "Could not rotate to the left!"
                );
            }

            Swap(this, _right);
            var formerLeft = _left;
            _left = _right;
            _right = _left._right;
            _left._right = _left._left;
            _left._left = formerLeft;
            _left.UpdateHeight();
            UpdateHeight();
        }

        private int GetOverLoad()
        {
            return (_right?._height ?? -1) - (_left?._height ?? -1);
        }

        private void Balance()
        {
            var overload = GetOverLoad();

            if (overload == -2)
            {
                if (_left?.GetOverLoad() == 1)
                {
                    _left.RotateLeft();
                }

                RotateRight();
            }
            else if (overload == 2)
            {
                if (_right?.GetOverLoad() == -1)
                {
                    _right.RotateRight();
                }

                RotateLeft();
            }
        }

        public bool Remove(T value, out Node? root)
        {
            bool hasRemoved;
            var comparison = value.CompareTo(Value);

            if (comparison < 0)
            {
                root = this;
                hasRemoved = _left?.Remove(value, out _left) ?? false;
            }
            else if (comparison > 0)
            {
                root = this;
                hasRemoved = _right?.Remove(value, out _right) ?? false;
            }
            else if (_left is null || _right is null)
            {
                root = _left ?? _right;
                hasRemoved = true;
            }
            else
            {
                var leftMax = _left.Max();
                _left.Remove(leftMax.Value, out _left);
                Value = leftMax.Value;
                root = this;
                hasRemoved = true;
            }

            root?.UpdateHeight();
            root?.Balance();
            return hasRemoved;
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
            throw new InvalidOperationException("The tree is empty");
        }
        return _head.Min().Value;
    }

    public T Max()
    {
        if (_head is null)
        {
            throw new InvalidOperationException("The tree is enpty");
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
