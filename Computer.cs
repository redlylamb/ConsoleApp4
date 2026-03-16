using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    public class Computer
    {
        public string CPU { get; set; }
        public int RAM { get; set; }
        public string GPU { get; set; }
        public List<string> AdditionalComponents { get; set; }

        public Computer()
        {
            AdditionalComponents = new List<string>();
        }

        public void Display()
        {
            Console.WriteLine($"CPU: {CPU}");
            Console.WriteLine($"RAM: {RAM} ГБ");
            Console.WriteLine($"GPU: {GPU}");
            Console.WriteLine("Доп. комплектующие: " +
                (AdditionalComponents.Any() ? string.Join(", ", AdditionalComponents) : "нет"));
            Console.WriteLine();
        }

        //поверхностное копирование
        public Computer ShallowCopy()
        {
            return (Computer)this.MemberwiseClone();
        }

        //глубокое копирование
        public Computer DeepCopy()
        {
            Computer copy = (Computer)this.MemberwiseClone();
            //создаём новый список с теми же элементами (строки неизменяемы, поэтому достаточно)
            copy.AdditionalComponents = new List<string>(this.AdditionalComponents);
            return copy;
        }


    }
}
