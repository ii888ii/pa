using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace PokemonDB
{
    /// <summary>
    /// Вывод заголовочной ячейки определённой ширины в консоль
    /// Вывод данных о покемоне через PrintPokemonData
    /// Вывод разделителей справа от всех ячеек (кроме последнего столбца)
    /// </summary>
    class Cell
    {
        public readonly string Text;
        public readonly int Len;

        public readonly bool AlignLeft;

        public readonly SortingProp Prop;

        private Sorter sorter;

        private readonly ConsoleColor color;

        private readonly string separator;
        private readonly string separatorAfterMarker;

        public Cell(string t, int l, PokemonManager manager, SortingProp p, bool filtered, bool alignLeft = false, bool last = false) {
            if (t == null || l < 0) throw new ArgumentException("Text can't be null; l must be >= 0");
            Text = t;
            Len = l;
            sorter = manager.Sorter;
            Prop = p;
            AlignLeft = alignLeft;
            color = filtered ? ConsoleColor.Blue : ConsoleColor.Cyan;
            separator = last ? " " : " | ";
            separatorAfterMarker = last ? " " : "| ";
        }

        public void PrintHeader()
        {
            Console.ForegroundColor = color;
            Console.Write(Text.PadRight(Len));
            var inSorter = false;
            foreach (var sortBy in sorter.List)
            {
                if (sortBy.Prop == Prop)
                {
                    sortBy.PrintMarker();
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.Write(separatorAfterMarker);
                    inSorter = true;
                }
            }
            if (!inSorter) {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write(separator);
            }
            Console.ResetColor();
        }

        public void PrintPokemonData(object data)
        {
            Console.Write(AlignLeft ? data.ToString().PadRight(Len) : data.ToString().PadLeft(Len));
            Console.Write(separator);
        }

        /// <summary>
        /// Вывод 2-х элемнтов одинаковой ширины.
        /// Используется для вывода типов.
        /// </summary>
        public void PrintPokemonData(string a, string b)
        {
            Console.Write(AlignLeft ? a.PadRight(Len / 2) : a.PadLeft(Len / 2));
            Console.Write(AlignLeft ? b.PadRight(Len / 2) : b.PadLeft(Len / 2));
            Console.Write(separator);
        }
    }
    
    /// <summary>
    /// Вывод в консоль:
    ///     Справка по навигации в таблице
    ///     Поисковой запрос, если есть
    ///     Сама таблица или сообщение "Ничего не найдено
    /// 
    /// Методы для навигации: Up, Down, PageUp, PageDown, GoToPage
    /// </summary>
    class Table
    {
        private List<Pokemon> list = new List<Pokemon>();
        private readonly PokemonManager manager;
        private const int LINES_PER_PAGE = 30;

        private int startLine = 0;

        public Table(PokemonManager m)
        {
            manager = m;
        }


        public void Update(List<Pokemon> list)
        {
            this.list = list;
            startLine = 0;
        }

        public void PrintPage()
        {
            if (list.Count() > 0) {
                if (manager.Search.Length > 0) Console.WriteLine("Поиск: {0}", manager.Search);
                Console.WriteLine("<- Tab   Стр {0}   Пробел ->     ^ \\   v Enter   Небольшое число: перейти на страницу",
                    startLine % LINES_PER_PAGE > 0
                    ? (startLine / LINES_PER_PAGE + 1).ToString() + " - " + (startLine / LINES_PER_PAGE + 2).ToString()
                    : (startLine / LINES_PER_PAGE + 1).ToString());
            }

            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Ничего не найдено по применённым фильтрам{0}", manager.Search.Length > 0 ? " и запросу " + "\"" + manager.Search + "\"" : "");
                Console.ResetColor();
                return;
            }

            var headerCells = new List<Cell>
            {
                new Cell("Номер", 5, manager, SortingProp.Number, manager.Number.Enabled),
                new Cell("Имя", 30, manager, SortingProp.Name, manager.Search != "", true),
                new Cell("Типы", 18, manager, SortingProp.Type, manager.Type.Enabled, true),
                new Cell("Всего", 5, manager, SortingProp.Total, manager.Total.Enabled),
                new Cell("HP", 5, manager, SortingProp.HP, manager.HP.Enabled),
                new Cell("Атака", 5, manager, SortingProp.Attack, manager.Attack.Enabled),
                new Cell("Защ", 3, manager, SortingProp.Defense, manager.Defense.Enabled),
                new Cell("СпАт", 4, manager, SortingProp.SpAttack, manager.SpAttack.Enabled),
                new Cell("СпЗащ", 5, manager, SortingProp.SpDefense, manager.SpDefense.Enabled),
                new Cell("Скор", 4, manager, SortingProp.Speed, manager.Speed.Enabled),
                new Cell("Покол", 5, manager, SortingProp.Generation, manager.Generation.Enabled),
                new Cell("Леген", 5, manager, SortingProp.IsLegendary, manager.Legendary != LegendaryFilter.Disabled, true, true)
            };
            
            foreach (var cell in headerCells)
            {
                cell.PrintHeader();
            }
            Console.WriteLine();


            for (var i = startLine; i < Math.Min(list.Count, startLine + LINES_PER_PAGE); i++)
            {
                if (i % 2 ==0 )
                {
                    Console.BackgroundColor = ConsoleColor.DarkGray;
                }
                var p = list[i];
                headerCells[0].PrintPokemonData(p.Number);
                headerCells[1].PrintPokemonData(p.Name);
                headerCells[2].PrintPokemonData(p.Type1, p.Type2);
                headerCells[3].PrintPokemonData(p.Total);
                headerCells[4].PrintPokemonData(p.HP);
                headerCells[5].PrintPokemonData(p.Attack);
                headerCells[6].PrintPokemonData(p.Defense);
                headerCells[7].PrintPokemonData(p.SpAttack);
                headerCells[8].PrintPokemonData(p.SpDefense);
                headerCells[9].PrintPokemonData(p.Speed);
                headerCells[10].PrintPokemonData(p.Generation);
                headerCells[11].PrintPokemonData(p.IsLegendary ? "Да" : "Нет");
                Console.ResetColor();
                Console.WriteLine();
            }
        }

        public void Up()
        {
            if (startLine > 0) { startLine--; }
        }

        public void Down()
        {
            if (startLine < list.Count() - LINES_PER_PAGE) { startLine++; }
        }
        
        public void PageUp()
        {
            startLine = Math.Max(0, startLine - LINES_PER_PAGE);
        }

        public void PageDown()
        {
            startLine = Math.Min(Math.Max(list.Count() - LINES_PER_PAGE, 0), startLine + LINES_PER_PAGE);

        }

        public void GoToPage(int userInput)
        {
            var pageNumber = LINES_PER_PAGE * (userInput - 1);
            if (pageNumber < 0)
            {
                startLine = 0;
            } else
            {
                startLine = Math.Min(Math.Max(list.Count() - LINES_PER_PAGE, 0), pageNumber);
            }
        }
    }
}
