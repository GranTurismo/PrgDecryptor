using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Collections.Generic;

namespace PrgDecryptor
{
    enum OpAddrMode : byte
    {
        None = 0,
        RegS = 1,
        RegAB = 2,
        RegI = 3,
        RegL = 4,
        Imm8 = 5,
        Imm16 = 6,
        Imm32 = 7,
        ImmStr = 8,
        IdxImm = 9,
        IdxReg = 10,
        IdxRegImm = 11,
        IdxImmLenImm = 12,
        IdxImmLenReg = 13,
        IdxRegLenImm = 14,
        IdxRegLenReg = 15
    }

    class OpArg { public byte oa; public string name; public OpArg(byte oa, string name) { this.oa = oa; this.name = name; } }
    class OpCode { public byte oc; public string pneumonic; public bool arg0IsNearAddress; public OpCode(byte oc, string pneumonic, bool arg0IsNearAddress = false) { this.oc = oc; this.pneumonic = pneumonic; this.arg0IsNearAddress = arg0IsNearAddress; } }

    class Program
    {
        static List<OpArg> oaList = new List<OpArg>
        {
            new OpArg(0x00, "B0"), new OpArg(0x01, "B1"), new OpArg(0x02, "B2"), new OpArg(0x03, "B3"),
            new OpArg(0x04, "B4"), new OpArg(0x05, "B5"), new OpArg(0x06, "B6"), new OpArg(0x07, "B7"),
            new OpArg(0x08, "B8"), new OpArg(0x09, "B9"), new OpArg(0x0A, "BA"), new OpArg(0x0B, "BB"),
            new OpArg(0x0C, "BC"), new OpArg(0x0D, "BD"), new OpArg(0x0E, "BE"), new OpArg(0x0F, "BF"),
            new OpArg(0x10, "I0"), new OpArg(0x11, "I1"), new OpArg(0x12, "I2"), new OpArg(0x13, "I3"),
            new OpArg(0x14, "I4"), new OpArg(0x15, "I5"), new OpArg(0x16, "I6"), new OpArg(0x17, "I7"),
            new OpArg(0x18, "L0"), new OpArg(0x19, "L1"), new OpArg(0x1A, "L2"), new OpArg(0x1B, "L3"),
            new OpArg(0x1C, "S0"), new OpArg(0x1D, "S1"), new OpArg(0x1E, "S2"), new OpArg(0x1F, "S3"),
            new OpArg(0x20, "S4"), new OpArg(0x21, "S5"), new OpArg(0x22, "S6"), new OpArg(0x23, "S7"),
            new OpArg(0x24, "F0"), new OpArg(0x25, "F1"), new OpArg(0x26, "F2"), new OpArg(0x27, "F3"),
            new OpArg(0x28, "F4"), new OpArg(0x29, "F5"), new OpArg(0x2A, "F6"), new OpArg(0x2B, "F7"),
            new OpArg(0x2C, "S8"), new OpArg(0x2D, "S9"), new OpArg(0x2E, "SA"), new OpArg(0x2F, "SB"),
            new OpArg(0x30, "SC"), new OpArg(0x31, "SD"), new OpArg(0x32, "SE"), new OpArg(0x33, "SF"),
            new OpArg(0x80, "A0"), new OpArg(0x81, "A1"), new OpArg(0x82, "A2"), new OpArg(0x83, "A3"),
            new OpArg(0x84, "A4"), new OpArg(0x85, "A5"), new OpArg(0x86, "A6"), new OpArg(0x87, "A7"),
            new OpArg(0x88, "A8"), new OpArg(0x89, "A9"), new OpArg(0x8A, "AA"), new OpArg(0x8B, "AB"),
            new OpArg(0x8C, "AC"), new OpArg(0x8D, "AD"), new OpArg(0x8E, "AE"), new OpArg(0x8F, "AF"),
            new OpArg(0x90, "I8"), new OpArg(0x91, "I9"), new OpArg(0x92, "IA"), new OpArg(0x93, "IB"),
            new OpArg(0x94, "IC"), new OpArg(0x95, "ID"), new OpArg(0x96, "IE"), new OpArg(0x97, "IF"),
            new OpArg(0x98, "L4"), new OpArg(0x99, "L5"), new OpArg(0x9A, "L6"), new OpArg(0x9B, "L7")
        };

