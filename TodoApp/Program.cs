using TodoApp;

var manager = new TaskManager();
manager.AddTask("Сдать экзамен по Git");
Console.WriteLine($"Задач в списке: {manager.GetAll().Count}");
