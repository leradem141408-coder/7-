﻿using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Serialization;

[Serializable]
public class Appointment
{
    public DateTime Date { get; set; }
    public TimeSpan Time { get; set; }
    public string PatientLastName { get; set; }

    public Appointment() { }

    public Appointment(DateTime date, TimeSpan time, string patientLastName)
    {
        Date = date.Date;
        Time = time;
        PatientLastName = patientLastName;
    }

    public override string ToString()
    {
        return $"{Date:dd.MM.yyyy} {Time:hh\\:mm} - {PatientLastName}";
    }
}

public class AppointmentSchedule
{
    private List<Appointment> appointments;

    public AppointmentSchedule()
    {
        appointments = new List<Appointment>();
    }

    public bool AddAppointment(Appointment newAppointment)
    {
        bool isTimeSlotFree = !appointments.Any(a =>
            a.Date == newAppointment.Date &&
            a.Time == newAppointment.Time);

        if (isTimeSlotFree)
        {
            appointments.Add(newAppointment);
            return true;
        }
        return false;
    }

    public bool RemoveAppointment(DateTime date, TimeSpan time)
    {
        var appointmentToRemove = appointments.FirstOrDefault(a =>
            a.Date == date.Date && a.Time == time);

        if (appointmentToRemove != null)
        {
            appointments.Remove(appointmentToRemove);
            return true;
        }
        return false;
    }

    public bool UpdateAppointment(DateTime oldDate, TimeSpan oldTime, Appointment updatedAppointment)
    {
        var existingAppointment = appointments.FirstOrDefault(a =>
            a.Date == oldDate.Date && a.Time == oldTime);

        if (existingAppointment != null)
        {
            bool isTimeSlotFree = !appointments.Any(a =>
                a != existingAppointment &&
                a.Date == updatedAppointment.Date &&
                a.Time == updatedAppointment.Time);

            if (isTimeSlotFree)
            {
                existingAppointment.Date = updatedAppointment.Date;
                existingAppointment.Time = updatedAppointment.Time;
                existingAppointment.PatientLastName = updatedAppointment.PatientLastName;
                return true;
            }
        }
        return false;
    }

    public List<Appointment> GetAllAppointments()
    {
        return appointments.OrderBy(a => a.Date).ThenBy(a => a.Time).ToList();
    }

    public List<Appointment> GetAppointmentsByDate(DateTime date)
    {
        return appointments
            .Where(a => a.Date == date.Date)
            .OrderBy(a => a.Time)
            .ToList();
    }

    public List<Appointment> FilterByPatient(string lastName)
    {
        return appointments
            .Where(a => a.PatientLastName.Contains(lastName, StringComparison.OrdinalIgnoreCase))
            .OrderBy(a => a.Date).ThenBy(a => a.Time)
            .ToList();
    }

    public List<Appointment> SortByDateTime()
    {
        return appointments.OrderBy(a => a.Date).ThenBy(a => a.Time).ToList();
    }

    public List<Appointment> SortByPatientName()
    {
        return appointments.OrderBy(a => a.PatientLastName).ThenBy(a => a.Date).ThenBy(a => a.Time).ToList();
    }