        static List<OpCode> ocList = new List<OpCode>
        {
            new OpCode(0x00,"move"), new OpCode(0x01,"clear"), new OpCode(0x02,"comp"), new OpCode(0x03,"subb"),
            new OpCode(0x04,"adds"), new OpCode(0x05,"mult"), new OpCode(0x06,"divs"), new OpCode(0x07,"and"),
            new OpCode(0x08,"or"), new OpCode(0x09,"xor"), new OpCode(0x0A,"not"), new OpCode(0x0B,"jump", true),
            new OpCode(0x0C,"jtsr", true), new OpCode(0x0D,"ret"), new OpCode(0x0E,"jc", true), new OpCode(0x0F,"jae", true),
            new OpCode(0x10,"jz", true), new OpCode(0x11,"jnz", true), new OpCode(0x12,"jv", true), new OpCode(0x13,"jnv", true),
            new OpCode(0x14,"jmi", true), new OpCode(0x15,"jpl", true), new OpCode(0x16,"clrc"), new OpCode(0x17,"setc"),
            new OpCode(0x18,"asr"), new OpCode(0x19,"lsl"), new OpCode(0x1A,"lsr"), new OpCode(0x1B,"asl"),
            new OpCode(0x1C,"nop"), new OpCode(0x1D,"eoj"), new OpCode(0x1E,"push"), new OpCode(0x1F,"pop"),
            new OpCode(0x20,"scmp"), new OpCode(0x21,"scat"), new OpCode(0x22,"scut"), new OpCode(0x23,"slen"),
            new OpCode(0x24,"spaste"), new OpCode(0x25,"serase"), new OpCode(0x26,"xconnect"), new OpCode(0x27,"xhangup"),
            new OpCode(0x28,"xsetpar"), new OpCode(0x29,"xawlen"), new OpCode(0x2A,"xsend"), new OpCode(0x2B,"xsendf"),
            new OpCode(0x2C,"xrequf"), new OpCode(0x2D,"xstopf"), new OpCode(0x2E,"xkeyb"), new OpCode(0x2F,"xstate"),
            new OpCode(0x30,"xboot"), new OpCode(0x31,"xreset"), new OpCode(0x32,"xtype"), new OpCode(0x33,"xvers"),
            new OpCode(0x34,"ergb"), new OpCode(0x35,"ergw"), new OpCode(0x36,"ergd"), new OpCode(0x37,"ergi"),
            new OpCode(0x38,"ergr"), new OpCode(0x39,"ergs"), new OpCode(0x3A,"a2flt"), new OpCode(0x3B,"fadd"),
            new OpCode(0x3C,"fsub"), new OpCode(0x3D,"fmul"), new OpCode(0x3E,"fdiv"), new OpCode(0x3F,"ergy"),
            new OpCode(0x40,"enewset"), new OpCode(0x41,"etag", true), new OpCode(0x42,"xreps"), new OpCode(0x43,"gettmr"),
            new OpCode(0x44,"settmr"), new OpCode(0x45,"sett"), new OpCode(0x46,"clrt"), new OpCode(0x47,"jt", true),
            new OpCode(0x48,"jnt", true), new OpCode(0x49,"addc"), new OpCode(0x4A,"subc"), new OpCode(0x4B,"break"),
            new OpCode(0x4C,"clrv"), new OpCode(0x4D,"eerr"), new OpCode(0x4E,"popf"), new OpCode(0x4F,"pushf"),
            new OpCode(0x50,"atsp"), new OpCode(0x51,"swap"), new OpCode(0x52,"setspc"), new OpCode(0x53,"srevrs"),
            new OpCode(0x54,"stoken"), new OpCode(0x55,"parb"), new OpCode(0x56,"parw"), new OpCode(0x57,"parl"),
            new OpCode(0x58,"pars"), new OpCode(0x59,"fclose"), new OpCode(0x5A,"jg", true), new OpCode(0x5B,"jge", true),
            new OpCode(0x5C,"jl", true), new OpCode(0x5D,"jle", true), new OpCode(0x5E,"ja", true), new OpCode(0x5F,"jbe", true),
            new OpCode(0x60,"fopen"), new OpCode(0x61,"fread"), new OpCode(0x62,"freadln"), new OpCode(0x63,"fseek"),
            new OpCode(0x64,"fseekln"), new OpCode(0x65,"ftell"), new OpCode(0x66,"ftellln"), new OpCode(0x67,"a2fix"),
            new OpCode(0x68,"fix2flt"), new OpCode(0x69,"parr"), new OpCode(0x6A,"test"), new OpCode(0x6B,"wait"),
            new OpCode(0x6C,"date"), new OpCode(0x6D,"time"), new OpCode(0x6E,"xbatt"), new OpCode(0x6F,"tosp"),
            new OpCode(0x70,"xdownl"), new OpCode(0x71,"xgetport"), new OpCode(0x72,"xignit"), new OpCode(0x73,"xloopt"),
            new OpCode(0x74,"xprog"), new OpCode(0x75,"xraw"), new OpCode(0x76,"xsetport"), new OpCode(0x77,"xsireset"),
            new OpCode(0x78,"xstoptr"), new OpCode(0x79,"fix2hex"), new OpCode(0x7A,"fix2dez"), new OpCode(0x7B,"tabset"),
            new OpCode(0x7C,"tabseek"), new OpCode(0x7D,"tabget"), new OpCode(0x7E,"strcat"), new OpCode(0x7F,"pary"),
            new OpCode(0x80,"parn"), new OpCode(0x81,"ergc"), new OpCode(0x82,"ergl"), new OpCode(0x83,"tabline"),
            new OpCode(0x84,"xsendr"), new OpCode(0x85,"xrecv"), new OpCode(0x86,"xinfo"), new OpCode(0x87,"flt2a"),
            new OpCode(0x88,"setflt"), new OpCode(0x89,"cfgig"), new OpCode(0x8A,"cfgsg"), new OpCode(0x8B,"cfgis"),
            new OpCode(0x8C,"a2y"), new OpCode(0x8D,"xparraw"), new OpCode(0x8E,"hex2y"), new OpCode(0x8F,"strcmp"),
            new OpCode(0x90,"strlen"), new OpCode(0x91,"y2bcd"), new OpCode(0x92,"y2hex"), new OpCode(0x93,"shmset"),
            new OpCode(0x94,"shmget"), new OpCode(0x95,"ergsysi"), new OpCode(0x96,"flt2fix"), new OpCode(0x97,"iupdate"),
            new OpCode(0x98,"irange"), new OpCode(0x99,"iincpos"), new OpCode(0x9A,"tabseeku"), new OpCode(0x9B,"flt2y4"),
            new OpCode(0x9C,"flt2y8"), new OpCode(0x9D,"y42flt"), new OpCode(0x9E,"y82flt"), new OpCode(0x9F,"plink"),
            new OpCode(0xA0,"pcall"), new OpCode(0xA1,"fcomp"), new OpCode(0xA2,"plinkv"), new OpCode(0xA3,"ppush"),
            new OpCode(0xA4,"ppop"), new OpCode(0xA5,"ppushflt"), new OpCode(0xA6,"ppopflt"), new OpCode(0xA7,"ppushy"),
            new OpCode(0xA8,"ppopy"), new OpCode(0xA9,"pjtsr"), new OpCode(0xAA,"tabsetex"), new OpCode(0xAB,"ufix2dez"),
            new OpCode(0xAC,"generr"), new OpCode(0xAD,"ticks"), new OpCode(0xAE,"waitex"), new OpCode(0xAF,"xopen"),
            new OpCode(0xB0,"xclose"), new OpCode(0xB1,"xcloseex"), new OpCode(0xB2,"xswitch"), new OpCode(0xB3,"xsendex"),
            new OpCode(0xB4,"xrecvex"), new OpCode(0xB5,"ssize"), new OpCode(0xB6,"tabcols"), new OpCode(0xB7,"tabrows"),
            new OpCode(0x0E,"jb", true), new OpCode(0x0F,"jnc", true)
        };

