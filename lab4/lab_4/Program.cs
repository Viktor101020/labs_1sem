using static System.Net.Mime.MediaTypeNames;

namespace TempProject;

internal class Program
{
    public class LogEntry
    {
        public DateTime Timestamp;
        public string Level = "";
        public string Category = "";
        public string Message = "";
    }

    public static LogEntry[] DeleteNull(LogEntry[] logs,DateTime buff)
    {
        LogEntry[] temporaryResult = new LogEntry[logs.Length];
        int resultCount = 0;

        for (int i = 0; i < logs.Length; i++)
        {
            if (logs[i].Timestamp.Date == buff)
            {
                temporaryResult[resultCount] = logs[i];
                resultCount++;
            }
        }

        LogEntry[] result = new LogEntry[resultCount];
        Array.Copy(temporaryResult, result, resultCount);
        return result;
    }

    public static LogEntry[] DeleteNull(LogEntry[] logs, string buff)
    {
        LogEntry[] temporaryResult = new LogEntry[logs.Length];
        int resultCount = 0;

        for (int i = 0; i < logs.Length; i++)
        {
            if (logs[i].Level == buff || logs[i].Category == buff || logs[i].Message.Contains(buff, StringComparison.OrdinalIgnoreCase))
            {
                temporaryResult[resultCount] = logs[i];
                resultCount++;
            }
        }

        LogEntry[] result = new LogEntry[resultCount];
        Array.Copy(temporaryResult, result, resultCount);
        return result;
    }

    public static LogEntry[] ParseLog(string[] lines)
    {
        LogEntry[] entry = new LogEntry[lines.Length];
        for (int i = 0; i < lines.Length; i++)
        {
            entry[i] = new LogEntry();
            string line = lines[i];

            entry[i].Timestamp = DateTime.Parse(line.Substring(0, 23));
            
            int firstOpenBracket = line.IndexOf('[');
            int firstCloseBracket = line.IndexOf(']', firstOpenBracket);
            int secondOpenBracket = line.IndexOf('[', firstCloseBracket);
            int secondCloseBracket = line.IndexOf(']', secondOpenBracket);

            entry[i].Level = line.Substring(firstOpenBracket + 1, firstCloseBracket - firstOpenBracket - 1);
            entry[i].Category = line.Substring(secondOpenBracket + 1, secondCloseBracket - secondOpenBracket - 1);
            entry[i].Message = line.Substring(secondCloseBracket + 2);
            
        }
        return entry;
    }

    public static LogEntry[] FilterByDate(LogEntry[] logs, DateTime date)
    {
        LogEntry[] filterdate = new LogEntry[logs.Length];
        

        for (int i = 0; i < logs.Length; i++)
        {
            filterdate[i] = new LogEntry();
            if (logs[i].Timestamp.Date == date.Date)
            {
                filterdate[i] = logs[i];
            }
        }

        return DeleteNull(filterdate,date);
    }

    public static LogEntry[] FilterByLevel(LogEntry[] logs, string level)
    {
        LogEntry[] filterlevel = new LogEntry[logs.Length];


        for (int i = 0; i < logs.Length; i++)
        {
            filterlevel[i] = new LogEntry();
            if (logs[i].Level == level)
            {
                filterlevel[i] = logs[i];
            }
        }

        return DeleteNull(filterlevel, level);
    }

    public static LogEntry[] FilterByCategory(LogEntry[] logs, string category)
    {
        LogEntry[] filterCategory = new LogEntry[logs.Length];


        for (int i = 0; i < logs.Length; i++)
        {
            filterCategory[i] = new LogEntry();
            if (logs[i].Category == category)
            {
                filterCategory[i] = logs[i];
            }
        }

        return DeleteNull(filterCategory, category);
    }

    public static LogEntry[] Search(LogEntry[] logs, string text)
    {
        LogEntry[] filSearch = new LogEntry[logs.Length];


        for (int i = 0; i < logs.Length; i++)
        {
            filSearch[i] = new LogEntry();
            if (logs[i].Message.Contains(text, StringComparison.OrdinalIgnoreCase))
            {
                filSearch[i] = logs[i];
            }
        }

        return DeleteNull(filSearch,text);
    }

    public static int CountByLevel(LogEntry[] logs, string level)
    {
        return FilterByLevel(logs, level).Length; ;
    }

    public static string GetServerStatus(LogEntry[] logs)
    {
        LogEntry[] filbuff = FilterByLevel(logs, "Fatal");

        if (filbuff.Length>0 && FilterByCategory(filbuff, "Server").Length>0)
        {
            return "КРИТИЧЕСКАЯ ОШИБКА: сервер остановлен";
        }
        if (filbuff.Length > 0)
        {
            return $"Есть ошибки({CountByLevel(logs, "Fatal")}шт): требуется проверка";
        }
        return "Сервер работает штатно";
    }

    //______________________________
    //public static void text(LogEntry[] logs) 
    //{
    //    for (int i = 0;i < logs.Length; i++)
    //    {
    //        Console.WriteLine(logs[i].Message);
    //    }
    //}
    //______________________________

    public static void Main()
    {
        string[] lines = File.ReadAllLines("event_server.log");
        LogEntry[] logs = ParseLog(lines);
        Console.Write("Введите дату(dd.mm.yyyy):");
        string data=Console.ReadLine();
        string statusserver = GetServerStatus(FilterByDate(logs, DateTime.Parse(data)));
        Console.WriteLine(statusserver);

    }
}