using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Text.RegularExpressions;
namespace MyArrayTask9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MyArrayList<string> tags = new MyArrayList<string>();
            string[] lines = File.ReadAllLines("input.txt");
            Regex regex = new Regex(@"</?[A-Za-z][A-Za-z0-9]*>");
            foreach (string line in lines)
            {
                MatchCollection matches = regex.Matches(line);
                foreach (Match m in matches)
                {
                    tags.Add(m.Value);
                }
            }
            RemoveDuplicates(tags);
            Console.WriteLine("Найденные уникальные теги");
            for (int i = 0; i < tags.Size(); i++)
            {
                Console.Write(tags.Get(i) + " ");
            }
        }

        public static string NormalizeTag(string tag)
        {
            if (tag == null) return "";
            string norm=tag.ToLower();
            norm = norm.Replace("/", "");
            return norm;
        }

        public static void RemoveDuplicates(MyArrayList<string> tags)
        {
            for (int i = 0; i < tags.Size(); i++)
            {
                string tag1 = NormalizeTag(tags.Get(i));
                for (int j = i + 1; j < tags.Size(); j++)
                {
                    string tag2 = NormalizeTag(tags.Get(j));
                    if (tag1 == tag2)
                    {
                        tags.Remove(tags.Get(i));
                        j--; //Корректировка индекса после удаления
                    }
                }
            }
        }
    }

    public class MyArrayList<T>
    {
        private T[] elementsData;
        private int size;
        //1
        public MyArrayList()
        {
            elementsData = new T[10];
            size = 0;
        }
        //2
        public MyArrayList(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));
            elementsData = new T[a.Length];
            for (int i = 0; i < a.Length; i++)
            {

                elementsData[i] = a[i];
            }
            size = a.Length;
        }
        //3
        public MyArrayList(int capacity)
        {

            if (capacity < 0) throw
             new ArgumentOutOfRangeException(nameof(capacity));
            elementsData = new T[capacity];
            size = 0;
        }
        //Вспомогательный метод для увелечения ёмкости массива
        private void EnsureCapacity(int minCapacity)
        {
            if (minCapacity > elementsData.Length)
            {
                int newCapacity = (int)(elementsData.Length * 1.5) + 1;
                if (newCapacity < minCapacity)
                    newCapacity = minCapacity;
                T[] newArray = new T[newCapacity];
                for (int i = 0; i < size; i++)
                    newArray[i] = elementsData[i]; //Array.Copy(elementsData, newArray, size);
                elementsData = newArray;
            }
        }
        //4
        public void Add(T e)
        {

            EnsureCapacity(size + 1);
            elementsData[size++] = e;
        }
        //5
        public void AddAll(T[] a)
        {
            if (a == null) return;
            EnsureCapacity(size + a.Length);
            for (int i = 0; i < a.Length; i++)
            {
                elementsData[size] = a[i];
                size++;
            }
        }
        //6
        public void Clear()
        {
            elementsData = new T[10];
            size = 0;
        }
        //7
        public bool Contains(object o)
        {
            int ind = -1;
            for (int i = 0; i < size; i++)
            {
                if (o == null && elementsData[i] == null)
                {
                    ind = i;
                }
                if (o != null && o.Equals(elementsData[i]))
                {

                    ind = i;
                }
            }
            if (ind != -1)
            {
                return true;
            }
            else { return false; }
        }
        //8
        public bool ContainsAll(T[] a)
        {
            if (a == null) return false;
            for (int i = 0; i < a.Length; i++)
            {
                if (!Contains(a[i]))
                    return false;

            }
            return true;
        }
        //9
        public bool IsEmpty()
        {
            return size == 0;
        }
        //10
        public bool Remove(object o)
        {
          
            for (int i = 0; i < size; i++)
            {
                if ((o == null && elementsData[i] == null) ||
               (o != null && o.Equals(elementsData[i])))
                {
                    for (int j = i; j < size - 1; j++)
                    {
                        elementsData[j]=elementsData[j+1];
                    }
                    elementsData[size - 1] = default(T);
                    size--;
                    return true;
                }
            }
            return false;
        }
        //11
        public void RemoveAll(T[] a)
        {
            if (a == null) return;
            for (int i = 0; i < a.Length; i++)
                Remove(a[i]);
        }
        //12
        public void RetainAll(T[] a)
        {
            if (a == null) return;
            T[] keep= new T[a.Length];
            int i = 0;
            while (i < size)
            {
                if (!keep.Contains(elementsData[i]))
                    Remove(a[i]);
                else i++;
            }
        }
        //13
        public int Size()
        { return size; }
        //14
        public object[] ToArray()
        {
        object[] result = new object[size];
            for (int i = 0; i < size; i++)
                result[i] = elementsData[i];
            return result;
        }
        //15
        public T[] ToArray(T[] a)
        {
            if (a == null || a.Length < size)
                a = new T[size];

            for (int i = 0; i < size; i++)
                a[i] = elementsData[i];

            return a;
        }
        //16
        public void Add(int index, T e)
        {
            if (index < 0 || index > size)
                throw new ArgumentOutOfRangeException(nameof(index));

            EnsureCapacity(size + 1);
            for (int i = size-1; i >= index; i--)
                elementsData[i+1] = elementsData[i];

            elementsData[index] = e;
            size++;
    }
        //17

        public void AddAll(int index, T[] a)
        {
            if (index < 0 || index > size)
                throw new ArgumentOutOfRangeException(nameof(index));
            if (a == null) return;

            EnsureCapacity(size + a.Length);

            // сдвигаем элементы вправо
            for (int i = size - 1; i >= index; i--)
                elementsData[i + a.Length] = elementsData[i];

            // вставляем новые элементы
            for (int i = 0; i < a.Length; i++)
                elementsData[index + i] = a[i];

            size += a.Length;
        }
        //18
        public T Get(int index)
        {
            if (index < 0 || index >= size)
                throw new ArgumentOutOfRangeException(nameof(index));
            return elementsData[index];
        }
        //19
        public int IndexOf(object o)
        {
            for (int i = 0; i < size; i++)
            {
                if (o == null && elementsData[i] == null)
                    return i;
                if (o != null && o.Equals(elementsData[i]))
                    return i;
            }
            return -1;
        }
        //20
        public int LastIndexOf(object o)
        {
            for (int i = size - 1; i >= 0; i--)
            {
                if (o == null && elementsData[i] == null)
                    return i;
                if (o != null && o.Equals(elementsData[i]))
                    return i;
            }
            return -1;
        }
        //21
        public T Remove(int index)
        {
            if (index < 0 || index >= size)
                throw new ArgumentOutOfRangeException("index");

            T removedElement = elementsData[index];

            
            for (int i = index; i < size - 1; i++)
            {
                elementsData[i] = elementsData[i + 1];
            }

           
            elementsData[size - 1] = default(T);
            size--;

            return removedElement;
        }
        //22
        public void Set(int index, T e)
        {
            if (index < 0 || index >= size)
                throw new ArgumentOutOfRangeException(nameof(index));

            elementsData[index] = e;
        }
        //23
        public T[] SubList(int fromIndex, int toIndex)
        {
            if (fromIndex < 0 || toIndex > size || fromIndex > toIndex)
                throw new ArgumentOutOfRangeException("Некорректные границы диапазона");

            int newLength = toIndex - fromIndex;
            T[] newArray = new T[newLength];

            for (int i = 0; i < newLength; i++)
            {
                newArray[i] = elementsData[fromIndex + i];
            }

            return newArray;
        }

    }
}