        static Dictionary<string, List<string>> comments = new Dictionary<string, List<string>>();
        static StreamWriter output = null!;

        static bool IsPrintable(byte b) => b == 9 || b == 10 || b == 13 || (b >= 32 && b < 127);

        static void ReadAndDecryptBytes(FileStream fs, byte[] buffer, int offset, int count)
        {
            int read = fs.Read(buffer, offset, count);
            if (read != count) throw new EndOfStreamException("Failed to read required bytes from file.");
            for (int i = offset; i < offset + count; i++) buffer[i] ^= 0xF7;
        }

        static int ReadInt32Raw(FileStream fs)
        {
            byte[] b = new byte[4];
            int r = fs.Read(b, 0, 4);
            if (r != 4) throw new EndOfStreamException();
            return b[0] | (b[1] << 8) | (b[2] << 16) | (b[3] << 24);
        }

        static int GetInt32(byte[] buffer, int offset)
        {
            return buffer[offset] | (buffer[offset + 1] << 8) | (buffer[offset + 2] << 16) | (buffer[offset + 3] << 24);
        }

        static int GetInt16(byte[] buffer, int offset)
        {
            return buffer[offset] | (buffer[offset + 1] << 8);
        }

        static string DisassembleOpArg(FileStream fs, OpAddrMode mode)
        {
            switch (mode)
            {
                case OpAddrMode.None: return "";
                case OpAddrMode.RegS:
                case OpAddrMode.RegAB:
                case OpAddrMode.RegI:
                case OpAddrMode.RegL:
                    {
                        byte[] b = new byte[1];
                        ReadAndDecryptBytes(fs, b, 0, 1);
                        byte reg = b[0];
                        OpArg? it = oaList.FirstOrDefault(o => o.oa == reg);
                        if (it != null) return it.name; else throw new Exception("Unknown register operand");
                    }
                case OpAddrMode.Imm8:
                    {
                        byte[] b = new byte[1]; ReadAndDecryptBytes(fs, b, 0, 1); byte val = b[0];
                        if (IsPrintable(val))
                        {
                            string v = val == '\t' ? "\\t" : val == '\r' ? "\\r" : val == '\n' ? "\\n" : ((char)val).ToString();
                            return "#'" + v + "'";
                        }
                        else return "#$" + val.ToString("X") + ".B";
                    }
                case OpAddrMode.Imm16:
                    {
                        byte[] buf = new byte[2]; ReadAndDecryptBytes(fs, buf, 0, 2);
                        int val = buf[0] | (buf[1] << 8);
                        return "#$" + val.ToString("X") + ".I";
                    }
                case OpAddrMode.Imm32:
                    {
                        byte[] buf = new byte[4]; ReadAndDecryptBytes(fs, buf, 0, 4);
                        int val = buf[0] | (buf[1] << 8) | (buf[2] << 16) | (buf[3] << 24);
                        return "#$" + ((uint)val).ToString("X") + ".L";
                    }
                case OpAddrMode.ImmStr:
                    {
                        byte[] buf = new byte[2]; ReadAndDecryptBytes(fs, buf, 0, 2);
                        int slen = buf[0] | (buf[1] << 8);
                        byte[] strBuf = new byte[slen];
                        if (slen > 0) ReadAndDecryptBytes(fs, strBuf, 0, slen);
                        bool printable = true;
                        for (int i = 0; i < slen - 1; i++) if (!IsPrintable(strBuf[i])) { printable = false; break; }
                        if (printable && slen > 0 && strBuf[slen - 1] == 0)
                        {
                            return "\"" + Encoding.ASCII.GetString(strBuf, 0, slen - 1) + "\"";
                        }
                        else
                        {
                            var sb = new StringBuilder(); sb.Append("{");
                            for (int i = 0; i < slen; i++) sb.Append("$" + strBuf[i].ToString("X2") + ".B,");
                            if (sb.Length > 1) sb.Length--; sb.Append('}');
                            return sb.ToString();
                        }
                    }
                case OpAddrMode.IdxImm:
                    {
                        byte[] buf = new byte[3]; ReadAndDecryptBytes(fs, buf, 0, 3);
                        byte reg = buf[0]; int idx = buf[1] | (buf[2] << 8);
                        OpArg? it = oaList.FirstOrDefault(o => o.oa == reg);
                        if (it == null) throw new Exception("Unknown register in IdxImm");
                        return it.name + "[#$" + idx.ToString("X") + "]";
                    }
                case OpAddrMode.IdxReg:
                    {
                        byte[] buf = new byte[2]; ReadAndDecryptBytes(fs, buf, 0, 2);
                        byte r0 = buf[0], r1 = buf[1];
                        OpArg? it0 = oaList.FirstOrDefault(o => o.oa == r0); OpArg? it1 = oaList.FirstOrDefault(o => o.oa == r1);
                        if (it0 == null || it1 == null) throw new Exception("Unknown register in IdxReg");
                        return it0.name + "[" + it1.name + "]";
                    }
                case OpAddrMode.IdxRegImm:
                    {
                        byte[] buf = new byte[4]; ReadAndDecryptBytes(fs, buf, 0, 4);
                        byte r0 = buf[0], r1 = buf[1]; int inc = buf[2] | (buf[3] << 8);
                        OpArg? it0 = oaList.FirstOrDefault(o => o.oa == r0); OpArg? it1 = oaList.FirstOrDefault(o => o.oa == r1);
                        if (it0 == null || it1 == null) throw new Exception("Unknown register in IdxRegImm");
                        return it0.name + "[" + it1.name + ",#$" + inc.ToString("X") + "]";
                    }
                case OpAddrMode.IdxImmLenImm:
                    {
                        byte[] buf = new byte[5]; ReadAndDecryptBytes(fs, buf, 0, 5);
                        byte reg = buf[0]; int idx = buf[1] | (buf[2] << 8); int len = buf[3] | (buf[4] << 8);
                        OpArg? it = oaList.FirstOrDefault(o => o.oa == reg); if (it == null) throw new Exception("Unknown register in IdxImmLenImm");
                        return it.name + "[#$" + idx.ToString("X") + "]#$" + len;
                    }
                case OpAddrMode.IdxImmLenReg:
                    {
                        byte[] buf = new byte[4]; ReadAndDecryptBytes(fs, buf, 0, 4);
                        byte reg = buf[0]; int idx = buf[1] | (buf[2] << 8); byte regLen = buf[3];
                        OpArg? it = oaList.FirstOrDefault(o => o.oa == reg); OpArg? itLen = oaList.FirstOrDefault(o => o.oa == regLen);
                        if (it == null || itLen == null) throw new Exception("Unknown register in IdxImmLenReg");
                        return it.name + "[#$" + idx.ToString("X") + "]" + itLen.name;
                    }
                case OpAddrMode.IdxRegLenImm:
                    {
                        byte[] buf = new byte[4]; ReadAndDecryptBytes(fs, buf, 0, 4);
                        byte reg = buf[0], regIdx = buf[1]; int len = buf[2] | (buf[3] << 8);
                        OpArg? it = oaList.FirstOrDefault(o => o.oa == reg); OpArg? itIdx = oaList.FirstOrDefault(o => o.oa == regIdx);
                        if (it == null || itIdx == null) throw new Exception("Unknown register in IdxRegLenImm");
                        return it.name + "[" + itIdx.name + "]#$" + len.ToString("X");
                    }
                case OpAddrMode.IdxRegLenReg:
                    {
                        byte[] buf = new byte[3]; ReadAndDecryptBytes(fs, buf, 0, 3);
                        byte reg = buf[0], regIdx = buf[1], regLen = buf[2];
                        OpArg? it = oaList.FirstOrDefault(o => o.oa == reg); OpArg? itIdx = oaList.FirstOrDefault(o => o.oa == regIdx); OpArg? itLen = oaList.FirstOrDefault(o => o.oa == regLen);
                        if (it == null || itIdx == null || itLen == null) throw new Exception("Unknown register in IdxRegLenReg");
                        return it.name + "[" + itIdx.name + "]" + itLen.name;
                    }
                default: throw new Exception("Unsupported OpAddrMode");
            }
        }

