

using System;
using System.Collections.Generic;

namespace Assignment1Solution
{
    // Q1: A generic class is a class declared with one or more type parameters.
    // Generics allow reusable, type-safe code and avoid unnecessary object casts/boxing.

    // Q2: Container<T> stores values of one chosen type. Add inserts and Get retrieves by index.
    public class Container<T>
    {
        private readonly List<T> _items = new List<T>();

        public void Add(T item) => _items.Add(item);

        public T Get(int index) => _items[index];
    }

    // Q3: Multiple type parameters let one generic type work with more than one related type.
    public class Pair<TKey, TValue>
    {
        public TKey First { get; set; }
        public TValue Second { get; set; }

        public Pair(TKey first, TValue second)
        {
            First = first;
            Second = second;
        }
    }

    public static class GenericMethods
    {
        // Q4: A generic method declares its type parameter on the method itself.
        // ref allows the method to replace the caller's two values.
        public static void Swap<T>(ref T first, ref T second)
        {
            T temporary = first;
            first = second;
            second = temporary;
        }

        // Q5: The constraint provides CompareTo so values can be ordered.
        // Throws if the sequence has no elements.
        public static T FindMax<T>(IEnumerable<T> values) where T : IComparable<T>
        {
            if (values == null)
                throw new ArgumentNullException(nameof(values));

            using (IEnumerator<T> iterator = values.GetEnumerator())
            {
                if (!iterator.MoveNext())
                    throw new ArgumentException("The collection must contain at least one value.", nameof(values));

                T maximum = iterator.Current;
                while (iterator.MoveNext())
                {
                    if (iterator.Current.CompareTo(maximum) > 0)
                        maximum = iterator.Current;
                }

                return maximum;
            }
        }

        // Q13: default(T) returns T's default value: zero for numeric value types,
        // false for bool, and null for reference types. The default literal is shorthand.
        public static T CreateDefault<T>() => default(T);
    }

    // Q6: A generic interface describes repository operations for any entity type T.
    public interface IRepository<T>
    {
        void Add(T item);
        T Get(int id);
        List<T> GetAll();
    }

    // Q7: struct restricts T to non-nullable value types (for example int or DateTime).
    public class StructBox<T> where T : struct
    {
        public T Value { get; }
        public StructBox(T value) => Value = value;
    }

    // Q8: class restricts T to reference types.
    public class ReferenceRepository<T> where T : class
    {
        public T Item { get; }
        public ReferenceRepository(T item) => Item = item;
    }

    // Q9: new() requires a public parameterless constructor and allows new T().
    public class Factory<T> where T : new()
    {
        public T Create() => new T();
    }

    // Q10: An interface constraint guarantees that T implements the named interface.
    public interface IPrintable
    {
        void Print();
    }

    public class Printer<T> where T : IPrintable
    {
        public void PrintItem(T item) => item.Print();
    }

    // Q11: A base-class constraint requires T to inherit from the specified class.
    public class BaseEntity
    {
        public int Id { get; set; }
    }

    public class EntityRepository<T> where T : BaseEntity
    {
        public int GetId(T entity) => entity.Id;
    }

    // Q12: Multiple constraints are written in this order: base class, interfaces, new().
    public interface IAuditable
    {
        void Audit();
    }

    public class AuditableEntity : BaseEntity, IAuditable
    {
        public AuditableEntity() { }
        public void Audit() => Console.WriteLine("Entity audited");
    }

    public class AuditableFactory<T>
        where T : BaseEntity, IAuditable, new()
    {
        public T CreateAndAudit()
        {
            T entity = new T();
            entity.Audit();
            return entity;
        }
    }

    // Q14: An invalid index returns default(T), as requested.
    public class SafeList<T>
    {
        private readonly List<T> _items = new List<T>();

        public int Count => _items.Count;
        public void Add(T item) => _items.Add(item);

        public T Get(int index)
        {
            if (index < 0 || index >= _items.Count)
                return default(T);

            return _items[index];
        }
    }

    // Q15: Covariance (`out`) permits a producer of a more specific type to be used
    // as a producer of a less specific type. T can appear only in output positions.
    public interface IProducer<out T>
    {
        T Get();
    }

    public class Producer<T> : IProducer<T>
    {
        private readonly T _value;
        public Producer(T value) => _value = value;
        public T Get() => _value;
    }

    // Q16: Contravariance (`in`) permits a consumer of a general type to be used
    // as a consumer of a more specific type. T can appear only in input positions.
    public interface IProcessor<in T>
    {
        void Process(T item);
    }

    public class Animal
    {
        public string Name { get; set; }
        public Animal(string name) => Name = name;
    }

    public class Dog : Animal
    {
        public Dog(string name) : base(name) { }
    }

    public class AnimalProcessor : IProcessor<Animal>
    {
        public void Process(Animal item) => Console.WriteLine("Processing animal: " + item.Name);
    }

    // Q17: Covariance converts IProducer<Derived> to IProducer<Base> (producer output).
    // Contravariance converts IProcessor<Base> to IProcessor<Derived> (consumer input).

    // Q18: A static field in a generic type belongs to each closed constructed type.
    // Counter<int>.Count and Counter<string>.Count are separate fields.
    public class Counter<T>
    {
        public static int Count;
    }

