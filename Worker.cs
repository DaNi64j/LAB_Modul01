namespace LAB_Modul01
{
    public class Worker : Employee
    {
        public decimal HourlyRate { get; set; } // Оплата за час
        public double HoursWorked { get; set; } // Количество отработанных часов

        // Конструктор для рабочего
        public Worker(string name, int id, decimal hourlyRate, double hoursWorked)
            : base(name, id, "Рабочий")
        {
            HourlyRate = hourlyRate;
            HoursWorked = hoursWorked;
        }
        
        // Расчёт зарплаты (ставка * часы)
        public override decimal CalculateSalary()
        {
            return (decimal)HoursWorked * HourlyRate;
        }
    }
}