        static void DisassembleJob(FileStream fs, int jobAddress)
        {
            fs.Seek(jobAddress, SeekOrigin.Begin);
            bool foundFirstEoj = false;
            var lines = new SortedDictionary<int, string>();
            var labelSet = new HashSet<int>();

            while (true)
            {
                int address = (int)fs.Position;
                byte[] buf = new byte[2]; ReadAndDecryptBytes(fs, buf, 0, 2);
                byte opCodeVal = buf[0]; byte opAddrMode = buf[1];
                int opAddrMode0 = (opAddrMode & 0xF0) >> 4; int opAddrMode1 = (opAddrMode & 0x0F);
                OpCode? oc = ocList.FirstOrDefault(x => x.oc == opCodeVal); if (oc == null) throw new Exception("Unknown OpCode");
                string arg0 = DisassembleOpArg(fs, (OpAddrMode)opAddrMode0);
                string arg1 = DisassembleOpArg(fs, (OpAddrMode)opAddrMode1);

                if (oc.arg0IsNearAddress && opAddrMode0 == (int)OpAddrMode.Imm32)
                {
                    int currentPos = (int)fs.Position;
                    if (arg0.Length >= 4 && arg0.StartsWith("#$"))
                    {
                        string hexStr = arg0.Substring(2, arg0.Length - 4);
                        uint offsetVal = Convert.ToUInt32(hexStr, 16);
                        int labelAddress = currentPos + (int)offsetVal;
                        labelSet.Add(labelAddress);
                        arg0 = "__" + labelAddress.ToString("X8");
                    }
                }

                string line;
                if (!string.IsNullOrEmpty(arg0))
                {
                    if (!string.IsNullOrEmpty(arg1)) line = string.Format("{0,-10} {1},{2}", oc.pneumonic, arg0, arg1);
                    else line = string.Format("{0,-10} {1}", oc.pneumonic, arg0);
                }
                else line = oc.pneumonic;

                lines[address] = line;

                if (opCodeVal == 0x1D)
                {
                    if (foundFirstEoj) break; foundFirstEoj = true;
                }
                else foundFirstEoj = false;
            }

            foreach (var pair in lines)
            {
                int addr = pair.Key;
                if (labelSet.Contains(addr))
                {
                    output.WriteLine("__" + addr.ToString("X8") + ": " + pair.Value);
                }
                else output.WriteLine("".PadLeft(20) + pair.Value);
            }
        }

