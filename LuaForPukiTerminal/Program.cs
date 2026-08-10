using NLua;

string command;
string filePath = null;

for (int i = 0; i < args.Length; i++)
{
    // Проверяем, равен ли текущий элемент --file и есть ли следующий элемент
    if (args[i] == "--file" && i + 1 < args.Length)
    {
        filePath = args[i + 1];
        break;
    }
}

if (filePath != null)
{
    try
    {
        using (Lua lua = new Lua())
        {
            lua.DoFile(filePath);
        }
    }
    catch (Exception e) { DisplayError("Исключение: " + e.Message); }
}
else 
{
    Console.WriteLine("Welcome to Lua extension for PukiTerminal. Type 'lua_exit()' to close program");

    while (true)
    {
        Console.Write("> ");
        command = Console.ReadLine();

        if (command == "lua_exit()") { Environment.Exit(0); }

        try
        {
            using (Lua lua = new Lua())
            {
                lua.DoString(command);
            }
        }
        catch (Exception e) { DisplayError("Исключение: " + e.Message); }
    }
}

void DisplayError(string error)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine(error);
    Console.ResetColor();
}
