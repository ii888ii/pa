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
    class Pokemon
    {
        public readonly int Number;
        public readonly string Name;
        public readonly string Type1;
        public readonly string Type2;
        public readonly int Total;
        public readonly int HP;
        public readonly int Attack;
        public readonly int Defense;
        public readonly int SpAttack;
        public readonly int SpDefense;
        public readonly int Speed;
        public readonly int Generation;
        public readonly bool IsLegendary;
        private string ReplaceGenderChar(string s)
        {
            s = s.Replace("♀", " Female");
            s = s.Replace("♂", " Male");
            return s;
        }

        public Pokemon(string csvLine)
        {
            var splitted = csvLine.Split(',');
            Number = int.Parse(splitted[0]);
            Name = ReplaceGenderChar(splitted[1]);
            Type1 = splitted[2];
            Type2 = splitted[3];
            Total = int.Parse(splitted[4]);
            HP = int.Parse(splitted[5]);
            Attack = int.Parse(splitted[6]);
            Defense = int.Parse(splitted[7]);
            SpAttack = int.Parse(splitted[8]);
            SpDefense = int.Parse(splitted[9]);
            Speed = int.Parse(splitted[10]);
            Generation = int.Parse(splitted[11]);
            IsLegendary = splitted[12] == "True" ? true : false;
        }
    }
}