        static void DumpInfo(FileStream fs, byte[] buffer)
        {
            int infoOffset = GetInt32(buffer, 0x94);
            fs.Seek(infoOffset, SeekOrigin.Begin);
            byte[] infoBuffer = new byte[0x6C]; ReadAndDecryptBytes(fs, infoBuffer, 0, infoBuffer.Length);
            output.WriteLine($";BIP Version: {infoBuffer[2]:X2}.{infoBuffer[1]:X2}.{infoBuffer[0]:X2}");
            int rev1 = infoBuffer[0x06] | (infoBuffer[0x07] << 8); int rev2 = infoBuffer[0x04] | (infoBuffer[0x05] << 8);
            output.WriteLine($";Revision Number: {rev1}.{rev2}");
            string lastChanged = Encoding.ASCII.GetString(infoBuffer, 0x48, 0x24).TrimEnd('\0'); output.WriteLine($";Last Changed: {lastChanged}");
            string by = Encoding.ASCII.GetString(infoBuffer, 0x08, 0x40).TrimEnd('\0'); output.WriteLine($";By: {by}");
            uint pkgVersion = (uint)(infoBuffer[0x68] | (infoBuffer[0x69] << 8) | (infoBuffer[0x6A] << 16) | (infoBuffer[0x6B] << 24));
            output.WriteLine($";Package Version: {pkgVersion:X8}"); output.WriteLine();
        }

