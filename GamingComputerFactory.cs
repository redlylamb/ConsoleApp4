using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    public class GamingComputerFactory : IComputerFactory
    {
        public Computer Create()
        {
            return new ComputerBuilder()
                .WithCPU("Intel Core i9-13900K")
                .WithRAM(32)
                .WithGPU("NVIDIA RTX 4090")
                .WithComponent("Игровая мышь RGB")
                .WithComponent("Механическая клавиатура")
                .WithComponent("Охлаждение жидкостное")
                .Build();
        }
    }
}
