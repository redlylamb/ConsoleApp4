using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    public class DesktopComputerFactory : IComputerFactory
    {
        public Computer Create()
        {
            return new ComputerBuilder()
                .WithCPU("AMD Ryzen 5 5600G")
                .WithRAM(16)
                .WithGPU("Встроенная Radeon Graphics")
                .WithComponent("Wi-Fi модуль")
                .WithComponent("TV-тюнер")
                .Build();
        }
    }
}
