using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using NUnit;
using NUnit.Framework;

namespace PokemonDB
{

    [TestFixture]
    class Tests
    {
        public static string[] lines = new[] {
            "header that must be ignored",
            "3,Cxx,T3,,5,50,500,5000,50000,500000,5000000,2,False",
            "1,Axx,T1,T2,1,10,100,1000,10000,100000,1000000,1,False",
            "2,Bxx,T1,T3,3,30,300,3000,30000,300000,3000000,1,True",
            "3,D,T1,,2,20,200,2000,20000,200000,2000000,1,True",
            "4,F,T4,T5,4,40,400,4000,40000,400000,4000000,2,True",
            "5,E,T5,,6,60,600,6000,60000,600000,6000000,2,False"
        };

        public static PokemonManager manager = new PokemonManager(lines);

        public static Table table = new Table(manager);

        [Test]
        public void SortByName()
        {
            manager.UpdateItems(table);
            manager.Sorter.Clear();
            manager.Sorter.Add(new SortBy { Prop = SortingProp.Name, Ascending = true });
            manager.SortItems(table);
            var lafter = manager.FilteredList;
            var names = new[] { "Axx", "Bxx", "Cxx", "D", "E", "F" };
            for (int i = 0; i < 6; i++)
            {
                Assert.That(manager.FilteredList[i].Name == names[i]);
            }
        }

        [Test]
        public void SortByType()
        {
            manager.UpdateItems(table);
            manager.Sorter.Clear();
            manager.Sorter.Add(new SortBy { Prop = SortingProp.Type, Ascending = true });
            manager.SortItems(table);
            var names = new[] { "T1", "T3", "T5", "T1T2", "T1T3", "T4T5" };
            for (int i = 0; i < 6; i++)
            {
                Assert.That((manager.FilteredList[i].Type1 + manager.FilteredList[i].Type2) == names[i]);
            }
        }

        [Test]
        public void SortByManyCriteriaWithDescending()
        {
            manager.UpdateItems(table);
            manager.Sorter.Clear();
            manager.Sorter.Add(new SortBy { Prop = SortingProp.Generation, Ascending = false });
            manager.Sorter.Add(new SortBy { Prop = SortingProp.Total, Ascending = true });
            manager.SortItems(table);
            var gens = new[] { 2, 2, 2, 1, 1, 1 };
            var totals = new[] { 4, 5, 6, 1, 2, 3 };
            for (int i = 0; i < 6; i++)
            {
                Assert.That(manager.FilteredList[i].Generation == gens[i]);
                Assert.That(manager.FilteredList[i].Total == totals[i]);
            }
        }

        [Test]
        public void FilterByNumberMinAndMinMax()
        {
            manager.Sorter.Clear();
            manager.Total.Update(IntFilterType.Min, 3);
            manager.UpdateItems(table);
            var values = new[] { 5, 3, 4, 6 };
            var values2 = new[] { 5, 3, 4 };
            for (int i = 0; i < 4; i++)
            {
                Assert.That(manager.FilteredList[i].Total == values[i]);
            }
            manager.Total.Update(IntFilterType.MinMax, 3, 5);
            for (int i = 0; i < 3; i++)
            {
                Assert.That(manager.FilteredList[i].Total == values2[i]);
            }
            manager.Total.Update(IntFilterType.Disabled);
        }

        [Test]
        public void FilterByName()
        {
            manager.Sorter.Clear();
            manager.Search = "xx";
            manager.UpdateItems(table);
            var names = new[] { "Cxx", "Axx", "Bxx" };
            for (int i = 0; i < manager.FilteredList.Count(); i++)
            {
                Assert.That(manager.FilteredList[i].Name == names[i]);
            }
            manager.Search = "";
        }

        [Test]
        public void FilterByType()
        {
            manager.Sorter.Clear();
            manager.Type.Add("T1");
            manager.Type.Add("T3");
            manager.UpdateItems(table);
            var types = new[] { "T3", "T1T2", "T1T3", "T1" };
            for (int i = 0; i < 4; i++)
            {
                Assert.That(manager.FilteredList[i].Type1 + manager.FilteredList[i].Type2 == types[i]);
            }
            manager.Type.Disable();
        }

        [Test]
        public void FilterByLegendary()
        {
            manager.Sorter.Clear();
            manager.Legendary = LegendaryFilter.Legendary;
            manager.UpdateItems(table);
            Assert.That(manager.FilteredList.Count() == 3);
            Assert.That(manager.FilteredList.All(p => p.IsLegendary));
            manager.Legendary = LegendaryFilter.NotLegendary;
            manager.UpdateItems(table);
            Assert.That(manager.FilteredList.Count() == 3);
            Assert.That(manager.FilteredList.All(p => !p.IsLegendary));
            manager.Legendary = LegendaryFilter.Disabled;
        }

        [Test]
        public void MultipleFilters()
        {
            manager.Sorter.Clear();
            manager.Search = "xx";
            manager.Generation.Update(IntFilterType.Min, 2);
            manager.UpdateItems(table);
            Assert.That(manager.FilteredList.Count() == 1);
            Assert.That(manager.FilteredList[0].Name == "Cxx");
            manager.Generation.Update(IntFilterType.Disabled);
            manager.Search = "";
        }

        [Test]
        public void Stats()
        {
            var stats = manager.Stats;
            var expected = String.Format("Всего: {0}, Легендарных: {1}, Нелегендарых: {2}\n", 6, 3, 3)
                    + String.Format("Поколения: {0}, Типов: {1}\n", "1 2", 5)
                    + String.Format("HP от {0} до {1}, Атака от {2} до {3}, Защита от {4} до {5}\n", 10, 60, 100, 600, 1000, 6000)
                    + String.Format("СпАтака от {0} до {1}, СпЗащита от {2} до {3}\n", 10000, 60000, 100000, 600000)
                    + String.Format("Скорость от {0} до {1}", 1000000, 6000000);
            Assert.That(stats == expected);
        }
    }
}