        static void DumpDescription(FileStream fs, byte[] buffer)
        {
            int startOffset = GetInt32(buffer, 0x90);
            if (startOffset == -1) return;
            fs.Seek(startOffset, SeekOrigin.Begin);
            int numBytes = ReadInt32Raw(fs);
            var recordBuffer = new List<byte>();
            string previousJobName = "";
            var commentList = new List<string>();
            for (int i = 0; i < numBytes; i++)
            {
                byte b = 0;
                byte[] tmp = new byte[1]; ReadAndDecryptBytes(fs, tmp, 0, 1); b = tmp[0];
                recordBuffer.Add(b);
                if (recordBuffer.Count >= 1098) recordBuffer.Add(10);
                if (recordBuffer[recordBuffer.Count - 1] == 10)
                {
                    int len = recordBuffer.Count - 1;
                    string comment = Encoding.ASCII.GetString(recordBuffer.ToArray(), 0, len);
                    if (comment.StartsWith("JOBNAME:"))
                    {
                        comments[previousJobName] = new List<string>(commentList);
                        commentList.Clear();
                        previousJobName = comment.Substring(8);
                    }
                    commentList.Add(comment);
                    recordBuffer.Clear();
                }
            }
            comments[previousJobName] = new List<string>(commentList);
            if (comments.ContainsKey(""))
            {
                foreach (var c in comments[""]) output.WriteLine(";" + c);
                output.WriteLine();
            }
        }

