using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace PokemonDB
{
    /// <summary>
    /// Состояния фильтра на легендарность
    /// </summary>
    enum LegendaryFilter
    {
        Legendary,
        NotLegendary,
        Disabled
    }

    /// <summary>
    /// Фильтр для числовых свойств
    /// </summary>
    class IntFilter
    {
        private int min;
        private int max;
        private IntFilterType type = IntFilterType.Disabled;

        public bool Enabled {
            get
            {
                return type != IntFilterType.Disabled;
            }
        }

        public void Update(IntFilterType type, int min = 0, int max = 0)
        {
            this.type = type;
            this.min = min;
            this.max = max;
        }

        public bool Test(int prop)
        {
            switch (type)
            {
                case IntFilterType.Min: return prop >= min;
                case IntFilterType.MinMax: return prop >= min && prop <= max;
                default: return true;
            }
        }

        public override string ToString()
        {
            switch (type)
            {
                case IntFilterType.Min: return String.Format("от {0}", min);
                case IntFilterType.MinMax: return String.Format("от {0} до {1}", min, max);
                default: return "фильтр откл.";
            }
        }
    }

    /// <summary>
    /// Состояния фильтра для числовых свойств
    /// </summary>
    enum IntFilterType
    {
        Disabled,
        Min,
        MinMax
    }

    /// <summary>
    /// Фильтр на типы
    /// </summary>
    class TypeFilter
    {
        private readonly HashSet<string> allowed = new HashSet<string>();
        private readonly string[] allTypes;

        public TypeFilter(string[] allTypes)
        {
            this.allTypes = allTypes;
        }

        public void Add(string item) {
            if (allTypes.Contains(item))
            {
                allowed.Add(item);
            }
        }

        public void Remove(string item)
        {
            allowed.Remove(item);
        }

        public bool Enabled
        {
            get
            {
                return allowed.Count > 0;
            }
        }

        public void Disable() { allowed.Clear(); }

        public bool Test(Pokemon p)
        {
            if (Enabled) {
                return allowed.Contains(p.Type1) || allowed.Contains(p.Type2);
            } else { return true; }
        }

        public void PrintAsList()
        {
            for (var i = 0; i < allTypes.Length; i++)
            {
                Console.WriteLine("{0} {1,2}. {2}", allowed.Contains(allTypes[i]) ? ">" : " ", i + 1, allTypes[i]);
            }
        }
    }
}
