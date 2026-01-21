# PrgDecryptor

A professional C# tool for decrypting and disassembling BEST/PRG files, commonly used in industrial automation systems. This disassembler extracts encrypted bytecode, decrypts it using a simple XOR cipher, and converts it into human-readable assembly-like code.

## Features

- **Decryption**: Automatically decrypts file contents using XOR with 0xF7
- **Disassembly**: Converts binary opcodes into mnemonic instructions with proper operand formatting
- **Comprehensive Coverage**: Supports all documented opcodes and addressing modes for the target architecture
- **Structured Output**: Generates well-formatted disassembly files with labels, comments, and metadata
- **Metadata Extraction**: Dumps file information, descriptions, dependencies, and table structures
- **Job Disassembly**: Processes multiple jobs within a single file
- **Cross-Platform**: Built with .NET, runs on Windows, Linux, and macOS

## Requirements

- .NET 10.0 or later
- Windows/Linux/macOS operating system

## Installation

1. Clone the repository:
   ```bash
   git clone https://github.com/GranTurismo/PrgDecryptor.git
   cd PrgDecryptor
   ```

2. Build the project:
   ```bash
   dotnet build
   ```

## Usage

### Command Line

Run the disassembler with a file path as an argument:

```bash
dotnet run -- /path/to/your/file.prg
```

Or build and run the executable directly:

```bash
dotnet publish -c Release -r win-x64 --self-contained
./bin/Release/net10.0/win-x64/PrgDecryptor.exe /path/to/your/file.prg
```

### Interactive Mode

If no arguments are provided, the program will prompt for a file path:

```bash
dotnet run
Enter path to BEST/PRG file: /path/to/your/file.prg
```

## Output

The disassembler generates output files in the same directory as the input:

- `.prg` files → `.b1v` files
- `.grp` files → `.b1g` files

Output includes:
- File metadata (version, revision, last changed, author)
- Global comments and descriptions
- Dependency information
- Table definitions with headers and data
- Disassembled code for each job with proper labels and formatting

## Example Output

```
;BIP Version: 01.02.03
;Revision Number: 123.456
;Last Changed: 2023-12-01
;By: John Doe
;Package Version: 00012345

;Uses: Library1
;Uses: Library2

#SSIZE 1024

TBEG "Table1"
HEAD "Column1", "Column2"
LINE "Data1", "Data2"
TEND

JobName#
;   Comment line 1
;   Comment line 2
;
__00001234: move    A0,#$1234.L
            jump    __00001238
__00001238: ret
```

## Architecture

The disassembler handles the following components:

- **Opcodes**: 170+ instruction mnemonics
- **Operands**: 60+ register definitions
- **Addressing Modes**: Immediate, register, indexed, and string modes
- **Control Flow**: Automatic label generation for jumps and calls

## Contributing

Contributions are welcome! Please:

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests if applicable
5. Submit a pull request

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## Disclaimer

This tool is provided for educational and reverse engineering purposes. Ensure you have proper authorization before disassembling proprietary files.
