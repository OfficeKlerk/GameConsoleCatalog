namespace GameConsoleCatalog.Model
{
    // GameConsoleProperties - характеристики игровой консоли
    public class GameConsoleProperties
    {
        // RAM - объем ОЗУ в МБ
        public int RAM { get; set; }

        // ConsoleType - тип приставки
        public ConsoleType ConsoleType { get; set; }

        // DiskSize - объем встроенной памяти в ГБ
        public int DiskSize { get; set; }

        // Weight - вес в г
        public int Weight { get; set; }

        public GameConsoleProperties() { }

        public bool IsValid()
        {
            return 
                RAM > 0 && 
                ConsoleType != ConsoleType.Invalid && 
                DiskSize > 0 && 
                Weight > 0;
        }
    }
}