    // Q19: A generic class can inherit from another generic class using the same T,
    // or a concrete derived class can choose a specific type argument.
    public class GenericBase<T>
    {
        public T Value { get; }
        public GenericBase(T value) => Value = value;
        public void Show() => Console.WriteLine("Base Value: " + Value);
    }

    public class GenericDerived<T> : GenericBase<T>
    {
        public GenericDerived(T value) : base(value) { }
        public void ShowDerived() => Console.WriteLine("Derived Value: " + Value);
    }

    public class IntEntity : BaseEntity
    {
        public IntEntity() { }
    }

    // Q20: Cache<TKey,TValue> supports Add, Get, Remove, Contains and per-entry expiration.
    // Expired entries are removed lazily when they are read or queried.
    public class Cache<TKey, TValue> where TKey : notnull
    {
        private sealed class CacheEntry
        {
            public TValue Value { get; }
            public DateTime ExpiresAtUtc { get; }

            public CacheEntry(TValue value, DateTime expiresAtUtc)
            {
                Value = value;
                ExpiresAtUtc = expiresAtUtc;
            }
        }

        private readonly Dictionary<TKey, CacheEntry> _entries = new Dictionary<TKey, CacheEntry>();

        public void Add(TKey key, TValue value, TimeSpan lifetime)
        {
            if (lifetime <= TimeSpan.Zero)
                throw new ArgumentOutOfRangeException(nameof(lifetime), "Lifetime must be greater than zero.");

            _entries[key] = new CacheEntry(value, DateTime.UtcNow.Add(lifetime));
        }

        public TValue Get(TKey key)
        {
            if (!TryGet(key, out TValue value))
                throw new KeyNotFoundException("The key is missing or its cache entry has expired.");

            return value;
        }

        public bool TryGet(TKey key, out TValue value)
        {
            if (_entries.TryGetValue(key, out CacheEntry entry))
            {
                if (entry.ExpiresAtUtc > DateTime.UtcNow)
                {
                    value = entry.Value;
                    return true;
                }

                _entries.Remove(key);
            }

            value = default(TValue);
            return false;
        }

        public bool Remove(TKey key) => _entries.Remove(key);

        public bool Contains(TKey key) => TryGet(key, out _);
    }

    public class Document : IPrintable
    {
        public void Print() => Console.WriteLine("Printing document");
    }

    internal static class Program
    {
        private static void Main()
        {
            // Q2: Generic class use.
            var container = new Container<string>();
            container.Add("Generics");
            Console.WriteLine("Container: " + container.Get(0));

            // Q3: Pair<T,U> use, matching the lecture's two-type-parameter example.
            var pair = new Pair<string, int>("Age", 25);
            Console.WriteLine(pair.First + " = " + pair.Second);

            // Q4: Swap<T> use.
            int left = 10, right = 20;
            GenericMethods.Swap(ref left, ref right);
            Console.WriteLine("Swapped: " + left + ", " + right);

            // Q5: FindMax<T> use.
            Console.WriteLine("Maximum: " + GenericMethods.FindMax(new[] { 4, 9, 2, 7 }));

            // Q7-Q12: Examples that satisfy the constraints.
            var structBox = new StructBox<int>(10);
            var referenceRepository = new ReferenceRepository<string>("Hello");
            var documentFactory = new Factory<Document>();
            new Printer<Document>().PrintItem(documentFactory.Create());
            var auditableFactory = new AuditableFactory<AuditableEntity>();
            auditableFactory.CreateAndAudit();
            Console.WriteLine("Constraint examples: " + structBox.Value + ", " + referenceRepository.Item);

            // Q13-Q14: Default values and SafeList<T>.
            Console.WriteLine("Default int: " + GenericMethods.CreateDefault<int>());
            var safeList = new SafeList<string>();
            safeList.Add("first");
            Console.WriteLine("SafeList valid: " + safeList.Get(0));
            Console.WriteLine("SafeList invalid is null: " + (safeList.Get(5) == null));

            // Q15-Q17: Covariance and contravariance, matching the lecture's producer/processor pattern.
            IProducer<Dog> dogProducer = new Producer<Dog>(new Dog("Buddy"));
            IProducer<Animal> animalProducer = dogProducer;
            Console.WriteLine("Covariant producer: " + animalProducer.Get().Name);

            IProcessor<Animal> animalProcessor = new AnimalProcessor();
            IProcessor<Dog> dogProcessor = animalProcessor;
            dogProcessor.Process(new Dog("Rex"));

            // Q18: Static data is separate for each closed generic type.
            Counter<int>.Count++;
            Counter<string>.Count += 2;
            Console.WriteLine("Counters: int=" + Counter<int>.Count + ", string=" + Counter<string>.Count);

            // Q19: Generic inheritance, following Base<T> / Derived<T> from the lecture.
            var derived = new GenericDerived<int>(10);
            derived.Show();
            derived.ShowDerived();

            // Q20: Cache demonstration. The entry stays available until its lifetime elapses.
            var cache = new Cache<string, string>();
            cache.Add("course", "Advanced C#", TimeSpan.FromMinutes(5));
            Console.WriteLine("Cache contains course: " + cache.Contains("course"));
            Console.WriteLine("Cache value: " + cache.Get("course"));
            cache.Remove("course");
            Console.WriteLine("Cache contains course after removal: " + cache.Contains("course"));
        }
    }
}
