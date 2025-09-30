namespace LAB_Modul01
{
    public class Manager : Employee
    {
        public decimal FixedSalary { get; set; } // зарплата
        public decimal Bonus { get; set; }       // Премия

        // Конструктор для менеджера
        public Manager(string name, int id, decimal fixedSalary, decimal bonus)
            : base(name, id, "Менеджер")
        {
            FixedSalary = fixedSalary;
            Bonus = bonus;
        }
        
        // Расчёт зарплаты (зарплата + премия)
        public override decimal CalculateSalary()
        {
            return FixedSalary + Bonus;
        }
    }
}