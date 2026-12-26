using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace PokemonDB
{
    /// <summary>
    /// Выводит в консоль дополнительную информацию о навигации
    /// Отвечает за основной цикл взаимодействия с пользователем,
    /// который может запускать дополнительные
    /// </summary>
    class IO
    {
        private readonly Table table;
        private readonly PokemonManager manager;

        private string[] tableHelpLines = new[]
        {
            "",
            @"/ Только легендарные   . Только нелегендарные   , Откл. фильтр на легендарность",
            @"' Числовые фильтры   ; Фильтр по типам   = Убрать все фильтры",
            @"] Сортировка   [ Статистика по выборке   - Отключить поиск по имени",
            @"Любой другой текст: поиск по имени",
            @"Ctrl + C или Ctrl + [Pause/Break] : выйти"
        };
        private string[] numberPropsHelpLines = new[]
        {
            "<свойство> <мин> <макс (необязательно)> : Применить фильтр",
            "- <свойства слитно>                     : Убрать фильтры для указанных свойств",
            "=                                       : Убрать фильтры для всех числовых свойств",
            "Пробел                                  : Назад"
        };

        private string[] typesHelpLines = new[]
        {
            "<типы через пробел>   : Применить фильтр",
            "- <типы через пробел> : Убрать фильтр для указанных типов",
            "=                     : Убрать фильтр по типам",
            "Пробел                : Назад"
        };

        private string[] sortingHelpLines = new[]
        {
            "Свойства:",
            "1.  Номер",
            "2.  Имя",
            "3.  Типы",
            "4.  Всего",
            "5.  HP",
            "6.  Атака",
            "7.  Защита",
            "8.  СпАтака",
            "9.  СпЗащита",
            "10. Скорость",
            "11. Поколение",
            "12. Легендарный",
            "<свойства через пробел> : Применить сортировку от 1-го к последнему; добавьте перед свойством минус, чтобы сортировать по убыванию",
            "=                       : Отключить сортировку", 
            "Enter                   : Назад",
    };

        /// <summary>
        /// Основной цикл
        /// </summary>
        private void StartTableLoop()
        {
            while (true)
            {
                Console.Clear();
                table.PrintPage();
                Array.ForEach(tableHelpLines, Console.WriteLine);
                var input = Console.ReadLine();
                var pageNumber = 0;
                if (int.TryParse(input, out pageNumber))
                {
                    table.GoToPage(pageNumber);
                    continue;
                }

                var updateItems = false;
                var sortItems = false;

                switch (input)
                {
                    case "":
                        table.Down(); break;
                    case "\\":
                        table.Up(); break;
                    case " ":
                        table.PageDown(); break;
                    case "\t":
                        table.PageUp(); break;
                    case "/":
                        manager.Legendary = LegendaryFilter.Legendary;
                        updateItems = true;
                        break;
                    case ".":
                        manager.Legendary = LegendaryFilter.NotLegendary;
                        updateItems = true;
                        break;
                    case ",":
                        manager.Legendary = LegendaryFilter.Disabled;
                        updateItems = true;
                        break;
                    case "'":
                        StartNumberPropsLoop();
                        updateItems = true;
                        break;
                    case ";":
                        StartTypesLoop();
                        updateItems = true;
                        break;
                    case "=":
                        DisableNumberPropsFilters();
                        manager.Legendary = LegendaryFilter.Disabled;
                        manager.Type.Disable();
                        updateItems = true;
                        break;
                    case "]":
                        OpenSortingDialog();
                        sortItems = true;
                        break;
                    case "[":
                        Console.Clear();
                        Console.WriteLine(manager.Stats + "\nEnter: назад");
                        Console.ReadLine();
                        break;
                    case "-":
                        manager.Search = "";
                        updateItems = true;
                        break;
                    default:
                        updateItems = true;
                        manager.Search = input; break;
                }

                if (updateItems) manager.UpdateItems(table);
                if (sortItems) manager.SortItems(table);
            }
        }

        /// <summary>
        /// Позволяет задать пользователю параметры сортировки
        /// </summary>
        private void OpenSortingDialog()
        {
            Console.Clear();
            manager.Sorter.Print();
            Array.ForEach(sortingHelpLines, Console.WriteLine);
            var input = Console.ReadLine();

            if (input == "=")
            {
                manager.Sorter.Clear();
            }
            else if (input.Length > 0)
            {
                manager.Sorter.Clear();

                foreach (var val in input.Split(' '))
                {
                    int prop = 0;
                    if (int.TryParse(val, out prop) && Math.Abs(prop) >= 1 && Math.Abs(prop) <= 12)
                    {
                        switch (Math.Abs(prop))
                        {
                            case 1: manager.Sorter.Add(new SortBy { Prop = SortingProp.Number, Ascending = prop > 0 }); break;
                            case 2: manager.Sorter.Add(new SortBy { Prop = SortingProp.Name, Ascending = prop > 0 }); break;
                            case 3: manager.Sorter.Add(new SortBy { Prop = SortingProp.Type, Ascending = prop > 0 }); break;
                            case 4: manager.Sorter.Add(new SortBy { Prop = SortingProp.Total, Ascending = prop > 0 }); break;
                            case 5: manager.Sorter.Add(new SortBy { Prop = SortingProp.HP, Ascending = prop > 0 }); break;
                            case 6: manager.Sorter.Add(new SortBy { Prop = SortingProp.Attack, Ascending = prop > 0 }); break;
                            case 7: manager.Sorter.Add(new SortBy { Prop = SortingProp.Defense, Ascending = prop > 0 }); break;
                            case 8: manager.Sorter.Add(new SortBy { Prop = SortingProp.SpAttack, Ascending = prop > 0 }); break;
                            case 9: manager.Sorter.Add(new SortBy { Prop = SortingProp.SpDefense, Ascending = prop > 0 }); break;
                            case 10: manager.Sorter.Add(new SortBy { Prop = SortingProp.Speed, Ascending = prop > 0 }); break;
                            case 11: manager.Sorter.Add(new SortBy { Prop = SortingProp.Generation, Ascending = prop > 0 }); break;
                            case 12: manager.Sorter.Add(new SortBy { Prop = SortingProp.IsLegendary, Ascending = prop > 0 }); break;
                        }
                    }
                }
            }
            else
            {
                return;
            }
        }

        /// <summary>
        /// Отключает все числовые фильтры
        /// </summary>
        private void DisableNumberPropsFilters()
        {
            manager.Number.Update(IntFilterType.Disabled);
            manager.Total.Update(IntFilterType.Disabled);
            manager.HP.Update(IntFilterType.Disabled);
            manager.Attack.Update(IntFilterType.Disabled);
            manager.Defense.Update(IntFilterType.Disabled);
            manager.SpAttack.Update(IntFilterType.Disabled);
            manager.SpDefense.Update(IntFilterType.Disabled);
            manager.Speed.Update(IntFilterType.Disabled);
            manager.Generation.Update(IntFilterType.Disabled);
        }

        /// <summary>
        /// Позволяет задать пользователю фильтры на числовые свойства
        /// </summary>
        private void StartNumberPropsLoop()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Свойства:");
                Console.WriteLine("1. Номер     {0}", manager.Number);
                Console.WriteLine("2. Всего     {0}", manager.Total);
                Console.WriteLine("3. HP        {0}", manager.HP);
                Console.WriteLine("4. Атака     {0}", manager.Attack);
                Console.WriteLine("5. Защита    {0}", manager.Defense);
                Console.WriteLine("6. СпАтака   {0}", manager.SpAttack);
                Console.WriteLine("7. СпЗащита  {0}", manager.SpDefense);
                Console.WriteLine("8. Скорость  {0}", manager.Speed);
                Console.WriteLine("9. Поколение {0}", manager.Generation);
                Array.ForEach(numberPropsHelpLines, Console.WriteLine);
                var input = Console.ReadLine();
                if (input == " ")
                {
                    return;
                }
                else if (input == "=")
                {
                    DisableNumberPropsFilters();
                }
                else if (input.Length > 2 && input[0] == '-' && input[1] == ' ')
                {
                    var toRemove = input.ToList().GetRange(2, input.Length - 2);
                    foreach (var val in toRemove)
                    {
                        int prop = 0;
                        if (int.TryParse(val.ToString(), out prop) && prop >= 1 && prop <= 9)
                        {
                            switch (prop)
                            {
                                case 1: manager.Number.Update(IntFilterType.Disabled); break;
                                case 2: manager.Total.Update(IntFilterType.Disabled); break;
                                case 3: manager.HP.Update(IntFilterType.Disabled); break;
                                case 4: manager.Attack.Update(IntFilterType.Disabled); break;
                                case 5: manager.Defense.Update(IntFilterType.Disabled); break;
                                case 6: manager.SpAttack.Update(IntFilterType.Disabled); break;
                                case 7: manager.SpDefense.Update(IntFilterType.Disabled); break;
                                case 8: manager.Speed.Update(IntFilterType.Disabled); break;
                                case 9: manager.Generation.Update(IntFilterType.Disabled); break;
                             }
                        }
                    }
                }
                else if (input.Length >= 3)
                {
                    int prop = 0;
                    if (int.TryParse(input[0].ToString(), out prop) && prop >= 1 && prop <= 9 && input[1] == ' ')
                    {
                        var minmax = String.Join("", input.ToList().GetRange(2, input.Length - 2)).Split(' ');
                        int min = 0;
                        int max = 0;
                        IntFilterType type = IntFilterType.Min;

                        if (minmax.Length > 1 && int.TryParse(minmax[1], out max))
                            type = IntFilterType.MinMax;

                        if (int.TryParse(minmax[0], out min))
                        {
                            switch (prop)
                            {
                                case 1: manager.Number.Update(type, min, max); break;
                                case 2: manager.Total.Update(type, min, max); break;
                                case 3: manager.HP.Update(type, min, max); break;
                                case 4: manager.Attack.Update(type, min, max); break;
                                case 5: manager.Defense.Update(type, min, max); break;
                                case 6: manager.SpAttack.Update(type, min, max); break;
                                case 7: manager.SpDefense.Update(type, min, max); break;
                                case 8: manager.Speed.Update(type, min, max); break;
                                case 9: manager.Generation.Update(type, min, max); break;
                             }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Добавляет типы в фильтр или удаляет их из него
        /// </summary>
        /// <param name="values">Числа, соотв. типам через пробел</param>
        /// <param name="add">Добавить/удалить</param>
        private void ChangeTypeFilter(string values, bool add = true) 
        {
            foreach (var val in values.Split(' '))
            {
                int typeIndex = 0;
                if (int.TryParse(val.ToString(), out typeIndex) && typeIndex >= 1 && typeIndex <= manager.Types.Length)
                {
                    typeIndex--;
                    if (add)
                        manager.Type.Add(manager.Types[typeIndex]);
                    else
                        manager.Type.Remove(manager.Types[typeIndex]);
                }
            }
        }

        /// <summary>
        /// Позволяет пользователю задать обязательные типы, как минимум 1 из которых должен иметь покемон
        /// </summary>
        private void StartTypesLoop()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Свойства:");
                manager.Type.PrintAsList();
                Array.ForEach(typesHelpLines, Console.WriteLine);
                var input = Console.ReadLine();
                if (input == " ")
                {
                    return;
                }
                else if (input == "=")
                {
                    manager.Type.Disable();
                }
                else if (input.Length > 2 && input[0] == '-' && input[1] == ' ')
                {
                    var toRemove = String.Join("", input.ToList().GetRange(2, input.Length - 2));
                    ChangeTypeFilter(toRemove, false);
                }
                else
                {
                    ChangeTypeFilter(input);
                }
            }
        }

        public IO(Table table, PokemonManager manager) {
            this.table = table;
            this.manager = manager;
            StartTableLoop();
        }
    }
}