        static void DumpUses(FileStream fs, byte[] buffer)
        {
            int usesOffset = GetInt32(buffer, 0x7C);
            fs.Seek(usesOffset, SeekOrigin.Begin);
            int usesCount = ReadInt32Raw(fs);
            for (int i = 0; i < usesCount; i++)
            {
                byte[] usesBuffer = new byte[0x100]; ReadAndDecryptBytes(fs, usesBuffer, 0, usesBuffer.Length);
                string usesStr = Encoding.ASCII.GetString(usesBuffer).TrimEnd('\0');
                output.WriteLine($";Uses: {usesStr}");
            }
            output.WriteLine();
        }

        static void DumpSsize(FileStream fs, byte[] buffer)
        {
            int ssize = GetInt32(buffer, 0x18);
            if (ssize != 0) { output.WriteLine($"#SSIZE {ssize}"); output.WriteLine(); }
        }

        static void DumpTables(FileStream fs, byte[] buffer)
        {
            int tableOffset = GetInt32(buffer, 0x84);
            fs.Seek(tableOffset, SeekOrigin.Begin);
            byte[] tableCountBuf = new byte[4]; ReadAndDecryptBytes(fs, tableCountBuf, 0, 4);
            int tableCount = tableCountBuf[0] | (tableCountBuf[1] << 8) | (tableCountBuf[2] << 16) | (tableCountBuf[3] << 24);
            for (int i = 0; i < tableCount; i++)
            {
                byte[] tableBuffer = new byte[0x50]; ReadAndDecryptBytes(fs, tableBuffer, 0, tableBuffer.Length);
                string name = Encoding.ASCII.GetString(tableBuffer, 0, 0x40).TrimEnd('\0');
                int tableColumnOffset = tableBuffer[0x40] | (tableBuffer[0x41] << 8) | (tableBuffer[0x42] << 16) | (tableBuffer[0x43] << 24);
                int tableColumnCount = tableBuffer[0x48] | (tableBuffer[0x49] << 8) | (tableBuffer[0x4A] << 16) | (tableBuffer[0x4B] << 24);
                int tableRowCount = tableBuffer[0x4C] | (tableBuffer[0x4D] << 8) | (tableBuffer[0x4E] << 16) | (tableBuffer[0x4F] << 24);
                output.WriteLine($"TBEG \"{name}\"");
                long savedPos = fs.Position;
                fs.Seek(tableColumnOffset, SeekOrigin.Begin);
                var sb = new StringBuilder(); sb.Append("HEAD ");
                for (int j = 0; j < tableColumnCount; j++)
                {
                    var item = new StringBuilder();
                    for (int k = 0; k < 1024; k++) { byte[] tmp = new byte[1]; ReadAndDecryptBytes(fs, tmp, 0, 1); if (tmp[0] == 0) break; item.Append((char)tmp[0]); }
                    sb.Append("\"" + item.ToString() + "\", ");
                }
                string headerLine = sb.ToString(); if (headerLine.Length >= 2) headerLine = headerLine.Substring(0, headerLine.Length - 2);
                output.WriteLine(headerLine);
                for (int j = 0; j < tableRowCount; j++)
                {
                    sb.Clear(); sb.Append("LINE ");
                    for (int k = 0; k < tableColumnCount; k++)
                    {
                        var item = new StringBuilder();
                        for (int l = 0; l < 1024; l++) { byte[] tmp = new byte[1]; ReadAndDecryptBytes(fs, tmp, 0, 1); if (tmp[0] == 0) break; item.Append((char)tmp[0]); }
                        sb.Append("\"" + item.ToString() + "\", ");
                    }
                    string lineStr = sb.ToString(); if (lineStr.Length >= 2) lineStr = lineStr.Substring(0, lineStr.Length - 2);
                    output.WriteLine(lineStr);
                }
                output.WriteLine("TEND\n");
                fs.Seek(savedPos, SeekOrigin.Begin);
            }
            output.WriteLine();
        }

