using PrgDecryptor;

Console.WriteLine();
string filePath = Console.ReadLine();

if (!File.Exists(filePath))
{
    Console.WriteLine("File does not exist.");
    return;
}

Disassembler disassembler = new();
disassembler.ProcessFile(filePath);

Console.ReadKey();