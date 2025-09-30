using System;
using System.Collections.Generic;

namespace LAB_Modul01
{
    // Сервис для управления сотрудниками и расчёта зарплат
    public class PayrollService
    {
        private readonly List<Employee> _employees = new List<Employee>(); // Список сотрудников

        // Добавление сотрудника
        public void AddEmployee(Employee employee)
        {
            _employees.Add(employee);
            Console.WriteLine($"Сотрудник {employee.Name} добавлен в систему.");
        }

        // Вывод расчётной ведомости
        public void DisplayPayroll()
        {
            Console.WriteLine("\n--- Расчетная ведомость ---");
            foreach (var employee in _employees)
            {
                decimal salary = employee.CalculateSalary(); // Расчёт зарплаты
                Console.WriteLine($"{employee.ToString()}, Зарплата: {salary:C}");
            }
            Console.WriteLine("--------------------------\n");
        }
    }
}