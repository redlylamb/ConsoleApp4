using System;
using ConsoleApp4;

namespace ConsoleApp4
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Паттерн Строитель");
            //создание компьютера через строитель напрямую
            Computer customPC = new ComputerBuilder()
                .WithCPU("AMD Ryzen 7 5800X")
                .WithRAM(16)
                .WithGPU("NVIDIA RTX 3060")
                .WithComponent("SSD 1TB NVMe")
                .WithComponent("Дополнительный вентилятор")
                .Build();
            customPC.Display();

            Console.WriteLine("Фабричный метод");
            IComputerFactory officeFactory = new OfficeComputerFactory();
            Computer officePC = officeFactory.Create();
            Console.WriteLine("Офисный ПК:");
            officePC.Display();

            IComputerFactory gamingFactory = new GamingComputerFactory();
            Computer gamingPC = gamingFactory.Create();
            Console.WriteLine("Игровой ПК:");
            gamingPC.Display();

            IComputerFactory homeFactory = new DesktopComputerFactory();
            Computer homePC = homeFactory.Create();
            Console.WriteLine("Домашний ПК:");
            homePC.Display();

            Console.WriteLine("Паттерн Прототип (разница между поверхностным и глубоким копированием)");
            //создаём оригинал с одним компонентом
            Computer original = new ComputerBuilder()
                .WithCPU("Test CPU")
                .WithRAM(8)
                .WithGPU("Test GPU")
                .WithComponent("Компонент А")
                .Build();

            //поверхностная и глубокая копии
            Computer shallow = original.ShallowCopy();
            Computer deep = original.DeepCopy();

            //добавляем новый компонент
            original.AdditionalComponents.Add("Компонент Б");

            Console.WriteLine("Оригинал после добавления компонента Б:");
            original.Display();
            Console.WriteLine("Поверхностная копия (видит изменение, т.к. ссылается на тот же список):");
            shallow.Display();
            Console.WriteLine("Глубокая копия (НЕ видит изменение, т.к. список скопирован):");
            deep.Display();

            Console.WriteLine("Паттерн Одиночка (реестр прототипов)");
            PrototypeRegistry registry = PrototypeRegistry.Instance;

            //игровой прототип (это глубокая копия)
            Computer protoGaming = registry.GetPrototype("gaming");
            Console.WriteLine("Прототип 'gaming' из реестра (копия):");
            protoGaming.Display();

            //модифицируем копию
            protoGaming.AdditionalComponents.Add("Модифицированный компонент");
            Console.WriteLine("Модифицированная копия:");
            protoGaming.Display();

            //получаем прототип снова
            Computer protoGamingAgain = registry.GetPrototype("gaming");
            Console.WriteLine("Повторно полученный прототип 'gaming' (оригинал не изменился):");
            protoGamingAgain.Display();

            //проверка Singleton
            PrototypeRegistry registry2 = PrototypeRegistry.Instance;
            Console.WriteLine($"registry и registry2 ссылаются на один объект? {ReferenceEquals(registry, registry2)}");

            Console.ReadKey();
        }

    }
}

