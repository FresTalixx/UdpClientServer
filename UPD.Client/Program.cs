//Створіть консольний UDP сервер для збору логів та декілька UDP клієнтів, які імітують роботу різних програм.
//Сервер повинен слухати UDP порт та приймати повідомлення від клієнтів. Кожне отримане повідомлення сервер записує у файл логів у форматі:
//дата - рівень - клієнт - повідомлення
//Наприклад:
//2026 - 06 - 06 14:25:10 - INFO - Client_1 - Connected to database
//2026 - 06 - 06 14:25:12 - ERROR - Client_3 - File not found
//2026 - 06 - 06 14:25:15 - DEBUG - Client_2 - Updating cache
//Необхідно створити декілька клієнтів з унікальними іменами. Кожен клієнт повинен працювати у циклі та кожні 2–3 секунди випадковим чином генерувати:
//рівень повідомлення:
//DEBUG
//INFO
//ERROR
//випадковий текст повідомлення
//Після генерації клієнт відправляє лог серверу через UDP.

using System.Net;
using System.Net.Sockets;
using System.Text;

string GetRandomLogMessage()
{
    string[] messages = {
        "Connected to database",
        "File not found",
        "Updating cache",
        "User logged in",
        "User logged out",
        "Data processed successfully",
        "An error occurred while processing data"
    };
    Random random = new Random();
    string randomMessage = messages[random.Next(messages.Length)];
    return randomMessage;
}

string GetRandomLogLevel()
{
    string[] logLevels = { "DEBUG", "INFO", "ERROR" };
    Random random = new Random();
    string randomLogLevel = logLevels[random.Next(logLevels.Length)];
    return randomLogLevel;
}

var clientName = $"Client_{new Random().Next(1, 100)}";



Console.WriteLine("Client: " + clientName);
using var client = new UdpClient();
var ipAddress = "192.168.1.2";
var port = 5001;

while (true)
{

    string logLevel = GetRandomLogLevel();
    string logMessage = GetRandomLogMessage();
    string fullMessage = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {logLevel} - {clientName} - {logMessage}";
    byte[] data = Encoding.UTF8.GetBytes(fullMessage);
    await client.SendAsync(data, data.Length, ipAddress, port);
    await Task.Delay(new Random().Next(2000, 3000));
}
