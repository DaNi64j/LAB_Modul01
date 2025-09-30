namespace LAB_Modul01
{
    public abstract class Employee
    {
        public string Name { get; set; } // Имя сотрудника
        public int Id { get; set; }      // ID
        public string Position { get; set; } // Должность

        // конструктор для работников
        protected Employee(string name, int id, string position)
        {
            Name = name;
            Id = id;
            Position = position;
        }

        // Абстрактный метод для расчёта зарплаты 
        public abstract decimal CalculateSalary();

        // вывод
        public override string ToString()
        {
            return $"ID: {Id}, Имя: {Name}, Должность: {Position}";
        }
    }
}