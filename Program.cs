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
    internal class Program
    {
        static void Main(string[] args)
        {
            string path = System.IO.Path.GetDirectoryName(
                System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Pokemon.csv";
            var lines = File.ReadAllLines(path);
            var manager = new PokemonManager(lines);
            var table = new Table(manager);
            manager.UpdateItems(table);
            var io = new IO(table, manager);
        }
    }
}
