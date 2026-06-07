
//Сервер повинен:
//працювати постійно;
//приймати повідомлення від будь-якої кількості клієнтів;
//записувати всі логи в один файл;
//виводити отримані повідомлення у консоль.
//Додатково реалізуйте:
//кольоровий вивід рівнів логів у консолі;
//автоматичне створення файлу логів;
//обробку помилок;
//завершення роботи по натисканню клавіші.

using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

ConsoleColor GetMessageLevel(string message)
{
    if (message.Contains("ERROR"))
        return ConsoleColor.Red; // Red
    else if (message.Contains("INFO"))
        return ConsoleColor.Green; // Green
    else if (message.Contains("DEBUG"))
        return ConsoleColor.Yellow; // Yellow
    return ConsoleColor.White; // Default
}

Console.WriteLine("Server");

var cts = new CancellationTokenSource();

Console.WriteLine("Press any key to stop the server...");

var keyPressTask = Task.Run(() =>
{
    Console.ReadKey();
    cts.Cancel();
});


using var server = new UdpClient(5001);
var logFilePath = $"logs/log.txt";
var lockObj = new object();

if (!Directory.Exists("logs"))
{
    Directory.CreateDirectory("logs");
}

while (true)
{
    try
    {
        IPEndPoint remoteEndPoint = new IPEndPoint(IPAddress.Any, 0);
        var result = await server.ReceiveAsync(cts.Token);
        var message = Encoding.UTF8.GetString(result.Buffer);
        var logEntry = message; // Assuming the message is already in the desired format
        var logLevel = GetMessageLevel(message);
        Console.ForegroundColor = logLevel;

        lock (lockObj)
        {
            File.AppendAllText(logFilePath, logEntry + Environment.NewLine);
            Console.WriteLine(logEntry);
        }

        Console.ResetColor();
    }
    catch (OperationCanceledException)
    {
        Console.WriteLine("Server stopped.");
        break;
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }


}