    public void SaveToXml(string filePath)
    {
        try
        {
            var serializer = new XmlSerializer(typeof(List<Appointment>));
            using (var writer = new StreamWriter(filePath))
            {
                serializer.Serialize(writer, appointments);
            }
            Console.WriteLine($"Данные успешно сохранены в файл: {filePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при сохранении файла: {ex.Message}");
        }
    }
    public void LoadFromXml(string filePath)
    {
        try
        {
            if (File.Exists(filePath))
            {
                var serializer = new XmlSerializer(typeof(List<Appointment>));
                using (var reader = new StreamReader(filePath))
                {
                    var loadedAppointments = (List<Appointment>)serializer.Deserialize(reader);
                    appointments = loadedAppointments;
                }
                Console.WriteLine($"Данные успешно загружены из файла: {filePath}");
            }
            else
            {
                Console.WriteLine("Файл не найден. Будет создан новый пустой список записей.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при загрузке файла: {ex.Message}");
        }
    }

    public void PrintAllSchedule()
    {
        Console.WriteLine("\n=== ВСЕ РАСПИСАНИЕ ===");
        var sortedAppointments = SortByDateTime();
        PrintAppointments(sortedAppointments);
    }

    public void PrintDailySchedule(DateTime date)
    {
        Console.WriteLine($"\n=== РАСПИСАНИЕ ЗА {date:dd.MM.yyyy} ===");
        var dailyAppointments = GetAppointmentsByDate(date);
        PrintAppointments(dailyAppointments);
    }

    private void PrintAppointments(List<Appointment> appointmentsToPrint)
    {
        if (appointmentsToPrint.Count == 0)
        {
            Console.WriteLine("Записи не найдены.");
            return;
        }

        foreach (var appointment in appointmentsToPrint)
        {
            Console.WriteLine(appointment);
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        var schedule = new AppointmentSchedule();
        bool isRunning = true;

        Console.WriteLine("=== СИСТЕМА УПРАВЛЕНИЯ РАСПИСАНИЕМ ПРИЕМА ПАЦИЕНТОВ ===");

        while (isRunning)
        {
            PrintMenu();
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    LoadFromFile(schedule);
                    break;
                case "2":
                    SaveToFile(schedule);
                    break;
                case "3":
                    PrintAllSchedule(schedule);
                    break;
                case "4":
                    PrintDailySchedule(schedule);
                    break;
                case "5":
                    AddAppointment(schedule);
                    break;
                case "6":
                    RemoveAppointment(schedule);
                    break;
                case "7":
                    UpdateAppointment(schedule);
                    break;
                case "8":
                    FilterByPatient(schedule);
                    break;
                case "9":
                    SortAppointments(schedule);
                    break;
                case "0":
                    isRunning = false;
                    Console.WriteLine("Выход из программы...");
                    break;
                default:
                    Console.WriteLine("Неверный выбор. Попробуйте снова.");
                    break;
            }
        }
    }

    static void PrintMenu()
    {
        Console.WriteLine("\n=== МЕНЮ ===");
        Console.WriteLine("1. Загрузить расписание из файла");
        Console.WriteLine("2. Сохранить расписание в файл");
        Console.WriteLine("3. Показать все расписание");
        Console.WriteLine("4. Показать расписание за день");
        Console.WriteLine("5. Добавить запись");
        Console.WriteLine("6. Удалить запись");
        Console.WriteLine("7. Изменить запись");
        Console.WriteLine("8. Фильтровать по фамилии пациента");
        Console.WriteLine("9. Сортировать записи");
        Console.WriteLine("0. Выход");
        Console.Write("Выберите действие: ");
    }
    static void LoadFromFile(AppointmentSchedule schedule)
    {
        Console.Write("Введите путь к XML файлу: ");
        string filePath = Console.ReadLine();
        schedule.LoadFromXml(filePath);
    }

    static void SaveToFile(AppointmentSchedule schedule)
    {
        Console.Write("Введите путь для сохранения XML файла: ");
        string filePath = Console.ReadLine();
        schedule.SaveToXml(filePath);
    }

    static void PrintAllSchedule(AppointmentSchedule schedule)
    {
        schedule.PrintAllSchedule();
    }

    static void PrintDailySchedule(AppointmentSchedule schedule)
    {
        Console.Write("Введите дату (дд.мм.гггг): ");
        if (DateTime.TryParseExact(Console.ReadLine(), "dd.MM.yyyy",
            null, System.Globalization.DateTimeStyles.None, out DateTime date))
        {
            schedule.PrintDailySchedule(date);
        }
        else
        {
            Console.WriteLine("Неверный формат даты.");
        }
    }

    static void AddAppointment(AppointmentSchedule schedule)
    {
        try
        {
            Console.Write("Введите дату (дд.мм.гггг): ");
            if (!DateTime.TryParseExact(Console.ReadLine(), "dd.MM.yyyy",
                null, System.Globalization.DateTimeStyles.None, out DateTime date))
            {
                Console.WriteLine("Неверный формат даты.");
                return;
            }

            Console.Write("Введите время (чч:мм): ");
            if (!TimeSpan.TryParse(Console.ReadLine(), out TimeSpan time))
            {
                Console.WriteLine("Неверный формат времени.");
                return;
            }

            Console.Write("Введите фамилию пациента: ");
            string lastName = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(lastName))
            {
                Console.WriteLine("Фамилия не может быть пустой.");
                return;
            }

            var newAppointment = new Appointment(date, time, lastName);
            if (schedule.AddAppointment(newAppointment))
            {
                Console.WriteLine("Запись успешно добавлена.");
            }
            else
            {
                Console.WriteLine("Ошибка: это время уже занято.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при добавлении записи: {ex.Message}");
        }
    }

    static void RemoveAppointment(AppointmentSchedule schedule)
    {
        try
        {
            Console.Write("Введите дату записи для удаления (дд.мм.гггг): ");
            if (!DateTime.TryParseExact(Console.ReadLine(), "dd.MM.yyyy",
                null, System.Globalization.DateTimeStyles.None, out DateTime date))
            {
                Console.WriteLine("Неверный формат даты.");
                return;
            }

            Console.Write("Введите время записи для удаления (чч:мм): ");
            if (!TimeSpan.TryParse(Console.ReadLine(), out TimeSpan time))
            {
                Console.WriteLine("Неверный формат времени.");
                return;
            }

            if (schedule.RemoveAppointment(date, time))
            {
                Console.WriteLine("Запись успешно удалена.");
            }
            else
            {
                Console.WriteLine("Запись не найдена.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при удалении записи: {ex.Message}");
        }
    }

    static void UpdateAppointment(AppointmentSchedule schedule)
    {
        try
        {
            Console.Write("Введите текущую дату записи (дд.мм.гггг): ");
            if (!DateTime.TryParseExact(Console.ReadLine(), "dd.MM.yyyy",
                null, System.Globalization.DateTimeStyles.None, out DateTime oldDate))
            {
                Console.WriteLine("Неверный формат даты.");
                return;
            }
            Console.Write("Введите текущее время записи (чч:мм): ");
            if (!TimeSpan.TryParse(Console.ReadLine(), out TimeSpan oldTime))
            {
                Console.WriteLine("Неверный формат времени.");
                return;
            }

            Console.Write("Введите новую дату (дд.мм.гггг): ");
            if (!DateTime.TryParseExact(Console.ReadLine(), "dd.MM.yyyy",
                null, System.Globalization.DateTimeStyles.None, out DateTime newDate))
            {
                Console.WriteLine("Неверный формат даты.");
                return;
            }

            Console.Write("Введите новое время (чч:мм): ");
            if (!TimeSpan.TryParse(Console.ReadLine(), out TimeSpan newTime))
            {
                Console.WriteLine("Неверный формат времени.");
                return;
            }

            Console.Write("Введите новую фамилию пациента: ");
            string newLastName = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(newLastName))
            {
                Console.WriteLine("Фамилия не может быть пустой.");
                return;
            }

            var updatedAppointment = new Appointment(newDate, newTime, newLastName);
            if (schedule.UpdateAppointment(oldDate, oldTime, updatedAppointment))
            {
                Console.WriteLine("Запись успешно изменена.");
            }
            else
            {
                Console.WriteLine("Ошибка: запись не найдена или новое время уже занято.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при изменении записи: {ex.Message}");
        }
    }

    static void FilterByPatient(AppointmentSchedule schedule)
    {
        Console.Write("Введите фамилию пациента для поиска: ");
        string lastName = Console.ReadLine();

        var filteredAppointments = schedule.FilterByPatient(lastName);

        Console.WriteLine($"\n=== РЕЗУЛЬТАТЫ ПОИСКА ПО ФАМИЛИИ: {lastName} ===");
        if (filteredAppointments.Count == 0)
        {
            Console.WriteLine("Записи не найдены.");
        }
        else
        {
            foreach (var appointment in filteredAppointments)
            {
                Console.WriteLine(appointment);
            }
        }
    }

    static void SortAppointments(AppointmentSchedule schedule)
    {
        Console.WriteLine("Выберите тип сортировки:");
        Console.WriteLine("1. По дате и времени");
        Console.WriteLine("2. По фамилии пациента");
        Console.Write("Ваш выбор: ");

        string choice = Console.ReadLine();
        List<Appointment> sortedList;

        switch (choice)
        {
            case "1":
                sortedList = schedule.SortByDateTime();
                Console.WriteLine("\n=== СОРТИРОВКА ПО ДАТЕ И ВРЕМЕНИ ===");
                break;
            case "2":
                sortedList = schedule.SortByPatientName();
                Console.WriteLine("\n=== СОРТИРОВКА ПО ФАМИЛИИ ПАЦИЕНТА ===");
                break;
            default:
                Console.WriteLine("Неверный выбор.");
                return;
        }

        if (sortedList.Count == 0)
        {
            Console.WriteLine("Записи не найдены.");
        }
        else
        {
            foreach (var appointment in sortedList)
            {
                Console.WriteLine(appointment);
            }
        }
    }
}