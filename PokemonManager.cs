using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace PokemonDB {
    /// <summary>
    /// Свойства, по которым можно применить сортировку. Они отличаются от свойств экземпляров Pokemon, тк Type1 и Type2 объединены.
    /// </summary>
    enum SortingProp
    {
        Number,
        Name,
        Type,
        Total, 
        HP,
        Attack,
        Defense,
        SpAttack,
        SpDefense,
        Speed,
        Generation,
        IsLegendary
    }

    /// <summary>
    /// Критерий сортировки
    /// </summary>
    class SortBy : IComparer<Pokemon>
    {
        public SortingProp Prop { get; set; }
        public bool Ascending { get; set; }

        public int Compare(Pokemon x, Pokemon y)
        {
            int result;
            switch (Prop)
            {
                case SortingProp.Number: result = x.Number.CompareTo(y.Number); break;
                case SortingProp.Name: result = x.Name.CompareTo(y.Name); break;
                case SortingProp.Type:
                    var lenComparation = (Math.Sign(x.Type1.Length) + Math.Sign(x.Type2.Length))
                        .CompareTo(Math.Sign(y.Type1.Length) + Math.Sign(y.Type2.Length));

                    result = lenComparation == 0 ? (x.Type1 + x.Type2).CompareTo(y.Type1 + y.Type2) : lenComparation;
                    break;
                case SortingProp.Total: result = x.Total.CompareTo(y.Total); break;
                case SortingProp.HP: result = x.HP.CompareTo(y.HP); break;
                case SortingProp.Attack: result = x.Attack.CompareTo(y.Attack); break;
                case SortingProp.Defense: result = x.Defense.CompareTo(y.Defense); break;
                case SortingProp.SpAttack: result = x.SpAttack.CompareTo(y.SpAttack); break;
                case SortingProp.SpDefense: result = x.SpDefense.CompareTo(y.SpDefense); break;
                case SortingProp.Speed: result = x.Speed.CompareTo(y.Speed); break;
                case SortingProp.Generation: result = x.Generation.CompareTo(y.Generation); break;
                default: result = x.IsLegendary.CompareTo(y.IsLegendary); break;
            }
            return Ascending ? result : -result;
        }

        public void PrintMarker()
        {
            Console.ForegroundColor = Ascending ? ConsoleColor.Green : ConsoleColor.Red;
            Console.Write(Ascending ? "^" : "v");
            Console.ResetColor();
        }
    }

    /// <summary>
    /// Хранит несколько критериев сортировки, через метод Compare сравнивает 2-х покемонов по этим критериям
    /// </summary>
    class Sorter : IComparer<Pokemon>
    {
        private readonly Dictionary<SortingProp, string> propStrings = new Dictionary<SortingProp, string> {
            { SortingProp.Number, "Номер"},
            { SortingProp.Name, "Имя"},
            { SortingProp.Type, "Тип1->2"},
            { SortingProp.Total, "Всего"},
            { SortingProp.HP, "HP"},
            { SortingProp.Attack, "Атака"},
            { SortingProp.Defense, "Защита"},
            { SortingProp.SpAttack, "СпАтака"},
            { SortingProp.SpDefense, "СпЗащита"},
            { SortingProp.Speed, "Скорость"},
            { SortingProp.Generation, "Поколение"},
            { SortingProp.IsLegendary, "Легендарный"}

        };
        private readonly List<SortBy> list = new List<SortBy>()
        {
            new SortBy {Prop = SortingProp.Number, Ascending = true}
        };

        public ReadOnlyCollection<SortBy> List
        {
            get {
                return list.AsReadOnly();
            }
        }
        public void Add(SortBy item)
        {
            for (int i = 0; i < list.Count(); i++)
            {
                if (list[i].Prop == item.Prop) return;
            }

            list.Add(item);
        }

        public void Clear() { list.Clear(); }

        public int Compare(Pokemon x, Pokemon y)
        {
            foreach(var sortBy in list)
            {
                var result = sortBy.Compare(x, y);
                if (result != 0) return result;
            }
            return 0;
        }

        public void Print()
        {
            if (list.Count() > 0)
            {
                foreach (var item in list)
                {
                    Console.Write(propStrings[item.Prop]);
                    item.PrintMarker();
                    Console.Write(" ");
                }
                Console.WriteLine();
            }
            else
                Console.WriteLine("Сортировка не используется");
        }
    }
    
    /// <summary>
    /// Хранит всю коллекцию покемонов и информацию о фильтрах, применяет к коллекции фильтры и сортировку,
    /// вызывает обновление таблицы с обновлённой коллекцией
    /// </summary>
    class PokemonManager
    {
        private readonly List<Pokemon> list = new List<Pokemon>(); // Все покемоны
        public readonly List<Pokemon> FilteredList = new List<Pokemon>(); // Отфильтрованные о отсортированные

        // ------- Фильтры
        public readonly Sorter Sorter = new Sorter();
        public readonly string[] Types;
        public readonly IntFilter Number = new IntFilter();
        public readonly IntFilter Total = new IntFilter();
        public readonly IntFilter HP = new IntFilter();
        public readonly IntFilter Attack = new IntFilter();
        public readonly IntFilter Defense = new IntFilter();
        public readonly IntFilter SpAttack = new IntFilter();
        public readonly IntFilter SpDefense = new IntFilter();
        public readonly IntFilter Speed = new IntFilter();
        public readonly IntFilter Generation = new IntFilter();
        public LegendaryFilter Legendary = LegendaryFilter.Disabled;
        public TypeFilter Type;
        public string Search { get; set; } = ""; // Поиск по имени. Если пустая строка, то отключён

        public string Stats = ""; // Строка со статистикой по выборке. Обновляется при изменении фильтров

        public PokemonManager(string[] csvLines)
        {
            var hs = new HashSet<string>();
            for (var i = 1; i < csvLines.Length; i++)
            {
                var pokemon = new Pokemon(csvLines[i]);

                if (pokemon.Type1 != "")
                    hs.Add(pokemon.Type1);

                if (pokemon.Type2 != "")
                    hs.Add(pokemon.Type2);

                list.Add(pokemon);
            }
            Types = hs.ToArray();
            Type = new TypeFilter(Types);
        }

        /// <summary>
        /// Применяет фильтры, обновляет статистику и запусккает сортировку
        /// </summary>
        /// <param name="table"></param>
        public void UpdateItems(Table table)
        {
            FilteredList.Clear();

            var minHP = int.MaxValue;
            var maxHP = int.MinValue;
            var minAttack = int.MaxValue;
            var maxAttack = int.MinValue;
            var minDefense = int.MaxValue;
            var maxDefense = int.MinValue;
            var minSpAttack = int.MaxValue;
            var maxSpAttack = int.MinValue;
            var minSpDefense = int.MaxValue;
            var maxSpDefense = int.MinValue;
            var minSpeed = int.MaxValue;
            var maxSpeed = int.MinValue;
            var generations = new HashSet<int>();
            var types = new HashSet<string>();
            var legendaryCount = 0;

            foreach (var pokemon in list)
            {
                if (
                    Number.Test(pokemon.Number)
                    && Total.Test(pokemon.Total)
                    && HP.Test(pokemon.HP)
                    && Attack.Test(pokemon.Attack)
                    && Defense.Test(pokemon.Defense)
                    && SpAttack.Test(pokemon.SpAttack)
                    && SpDefense.Test(pokemon.SpDefense)
                    && Speed.Test(pokemon.Speed)
                    && Generation.Test(pokemon.Generation)
                    && (
                        Legendary == LegendaryFilter.Legendary && pokemon.IsLegendary
                        || Legendary == LegendaryFilter.NotLegendary && !pokemon.IsLegendary
                        || Legendary == LegendaryFilter.Disabled
                    )
                    && Type.Test(pokemon)
                    && pokemon.Name.Contains(Search)
                )
                {
                    FilteredList.Add(pokemon);
                    minHP = Math.Min(minHP, pokemon.HP);
                    maxHP = Math.Max(maxHP, pokemon.HP);
                    minAttack = Math.Min(minAttack, pokemon.Attack);
                    maxAttack = Math.Max(maxAttack, pokemon.Attack);
                    minDefense = Math.Min(minDefense, pokemon.Defense);
                    maxDefense = Math.Max(maxDefense, pokemon.Defense);
                    minSpAttack = Math.Min(minSpAttack, pokemon.SpAttack);
                    maxSpAttack = Math.Max(maxSpAttack, pokemon.SpAttack);
                    minSpDefense = Math.Min(minSpDefense, pokemon.SpDefense);
                    maxSpDefense = Math.Max(maxSpDefense, pokemon.SpDefense);
                    minSpeed = Math.Min(minSpeed, pokemon.Speed);
                    maxSpeed = Math.Max(maxSpeed, pokemon.Speed);
                    generations.Add(pokemon.Generation);

                    if (pokemon.Type1 != "")
                        types.Add(pokemon.Type1);

                    if (pokemon.Type2 != "")
                        types.Add(pokemon.Type2);

                    if (pokemon.IsLegendary) legendaryCount++;
                }
            }
            SortItems(table);

            var generationsSorted = new List<int>(generations);
            generationsSorted.Sort();

            if (FilteredList.Count() == 0)
            {
                Stats = "Всего: 0";
            } else
            {
                Stats = String.Format("Всего: {0}, Легендарных: {1}, Нелегендарых: {2}\n", FilteredList.Count(), legendaryCount, FilteredList.Count() - legendaryCount)
                    + String.Format("Поколения: {0}, Типов: {1}\n", String.Join(" ", generationsSorted), types.Count())
                    + String.Format("HP от {0} до {1}, Атака от {2} до {3}, Защита от {4} до {5}\n", minHP, maxHP, minAttack, maxAttack, minDefense, maxDefense)
                    + String.Format("СпАтака от {0} до {1}, СпЗащита от {2} до {3}\n", minSpAttack, maxSpAttack, minSpDefense, maxSpDefense)
                    + String.Format("Скорость от {0} до {1}", minSpeed, maxSpeed);
            }
        }

        /// <summary>
        /// Сортирует отильтрованную коллекцию и вызывает обновление таблицы с этой коллекцией
        /// </summary>
        public void SortItems(Table table)
        {
            FilteredList.Sort(Sorter);
            table.Update(FilteredList);
        }
    }
}
