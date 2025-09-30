using System;
namespace LAB_Modul01
{
    class Program
    {
        static void Main(string[] args)
        {
            // сервис для управления сотрудниками
            var payrollService = new PayrollService();

            // сотрудники разных типов
            var worker1 = new Worker("Никита Тимлид", 101, 1500.5m, 160);
            var manager1 = new Manager("Тимошенко Даниил", 201, 250000m, 50000m);
            var worker2 = new Worker("Попов Дмитрий", 102, 1700m, 180.5);
            payrollService.AddEmployee(worker1);
            payrollService.AddEmployee(manager1);
            payrollService.AddEmployee(worker2);

            // Выводим зарплаты
            payrollService.DisplayPayroll();
        }
    }
}