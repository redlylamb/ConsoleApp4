using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    public class OfficeComputerFactory : IComputerFactory
    {
        public Computer Create()
        {
            return new ComputerBuilder()
                .WithCPU("Intel Core i3-12100")
                .WithRAM(8)
                .WithGPU("Интегрированная Intel UHD")
                .WithComponent("Клавиатура + мышь")
                .Build();
        }
    }
}
