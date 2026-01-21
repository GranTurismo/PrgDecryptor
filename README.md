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
;BIP Version: 05.07.00
;Revision Number: 2.0
;Last Changed: Fri Mar 26 10:18:32 2004
;By: BMW EA-33 Muellerwiebus, BMW TI-431 Schiefer, BMW TI-431 Schall
;Package Version: 00000000

;ECU:MS 43.0 fuer M54 mit EWS 3
;ORIGIN:BMW TI-431 Schaller
;REVISION:2.00
;AUTHOR:BMW EA-33 Muellerwiebus, BMW TI-431 Schiefer, BMW TI-431 Schaller
;ECUCOMMENT:

TBEG "FORTTEXTE"
HEAD "ORT", "ORTTEXT", "UW_1", "UW_2", "UW_3", "UW_4"
LINE "0x01", "Zuendung Zyl. 2", "0x24", "0x1C", "0x62", "0x63"
LINE "0x02", "Zuendung Zyl. 4", "0x24", "0x1C", "0x66", "0x67"
...
TEND

INFO#
;JOBNAME:INFO
;JOBCOMMENT:Information SGBD
;RESULT:ECU
;RESULTTYPE:string
;RESULTCOMMENT:Steuergerät im Klartext
;RESULT:ORIGIN
;RESULTTYPE:string
;RESULTCOMMENT:Steuergeräte-Verantwortlicher
...
                    clear      S1
                    move       S1,"MS 43.0 fuer M54 mit EWS 3"
                    push       #$1.L
                    ergs       "ECU",S1
                    pop        L0
                    clear      S1
                    move       S1,"BMW TI-431 Schaller"
                    push       #$1.L
                    ergs       "ORIGIN",S1
                    pop        L0
...
                    eoj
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