        static void DumpJobs(FileStream fs, byte[] buffer)
        {
            int jobListOffset = GetInt32(buffer, 0x88);
            fs.Seek(jobListOffset, SeekOrigin.Begin);
            int numJobs = ReadInt32Raw(fs);
            for (int i = 0; i < numJobs; i++)
            {
                byte[] jobBuffer = new byte[0x44]; ReadAndDecryptBytes(fs, jobBuffer, 0, jobBuffer.Length);
                string jobNameString = Encoding.ASCII.GetString(jobBuffer, 0, 0x40).TrimEnd('\0');
                int jobAddress = jobBuffer[0x40] | (jobBuffer[0x41] << 8) | (jobBuffer[0x42] << 16) | (jobBuffer[0x43] << 24);
                output.WriteLine(jobNameString + "#");
                if (comments.TryGetValue(jobNameString, out var clist)) { foreach (var c in clist) output.WriteLine(";" + c.PadLeft(4)); output.WriteLine(";"); }
                long fsPos = fs.Position;
                DisassembleJob(fs, jobAddress);
                fs.Seek(fsPos, SeekOrigin.Begin);
                output.WriteLine(); output.WriteLine();
            }
        }

        static int ReadInt32Raw(FileStream fs, bool advance = true)
        {
            byte[] b = new byte[4]; int r = fs.Read(b, 0, 4); if (r != 4) throw new EndOfStreamException(); return b[0] | (b[1] << 8) | (b[2] << 16) | (b[3] << 24);
        }

        static int Main(string[] args)
        {
            try
            {
                string? fileArg = null;
                if (args.Length == 1)
                {
                    fileArg = args[0];
                }
                else
                {
                    Console.Write("Enter path to BEST/PRG file: ");
                    fileArg = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(fileArg)) { Console.Error.WriteLine("No file specified."); return -1; }
                }

                var inputPath = new FileInfo(fileArg!);
                if (!inputPath.Exists) { Console.Error.WriteLine($"File not found: {fileArg}"); return -1; }

                var dirName = inputPath.Directory;
                if (dirName == null) { Console.Error.WriteLine("Specify file with path name"); return -1; }

                var files = dirName.EnumerateFiles().Where(f => f.Name == inputPath.Name).ToList();
                foreach (var file in files)
                {
                    string inputFile = file.FullName;
                    string inputExtension = file.Extension;
                    string outputExtension = ".b1v";
                    if (inputExtension.Equals(".grp", StringComparison.OrdinalIgnoreCase)) outputExtension = ".b1g";
                    string outputPath = Path.Combine(file.DirectoryName ?? string.Empty, Path.GetFileNameWithoutExtension(file.Name) + outputExtension);
                    using (var outStream = new StreamWriter(outputPath, false, Encoding.ASCII))
                    {
                        output = outStream;
                        comments.Clear();
                        using (var fs = new FileStream(inputFile, FileMode.Open, FileAccess.Read))
                        {
                            byte[] buffer = new byte[0x9C]; int read = fs.Read(buffer, 0, buffer.Length); if (read != buffer.Length) throw new Exception("Failed to read header");
                            DumpInfo(fs, buffer);
                            DumpDescription(fs, buffer);
                            DumpUses(fs, buffer);
                            DumpSsize(fs, buffer);
                            DumpTables(fs, buffer);
                            DumpJobs(fs, buffer);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Error: " + ex.Message);
                return -1;
            }
            return 0;
        }
    }
}
