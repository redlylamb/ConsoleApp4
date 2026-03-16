using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    public sealed class PrototypeRegistry
    {
        //потокобезопасная ленивая инициализация через Lazy<T>
        private static readonly Lazy<PrototypeRegistry> _instance =
            new Lazy<PrototypeRegistry>(() => new PrototypeRegistry());

        private readonly Dictionary<string, Computer> _prototypes;

        private PrototypeRegistry()
        {
            _prototypes = new Dictionary<string, Computer>
            {
                ["office"] = new OfficeComputerFactory().Create(),
                ["gaming"] = new GamingComputerFactory().Create(),
                ["home"] = new DesktopComputerFactory().Create()
            };
        }

        public static PrototypeRegistry Instance => _instance.Value;

        public Computer GetPrototype(string key)
        {
            if (_prototypes.TryGetValue(key, out Computer? prototype))
            {
                //возвращаем глубокую копию, чтобы изменения клиента не влияли на оригинал
                return prototype.DeepCopy();
            }
            throw new ArgumentException($"Прототип с ключом '{key}' не найден");
        }
    }
}
