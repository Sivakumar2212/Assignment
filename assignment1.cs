using System;
using System.Collections.Generic;
using System.Linq;

namespace SimpleScheduleOrganizer
{
    public class Task
    {
        public string Description { get; }
        public TimeSpan StartTime { get; }
        public TimeSpan EndTime { get; }
        public string Priority { get; }

        public Task(string description, TimeSpan startTime, TimeSpan endTime, string priority)
        {
            Description = description;
            StartTime = startTime;
            EndTime = endTime;
            Priority = priority;
        }

        public override string ToString()
        {
            return $"{StartTime} - {EndTime}: {Description} [{Priority}]";
        }
    }

    public class ScheduleManager
    {
        private List<Task> _tasks = new List<Task>();

        public string AddTask(string description, TimeSpan startTime, TimeSpan endTime, string priority)
        {
            if (startTime >= endTime)
                return "Error: End time must be after start time.";

            if (_tasks.Any(t => (t.StartTime < endTime && t.EndTime > startTime)))
                return "Error: Task conflicts with an existing task.";

            var task = new Task(description, startTime, endTime, priority);
            _tasks.Add(task);
            return "Task added successfully.";
        }

        public string RemoveTask(string description)
        {
            var task = _tasks.FirstOrDefault(t => t.Description == description);
            if (task == null)
                return "Error: Task not found.";

            _tasks.Remove(task);
            return "Task removed successfully.";
        }

        public string ViewTasks()
        {
            if (!_tasks.Any())
                return "No tasks scheduled for the day.";

            return string.Join(Environment.NewLine, _tasks.OrderBy(t => t.StartTime));
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            var scheduleManager = new ScheduleManager();

            while (true)
            {
                Console.WriteLine("1. Add Task");
                Console.WriteLine("2. Remove Task");
                Console.WriteLine("3. View Tasks");
                Console.WriteLine("4. Exit");
                Console.Write("Choose an option: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter task description: ");
                        var description = Console.ReadLine();
                        Console.Write("Enter start time (HH:mm): ");
                        var startTimeInput = Console.ReadLine();
                        Console.Write("Enter end time (HH:mm): ");
                        var endTimeInput = Console.ReadLine();
                        Console.Write("Enter priority (High/Medium/Low): ");
                        var priority = Console.ReadLine();

                        if (TimeSpan.TryParse(startTimeInput, out var startTime) && TimeSpan.TryParse(endTimeInput, out var endTime))
                        {
                            var result = scheduleManager.AddTask(description, startTime, endTime, priority);
                            Console.WriteLine(result);
                        }
                        else
                        {
                            Console.WriteLine("Error: Invalid time format.");
                        }
                        break;

                    case "2":
                        Console.Write("Enter task description to remove: ");
                        var removeDescription = Console.ReadLine();
                        var removeResult = scheduleManager.RemoveTask(removeDescription);
                        Console.WriteLine(removeResult);
                        break;

                    case "3":
                        var viewResult = scheduleManager.ViewTasks();
                        Console.WriteLine(viewResult);
                        break;

                    case "4":
                        return;

                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            }
        }
    }
}