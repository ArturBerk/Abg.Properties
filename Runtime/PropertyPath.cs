using System;
using System.Text;

namespace Abg.Properties
{
    internal readonly struct ArraySlice<T>
    {
        private readonly T[] array;
        private readonly int start;
        private readonly int length;

        public int Length => length;
        public ref T this[int index] => ref array[index + start];

        public ArraySlice(T[] array, int start, int length)
        {
            this.array = array;
            this.start = start;
            this.length = length;
        }

        public ArraySlice(T[] array) : this()
        {
            this.array = array;
            start = 0;
            length = array.Length;
        }

        public ArraySlice<T> Slice(int sliceStart, int sliceLength)
        {
            if (sliceStart < 0 || start + sliceStart + sliceLength > array.Length) throw new IndexOutOfRangeException();
            return new ArraySlice<T>(array, start + sliceStart, sliceLength);
        }
    }

    public readonly struct PropertyPath
    {
        private readonly Element singleElement;
        private readonly ArraySlice<Element> elements;
        private readonly bool isSingleElement;

        public int Length => isSingleElement ? 1 : elements.Length;

        public Element this[int index]
        {
            get
            {
                if (!isSingleElement) return elements[index];
                if (index != 0) throw new IndexOutOfRangeException();
                return singleElement;
            }
        }

        public PropertyPath(Element element)
        {
            this.singleElement = element;
            elements = default;
            isSingleElement = true;
        }

        public PropertyPath(params Element[] elements)
        {
            if (elements == null || elements.Length == 0)
            {
                this.elements = new ArraySlice<Element>(Array.Empty<Element>());
                singleElement = default;
                isSingleElement = false;
            }
            else if (elements.Length == 1)
            {
                singleElement = elements[0];
                this.elements = default;
                isSingleElement = true;
            }
            else
            {
                this.elements = new ArraySlice<Element>(elements);
                singleElement = default;
                isSingleElement = false;
            }
        }

        public PropertyPath(params string[] propertyNames)
        {
            if (propertyNames == null || propertyNames.Length == 0)
            {
                elements = new ArraySlice<Element>(Array.Empty<Element>());
                singleElement = default;
                isSingleElement = false;
            }
            else if (propertyNames.Length == 1)
            {
                singleElement = new Element(propertyNames[0]);
                elements = default;
                isSingleElement = true;
            }
            else
            {
                var elements = new Element[propertyNames.Length];
                for (int i = 0; i < elements.Length; i++)
                {
                    elements[i] = new Element(propertyNames[i]);
                }

                this.elements = new ArraySlice<Element>(elements);
                singleElement = default;
                isSingleElement = false;
            }
        }

        private PropertyPath(ArraySlice<Element> elements)
        {
            isSingleElement = false;
            singleElement = default;
            this.elements = elements;
        }

        public PropertyPath SubPath(int start, int length)
        {
            if (isSingleElement && (start > 0 || length != 1)) throw new IndexOutOfRangeException();
            if (isSingleElement) return this;
            return new PropertyPath(elements.Slice(start, length));
        }

        public override string ToString()
        {
            if (isSingleElement) return singleElement.ToString();
            switch (elements.Length)
            {
                case 0: return string.Empty;
                case 1: return elements[0].ToString();
                case 2: return string.Concat(elements[0].ToString(), ".", elements[1].ToString());
            }

            var sb = new StringBuilder(elements.Length * 10);
            for (int i = 0; i < elements.Length; i++)
            {
                if (i > 0) sb.Append('.');
                sb.Append(elements[i].ToString());
            }

            return sb.ToString();
        }

        public static implicit operator PropertyPath(int index)
        {
            return new PropertyPath(new Element(index));
        }

        public static implicit operator PropertyPath(string propertyName)
        {
            return new PropertyPath(new Element(propertyName));
        }

        public enum ElementType
        {
            Property,
            Index
        }

        public readonly struct Element
        {
            public readonly ElementType Type;
            public readonly string Name;
            public readonly int Index;

            public Element(string name)
            {
                Type = ElementType.Property;
                Name = name;
                Index = -1;
            }

            public Element(int index)
            {
                Type = ElementType.Index;
                Index = index;
                Name = null;
            }

            public override string ToString()
            {
                switch (Type)
                {
                    case ElementType.Property:
                        return Name;
                    case ElementType.Index:
                        return $"Indexer[{Index}]";
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
        }

        public PropertyPath Combine(PropertyPath path)
        {
            var elements = new Element[this.Length + path.Length];
            for (int i = 0; i < Length; i++)
            {
                elements[i] = this[i];
            }

            for (int i = 0; i < path.Length; i++)
            {
                elements[i + Length] = path[i];
            }

            return new PropertyPath(elements);
        }
    }
}