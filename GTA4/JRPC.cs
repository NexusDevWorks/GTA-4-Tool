using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using XDevkit;

public static class JRPC
{

    public enum LEDState
    {
        OFF = 0,
        RED = 8,
        GREEN = 128,
        ORANGE = 136
    }

    public enum TemperatureType
    {
        CPU,
        GPU,
        EDRAM,
        MotherBoard
    }

    public enum ThreadType
    {
        System,
        Title
    }

    private static readonly uint Void = 0u;

    private static readonly uint Int = 1u;

    private static readonly uint String = 2u;

    private static readonly uint Float = 3u;

    private static readonly uint Byte = 4u;

    private static readonly uint IntArray = 5u;

    private static readonly uint FloatArray = 6u;

    private static readonly uint ByteArray = 7u;

    private static readonly uint Uint64 = 8u;

    private static readonly uint Uint64Array = 9u;

    private static uint connectionId;

    public static readonly uint JRPCVersion = 2u;

    private static Dictionary<Type, int> ValueTypeSizeMap = new Dictionary<Type, int>
    {
        {
            typeof(bool),
            4
        },
        {
            typeof(byte),
            1
        },
        {
            typeof(short),
            2
        },
        {
            typeof(int),
            4
        },
        {
            typeof(long),
            8
        },
        {
            typeof(ushort),
            2
        },
        {
            typeof(uint),
            4
        },
        {
            typeof(ulong),
            8
        },
        {
            typeof(float),
            4
        },
        {
            typeof(double),
            8
        }
    };

    private static Dictionary<Type, int> StructPrimitiveSizeMap = new Dictionary<Type, int>();

    private static HashSet<Type> ValidReturnTypes = new HashSet<Type>
    {
        typeof(void),
        typeof(bool),
        typeof(byte),
        typeof(short),
        typeof(int),
        typeof(long),
        typeof(ushort),
        typeof(uint),
        typeof(ulong),
        typeof(float),
        typeof(double),
        typeof(string),
        typeof(bool[]),
        typeof(byte[]),
        typeof(short[]),
        typeof(int[]),
        typeof(long[]),
        typeof(ushort[]),
        typeof(uint[]),
        typeof(ulong[]),
        typeof(float[]),
        typeof(double[]),
        typeof(string[])
    };

    public static string ToHexString(this string String)
    {
        string text = "";
        for (int i = 0; i < String.Length; i++)
        {
            text += ((byte)String[i]).ToString("X2");
        }

        return text;
    }
    public static void WriteBytes(this IXboxConsole xbCon, uint offset, byte[] memory)
    {
        xbCon.SetMemory(offset, memory);
    }
    public static void Push(this byte[] InArray, out byte[] OutArray, byte Value)
    {
        OutArray = new byte[InArray.Length + 1];
        InArray.CopyTo(OutArray, 0);
        OutArray[InArray.Length] = Value;
    }
    public static byte[] ToByteArray(this string String)
    {
        byte[] array = new byte[String.Length + 1];
        for (int i = 0; i < String.Length; i++)
        {
            array[i] = (byte)String[i];
        }

        return array;
    }

    public static int find(this string String, string _Ptr)
    {
        if (_Ptr.Length == 0 || String.Length == 0)
        {
            return -1;
        }

        for (int i = 0; i < String.Length; i++)
        {
            if (String[i] != _Ptr[0])
            {
                continue;
            }

            bool flag = true;
            for (int j = 0; j < _Ptr.Length; j++)
            {
                if (String[i + j] != _Ptr[j])
                {
                    flag = false;
                }
            }

            if (flag)
            {
                return i;
            }
        }

        return -1;
    }

    public static bool Connect(this IXboxConsole console, out IXboxConsole Console, string XboxNameOrIP = "default")
    {
        if (XboxNameOrIP == "default")
        {
            XboxNameOrIP = ((IXboxManager)new XboxManagerClass()).DefaultConsole;
        }

        IXboxConsole xboxConsole = ((IXboxManager)new XboxManagerClass()).OpenConsole(XboxNameOrIP);
        int num = 0;
        bool flag = false;
        while (!flag)
        {
            try
            {
                connectionId = xboxConsole.OpenConnection(null);
                flag = true;
            }
            catch (COMException ex)
            {
                if (ex.ErrorCode == UIntToInt(2195325184u))
                {
                    if (num >= 3)
                    {
                        Console = xboxConsole;
                        return false;
                    }

                    num++;
                    Thread.Sleep(100);
                    continue;
                }

                Console = xboxConsole;
                return false;
            }
        }

        Console = xboxConsole;
        return true;
    }
    public static async Task<string> SendTextCommandV2(string text)
    {
        string response = await Task.Run(() =>
        {
            return string.Empty;
        });

        return response;
    }

    public static string XboxIP(this IXboxConsole console)
    {
        byte[] bytes = BitConverter.GetBytes(console.IPAddress);
        Array.Reverse(bytes);
        return new IPAddress(bytes).ToString();
    }

    internal static ulong ConvertToUInt64(object o)
    {
        if (o is bool)
        {
            if ((bool)o)
            {
                return 1uL;
            }

            return 0uL;
        }

        if (o is byte)
        {
            return (byte)o;
        }

        if (o is short)
        {
            return (ulong)(short)o;
        }

        if (o is int)
        {
            return (ulong)(int)o;
        }

        if (o is long)
        {
            return (ulong)(long)o;
        }

        if (o is ushort)
        {
            return (ushort)o;
        }

        if (o is uint)
        {
            return (uint)o;
        }

        if (o is ulong)
        {
            return (ulong)o;
        }

        if (o is float)
        {
            return (ulong)BitConverter.DoubleToInt64Bits((float)o);
        }

        if (o is double)
        {
            return (ulong)BitConverter.DoubleToInt64Bits((double)o);
        }

        return 0uL;
    }

    internal static bool IsValidStructType(Type t)
    {
        if (!t.IsPrimitive)
        {
            return t.IsValueType;
        }

        return false;
    }

    internal static bool IsValidReturnType(Type t)
    {
        return ValidReturnTypes.Contains(t);
    }

    private static void ReverseBytes(byte[] buffer, int groupSize)
    {
        if (buffer.Length % groupSize != 0)
        {
            throw new ArgumentException("Group size must be a multiple of the buffer length", "groupSize");
        }

        for (int i = 0; i < buffer.Length; i += groupSize)
        {
            int num = i;
            int num2 = i + groupSize - 1;
            while (num < num2)
            {
                byte b = buffer[num];
                buffer[num] = buffer[num2];
                buffer[num2] = b;
                num++;
                num2--;
            }
        }
    }

    public static byte[] GetMemory(this IXboxConsole console, uint Address, uint Length)
    {
        uint BytesRead = 0u;
        byte[] array = new byte[Length];
        console.DebugTarget.GetMemory(Address, Length, array, out BytesRead);
        console.DebugTarget.InvalidateMemoryCache(ExecutablePages: true, Address, Length);
        return array;
    }

    public static sbyte ReadSByte(this IXboxConsole console, uint Address)
    {
        return (sbyte)console.GetMemory(Address, 1u)[0];
    }

    public static byte ReadByte(this IXboxConsole console, uint Address)
    {
        return console.GetMemory(Address, 1u)[0];
    }

    public static bool ReadBool(this IXboxConsole console, uint Address)
    {
        return console.GetMemory(Address, 1u)[0] != 0;
    }

    public static float ReadFloat(this IXboxConsole console, uint Address)
    {
        byte[] memory = console.GetMemory(Address, 4u);
        ReverseBytes(memory, 4);
        return BitConverter.ToSingle(memory, 0);
    }

    public static float[] ReadFloat(this IXboxConsole console, uint Address, uint ArraySize)
    {
        float[] array = new float[ArraySize];
        byte[] memory = console.GetMemory(Address, ArraySize * 4);
        ReverseBytes(memory, 4);
        for (int i = 0; i < ArraySize; i++)
        {
            array[i] = BitConverter.ToSingle(memory, i * 4);
        }

        return array;
    }

    public static short ReadInt16(this IXboxConsole console, uint Address)
    {
        byte[] memory = console.GetMemory(Address, 2u);
        ReverseBytes(memory, 2);
        return BitConverter.ToInt16(memory, 0);
    }

    public static short[] ReadInt16(this IXboxConsole console, uint Address, uint ArraySize)
    {
        short[] array = new short[ArraySize];
        byte[] memory = console.GetMemory(Address, ArraySize * 2);
        ReverseBytes(memory, 2);
        for (int i = 0; i < ArraySize; i++)
        {
            array[i] = BitConverter.ToInt16(memory, i * 2);
        }

        return array;
    }

    public static ushort ReadUInt16(this IXboxConsole console, uint Address)
    {
        byte[] memory = console.GetMemory(Address, 2u);
        ReverseBytes(memory, 2);
        return BitConverter.ToUInt16(memory, 0);
    }

    public static ushort[] ReadUInt16(this IXboxConsole console, uint Address, uint ArraySize)
    {
        ushort[] array = new ushort[ArraySize];
        byte[] memory = console.GetMemory(Address, ArraySize * 2);
        ReverseBytes(memory, 2);
        for (int i = 0; i < ArraySize; i++)
        {
            array[i] = BitConverter.ToUInt16(memory, i * 2);
        }

        return array;
    }

    public static int ReadInt32(this IXboxConsole console, uint Address)
    {
        byte[] memory = console.GetMemory(Address, 4u);
        ReverseBytes(memory, 4);
        return BitConverter.ToInt32(memory, 0);
    }

    public static int[] ReadInt32(this IXboxConsole console, uint Address, uint ArraySize)
    {
        int[] array = new int[ArraySize];
        byte[] memory = console.GetMemory(Address, ArraySize * 4);
        ReverseBytes(memory, 4);
        for (int i = 0; i < ArraySize; i++)
        {
            array[i] = BitConverter.ToInt32(memory, i * 4);
        }

        return array;
    }

    public static uint ReadUInt32(this IXboxConsole console, uint Address)
    {
        byte[] memory = console.GetMemory(Address, 4u);
        ReverseBytes(memory, 4);
        return BitConverter.ToUInt32(memory, 0);
    }

    public static uint[] ReadUInt32(this IXboxConsole console, uint Address, uint ArraySize)
    {
        uint[] array = new uint[ArraySize];
        byte[] memory = console.GetMemory(Address, ArraySize * 4);
        ReverseBytes(memory, 4);
        for (int i = 0; i < ArraySize; i++)
        {
            array[i] = BitConverter.ToUInt32(memory, i * 4);
        }

        return array;
    }

    public static long ReadInt64(this IXboxConsole console, uint Address)
    {
        byte[] memory = console.GetMemory(Address, 8u);
        ReverseBytes(memory, 8);
        return BitConverter.ToInt64(memory, 0);
    }

    public static long[] ReadInt64(this IXboxConsole console, uint Address, uint ArraySize)
    {
        long[] array = new long[ArraySize];
        byte[] memory = console.GetMemory(Address, ArraySize * 8);
        ReverseBytes(memory, 8);
        for (int i = 0; i < ArraySize; i++)
        {
            array[i] = BitConverter.ToUInt32(memory, i * 8);
        }

        return array;
    }

    public static ulong ReadUInt64(this IXboxConsole console, uint Address)
    {
        byte[] memory = console.GetMemory(Address, 8u);
        ReverseBytes(memory, 8);
        return BitConverter.ToUInt64(memory, 0);
    }

    public static ulong[] ReadUInt64(this IXboxConsole console, uint Address, uint ArraySize)
    {
        ulong[] array = new ulong[ArraySize];
        byte[] memory = console.GetMemory(Address, ArraySize * 8);
        ReverseBytes(memory, 8);
        for (int i = 0; i < ArraySize; i++)
        {
            array[i] = BitConverter.ToUInt32(memory, i * 8);
        }

        return array;
    }

    public static string ReadString(this IXboxConsole console, uint Address, uint size)
    {
        return Encoding.UTF8.GetString(console.GetMemory(Address, size));
    }

    public static void SetMemory(this IXboxConsole console, uint Address, byte[] Data)
    {
        console.DebugTarget.SetMemory(Address, (uint)Data.Length, Data, out var _);
    }

    public static void WriteSByte(this IXboxConsole console, uint Address, sbyte Value)
    {
        console.SetMemory(Address, new byte[1] { BitConverter.GetBytes(Value)[0] });
    }

    public static void WriteSByte(this IXboxConsole console, uint Address, sbyte[] Value)
    {
        byte[] OutArray = new byte[0];
        for (int i = 0; i < Value.Length; i++)
        {
            byte value = (byte)Value[i];
            OutArray.Push(out OutArray, value);
        }

        console.SetMemory(Address, OutArray);
    }

    public static void WriteByte(this IXboxConsole console, uint Address, byte Value)
    {
        console.SetMemory(Address, new byte[1] { Value });
    }

    public static void WriteByte(this IXboxConsole console, uint Address, byte[] Value)
    {
        console.SetMemory(Address, Value);
    }

    public static void WriteBool(this IXboxConsole console, uint Address, bool Value)
    {
        console.SetMemory(Address, new byte[1] { (byte)(Value ? 1u : 0u) });
    }

    public static void WriteBool(this IXboxConsole console, uint Address, bool[] Value)
    {
        byte[] OutArray = new byte[0];
        for (int i = 0; i < Value.Length; i++)
        {
            OutArray.Push(out OutArray, (byte)(Value[i] ? 1u : 0u));
        }

        console.SetMemory(Address, OutArray);
    }

    public static void WriteFloat(this IXboxConsole console, uint Address, float Value)
    {
        byte[] bytes = BitConverter.GetBytes(Value);
        Array.Reverse(bytes);
        console.SetMemory(Address, bytes);
    }

    public static void WriteFloat(this IXboxConsole console, uint Address, float[] Value)
    {
        byte[] array = new byte[Value.Length * 4];
        for (int i = 0; i < Value.Length; i++)
        {
            BitConverter.GetBytes(Value[i]).CopyTo(array, i * 4);
        }

        ReverseBytes(array, 4);
        console.SetMemory(Address, array);
    }

    public static void WriteInt16(this IXboxConsole console, uint Address, short Value)
    {
        byte[] bytes = BitConverter.GetBytes(Value);
        ReverseBytes(bytes, 2);
        console.SetMemory(Address, bytes);
    }

    public static void WriteInt16(this IXboxConsole console, uint Address, short[] Value)
    {
        byte[] array = new byte[Value.Length * 2];
        for (int i = 0; i < Value.Length; i++)
        {
            BitConverter.GetBytes(Value[i]).CopyTo(array, i * 2);
        }

        ReverseBytes(array, 2);
        console.SetMemory(Address, array);
    }

    public static void WriteUInt16(this IXboxConsole console, uint Address, ushort Value)
    {
        byte[] bytes = BitConverter.GetBytes(Value);
        ReverseBytes(bytes, 2);
        console.SetMemory(Address, bytes);
    }

    public static void WriteUInt16(this IXboxConsole console, uint Address, ushort[] Value)
    {
        byte[] array = new byte[Value.Length * 2];
        for (int i = 0; i < Value.Length; i++)
        {
            BitConverter.GetBytes(Value[i]).CopyTo(array, i * 2);
        }

        ReverseBytes(array, 2);
        console.SetMemory(Address, array);
    }

    public static void WriteInt32(this IXboxConsole console, uint Address, int Value)
    {
        byte[] bytes = BitConverter.GetBytes(Value);
        ReverseBytes(bytes, 4);
        console.SetMemory(Address, bytes);
    }

    public static void WriteInt32(this IXboxConsole console, uint Address, int[] Value)
    {
        byte[] array = new byte[Value.Length * 4];
        for (int i = 0; i < Value.Length; i++)
        {
            BitConverter.GetBytes(Value[i]).CopyTo(array, i * 4);
        }

        ReverseBytes(array, 4);
        console.SetMemory(Address, array);
    }

    public static void WriteUInt32(this IXboxConsole console, uint Address, uint Value)
    {
        byte[] bytes = BitConverter.GetBytes(Value);
        ReverseBytes(bytes, 4);
        console.SetMemory(Address, bytes);
    }

    public static void WriteUInt32(this IXboxConsole console, uint Address, uint[] Value)
    {
        byte[] array = new byte[Value.Length * 4];
        for (int i = 0; i < Value.Length; i++)
        {
            BitConverter.GetBytes(Value[i]).CopyTo(array, i * 4);
        }

        ReverseBytes(array, 4);
        console.SetMemory(Address, array);
    }

    public static void WriteInt64(this IXboxConsole console, uint Address, long Value)
    {
        byte[] bytes = BitConverter.GetBytes(Value);
        ReverseBytes(bytes, 8);
        console.SetMemory(Address, bytes);
    }

    public static void WriteInt64(this IXboxConsole console, uint Address, long[] Value)
    {
        byte[] array = new byte[Value.Length * 8];
        for (int i = 0; i < Value.Length; i++)
        {
            BitConverter.GetBytes(Value[i]).CopyTo(array, i * 8);
        }

        ReverseBytes(array, 8);
        console.SetMemory(Address, array);
    }

    public static void WriteUInt64(this IXboxConsole console, uint Address, ulong Value)
    {
        byte[] bytes = BitConverter.GetBytes(Value);
        ReverseBytes(bytes, 8);
        console.SetMemory(Address, bytes);
    }

    public static void WriteUInt64(this IXboxConsole console, uint Address, ulong[] Value)
    {
        byte[] array = new byte[Value.Length * 8];
        for (int i = 0; i < Value.Length; i++)
        {
            BitConverter.GetBytes(Value[i]).CopyTo(array, i * 8);
        }

        ReverseBytes(array, 8);
        console.SetMemory(Address, array);
    }

    public static void WriteString(this IXboxConsole console, uint Address, string String)
    {
        byte[] OutArray = new byte[0];
        for (int i = 0; i < String.Length; i++)
        {
            byte value = (byte)String[i];
            OutArray.Push(out OutArray, value);
        }

        OutArray.Push(out OutArray, 0);
        console.SetMemory(Address, OutArray);
    }

    public static uint ResolveFunction(this IXboxConsole console, string ModuleName, uint Ordinal)
    {
        string command = "consolefeatures ver=" + JRPCVersion + " type=9 params=\"A\\0\\A\\2\\" + String + "/" + ModuleName.Length + "\\" + ModuleName.ToHexString() + "\\" + Int + "\\" + Ordinal + "\\\"";
        string text = SendCommand(console, command);
        return uint.Parse(text.Substring(text.find(" ") + 1), NumberStyles.HexNumber);
    }

    public static string GetCPUKey(this IXboxConsole console)
    {
        string command = "consolefeatures ver=" + JRPCVersion + " type=10 params=\"A\\0\\A\\0\\\"";
        string text = SendCommand(console, command);
        return text.Substring(text.find(" ") + 1);
    }

    public static void ShutDownConsole(this IXboxConsole console)
    {
        try
        {
            string command = "consolefeatures ver=" + JRPCVersion + " type=11 params=\"A\\0\\A\\0\\\"";
            SendCommand(console, command);
        }
        catch
        {
        }
    }

    public static byte[] WCHAR(string String)
    {
        byte[] array = new byte[String.Length * 2 + 2];
        int num = 1;
        for (int i = 0; i < String.Length; i++)
        {
            byte b = (byte)String[i];
            array[num] = b;
            num += 2;
        }

        return array;
    }

    public static byte[] ToWCHAR(this string String)
    {
        return WCHAR(String);
    }

    public static uint GetKernalVersion(this IXboxConsole console)
    {
        string command = "consolefeatures ver=" + JRPCVersion + " type=13 params=\"A\\0\\A\\0\\\"";
        string text = SendCommand(console, command);
        return uint.Parse(text.Substring(text.find(" ") + 1));
    }

    public static void SetLeds(this IXboxConsole console, LEDState Top_Left, LEDState Top_Right, LEDState Bottom_Left, LEDState Bottom_Right)
    {
        string command = "consolefeatures ver=" + JRPCVersion + " type=14 params=\"A\\0\\A\\4\\" + Int + "\\" + (uint)Top_Left + "\\" + Int + "\\" + (uint)Top_Right + "\\" + Int + "\\" + (uint)Bottom_Left + "\\" + Int + "\\" + (uint)Bottom_Right + "\\\"";
        SendCommand(console, command);
    }

    public static uint GetTemperature(this IXboxConsole console, TemperatureType TemperatureType)
    {
        string command = "consolefeatures ver=" + JRPCVersion + " type=15 params=\"A\\0\\A\\1\\" + Int + "\\" + (int)TemperatureType + "\\\"";
        string text = SendCommand(console, command);
        return uint.Parse(text.Substring(text.find(" ") + 1), NumberStyles.HexNumber);
    }

    public static void XNotify(this IXboxConsole console, string Text)
    {
        console.XNotify(Text, 34u);
    }

    public static void XNotify(this IXboxConsole console, string Text, uint Type)
    {
        string command = "consolefeatures ver=" + JRPCVersion + " type=12 params=\"A\\0\\A\\2\\" + String + "/" + Text.Length + "\\" + Text.ToHexString() + "\\" + Int + "\\" + Type + "\\\"";
        SendCommand(console, command);
    }

    public static uint XamGetCurrentTitleId(this IXboxConsole console)
    {
        string command = "consolefeatures ver=" + JRPCVersion + " type=16 params=\"A\\0\\A\\0\\\"";
        string text = SendCommand(console, command);
        return uint.Parse(text.Substring(text.find(" ") + 1), NumberStyles.HexNumber);
    }

    public static string ConsoleType(this IXboxConsole console)
    {
        string command = "consolefeatures ver=" + JRPCVersion + " type=17 params=\"A\\0\\A\\0\\\"";
        string text = SendCommand(console, command);
        return text.Substring(text.find(" ") + 1);
    }

    public static void constantMemorySet(this IXboxConsole console, uint Address, uint Value)
    {
        constantMemorySetting(console, Address, Value, useIfValue: false, 0u, usetitleID: false, 0u);
    }

    public static void constantMemorySet(this IXboxConsole console, uint Address, uint Value, uint TitleID)
    {
        constantMemorySetting(console, Address, Value, useIfValue: false, 0u, usetitleID: true, TitleID);
    }

    public static void constantMemorySet(this IXboxConsole console, uint Address, uint Value, uint IfValue, uint TitleID)
    {
        constantMemorySetting(console, Address, Value, useIfValue: true, IfValue, usetitleID: true, TitleID);
    }

    public static void constantMemorySetting(IXboxConsole console, uint Address, uint Value, bool useIfValue, uint IfValue, bool usetitleID, uint TitleID)
    {
        string command = "consolefeatures ver=" + JRPCVersion + " type=18 params=\"A\\" + Address.ToString("X") + "\\A\\5\\" + Int + "\\" + UIntToInt(Value) + "\\" + Int + "\\" + (useIfValue ? 1 : 0) + "\\" + Int + "\\" + IfValue + "\\" + Int + "\\" + (usetitleID ? 1 : 0) + "\\" + Int + "\\" + UIntToInt(TitleID) + "\\\"";
        SendCommand(console, command);
    }

    private static uint TypeToType<T>(bool Array) where T : struct
    {
        Type typeFromHandle = typeof(T);
        if ((object)typeFromHandle == typeof(int) || (object)typeFromHandle == typeof(uint) || (object)typeFromHandle == typeof(short) || (object)typeFromHandle == typeof(ushort))
        {
            if (Array)
            {
                return IntArray;
            }

            return Int;
        }

        if ((object)typeFromHandle == typeof(string) || (object)typeFromHandle == typeof(char[]))
        {
            return String;
        }

        if ((object)typeFromHandle == typeof(float) || (object)typeFromHandle == typeof(double))
        {
            if (Array)
            {
                return FloatArray;
            }

            return Float;
        }

        if ((object)typeFromHandle == typeof(byte) || (object)typeFromHandle == typeof(char))
        {
            if (Array)
            {
                return ByteArray;
            }

            return Byte;
        }

        if ((object)typeFromHandle == typeof(ulong) || (object)typeFromHandle == typeof(long))
        {
            if (Array)
            {
                return Uint64Array;
            }

            return Uint64;
        }

        return Uint64;
    }

    public static T Call<T>(this IXboxConsole console, uint Address, params object[] Arguments) where T : struct
    {
        return (T)CallArgs(console, SystemThread: true, TypeToType<T>(Array: false), typeof(T), null, 0, Address, 0u, Arguments);
    }

    public static T Call<T>(this IXboxConsole console, string module, int ordinal, params object[] Arguments) where T : struct
    {
        return (T)CallArgs(console, SystemThread: true, TypeToType<T>(Array: false), typeof(T), module, ordinal, 0u, 0u, Arguments);
    }

    public static T Call<T>(this IXboxConsole console, ThreadType Type, uint Address, params object[] Arguments) where T : struct
    {
        return (T)CallArgs(console, Type == ThreadType.System, TypeToType<T>(Array: false), typeof(T), null, 0, Address, 0u, Arguments);
    }

    public static T Call<T>(this IXboxConsole console, ThreadType Type, string module, int ordinal, params object[] Arguments) where T : struct
    {
        return (T)CallArgs(console, Type == ThreadType.System, TypeToType<T>(Array: false), typeof(T), module, ordinal, 0u, 0u, Arguments);
    }

    public static void CallVoid(this IXboxConsole console, uint Address, params object[] Arguments)
    {
        CallArgs(console, SystemThread: true, Void, typeof(void), null, 0, Address, 0u, Arguments);
    }

    public static void CallVoid(this IXboxConsole console, string module, int ordinal, params object[] Arguments)
    {
        CallArgs(console, SystemThread: true, Void, typeof(void), module, ordinal, 0u, 0u, Arguments);
    }

    public static void CallVoid(this IXboxConsole console, ThreadType Type, uint Address, params object[] Arguments)
    {
        CallArgs(console, Type == ThreadType.System, Void, typeof(void), null, 0, Address, 0u, Arguments);
    }

    public static void CallVoid(this IXboxConsole console, ThreadType Type, string module, int ordinal, params object[] Arguments)
    {
        CallArgs(console, Type == ThreadType.System, Void, typeof(void), module, ordinal, 0u, 0u, Arguments);
    }

    private static T[] ArrayReturn<T>(this IXboxConsole console, uint Address, uint Size)
    {
        if (Size == 0)
        {
            return new T[1];
        }

        Type typeFromHandle = typeof(T);
        object obj = new object();
        if ((object)typeFromHandle == typeof(short))
        {
            obj = console.ReadInt16(Address, Size);
        }

        if ((object)typeFromHandle == typeof(ushort))
        {
            obj = console.ReadUInt16(Address, Size);
        }

        if ((object)typeFromHandle == typeof(int))
        {
            obj = console.ReadInt32(Address, Size);
        }

        if ((object)typeFromHandle == typeof(uint))
        {
            obj = console.ReadUInt32(Address, Size);
        }

        if ((object)typeFromHandle == typeof(long))
        {
            obj = console.ReadInt64(Address, Size);
        }

        if ((object)typeFromHandle == typeof(ulong))
        {
            obj = console.ReadUInt64(Address, Size);
        }

        if ((object)typeFromHandle == typeof(float))
        {
            obj = console.ReadFloat(Address, Size);
        }

        if ((object)typeFromHandle == typeof(byte))
        {
            obj = console.GetMemory(Address, Size);
        }

        return (T[])obj;
    }

    public static T[] CallArray<T>(this IXboxConsole console, uint Address, uint ArraySize, params object[] Arguments) where T : struct
    {
        if (ArraySize == 0)
        {
            return new T[1];
        }

        return (T[])CallArgs(console, SystemThread: true, TypeToType<T>(Array: true), typeof(T), null, 0, Address, ArraySize, Arguments);
    }

    public static T[] CallArray<T>(this IXboxConsole console, string module, int ordinal, uint ArraySize, params object[] Arguments) where T : struct
    {
        if (ArraySize == 0)
        {
            return new T[1];
        }

        return (T[])CallArgs(console, SystemThread: true, TypeToType<T>(Array: true), typeof(T), module, ordinal, 0u, ArraySize, Arguments);
    }

    public static T[] CallArray<T>(this IXboxConsole console, ThreadType Type, uint Address, uint ArraySize, params object[] Arguments) where T : struct
    {
        if (ArraySize == 0)
        {
            return new T[1];
        }

        return (T[])CallArgs(console, Type == ThreadType.System, TypeToType<T>(Array: true), typeof(T), null, 0, Address, ArraySize, Arguments);
    }

    public static T[] CallArray<T>(this IXboxConsole console, ThreadType Type, string module, int ordinal, uint ArraySize, params object[] Arguments) where T : struct
    {
        if (ArraySize == 0)
        {
            return new T[1];
        }

        return (T[])CallArgs(console, Type == ThreadType.System, TypeToType<T>(Array: true), typeof(T), module, ordinal, 0u, ArraySize, Arguments);
    }

    public static string CallString(this IXboxConsole console, uint Address, params object[] Arguments)
    {
        return (string)CallArgs(console, SystemThread: true, String, typeof(string), null, 0, Address, 0u, Arguments);
    }

    public static string CallString(this IXboxConsole console, string module, int ordinal, params object[] Arguments)
    {
        return (string)CallArgs(console, SystemThread: true, String, typeof(string), module, ordinal, 0u, 0u, Arguments);
    }

    public static string CallString(this IXboxConsole console, ThreadType Type, uint Address, params object[] Arguments)
    {
        return (string)CallArgs(console, Type == ThreadType.System, String, typeof(string), null, 0, Address, 0u, Arguments);
    }

    public static string CallString(this IXboxConsole console, ThreadType Type, string module, int ordinal, params object[] Arguments)
    {
        return (string)CallArgs(console, Type == ThreadType.System, String, typeof(string), module, ordinal, 0u, 0u, Arguments);
    }

    private static int UIntToInt(uint Value)
    {
        byte[] bytes = BitConverter.GetBytes(Value);
        return BitConverter.ToInt32(bytes, 0);
    }

    private static byte[] IntArrayToByte(int[] iArray)
    {
        byte[] array = new byte[iArray.Length * 4];
        int num = 0;
        int num2 = 0;
        while (num < iArray.Length)
        {
            for (int i = 0; i < 4; i++)
            {
                array[num2 + i] = BitConverter.GetBytes(iArray[num])[i];
            }

            num++;
            num2 += 4;
        }

        return array;
    }

    private static string SendCommand(IXboxConsole console, string Command)
    {
        _ = connectionId;
        try
        {
            console.SendTextCommand(connectionId, Command, out var Response);
            if (Response.Contains("error="))
            {
                throw new Exception(Response.Substring(11));
            }

            if (Response.Contains("DEBUG"))
            {
                throw new Exception("JRPC is not installed on the current console");
            }

            return Response;
        }
        catch (COMException ex)
        {
            if (ex.ErrorCode == UIntToInt(2195324935u))
            {
                throw new Exception("JRPC is not installed on the current console");
            }

            throw ex;
        }
    }

    private static object CallArgs(IXboxConsole console, bool SystemThread, uint Type, Type t, string module, int ordinal, uint Address, uint ArraySize, params object[] Arguments)
    {
        if (!IsValidReturnType(t))
        {
            throw new Exception(string.Concat(new object[4]
            {
                "Invalid type ",
                t.Name,
                Environment.NewLine,
                "JRPC only supports: bool, byte, short, int, long, ushort, uint, ulong, float, double"
            }));
        }

        uint connectTimeout = (console.ConversationTimeout = 4000000u);
        console.ConnectTimeout = connectTimeout;
        string text = "consolefeatures ver=" + JRPCVersion + " type=" + Type + (SystemThread ? " system" : "") + ((module != null) ? (" module=\"" + module + "\" ord=" + ordinal) : "") + " as=" + ArraySize + " params=\"A\\" + Address.ToString("X") + "\\A\\" + Arguments.Length + "\\";
        if (Arguments.Length > 37)
        {
            throw new Exception("Can not use more than 37 paramaters in a call");
        }

        foreach (object obj in Arguments)
        {
            bool flag = false;
            if (obj is uint)
            {
                object obj2 = text;
                text = string.Concat(obj2, Int, "\\", UIntToInt((uint)obj), "\\");
                flag = true;
            }

            if (obj is int || obj is bool || obj is byte)
            {
                if (obj is bool)
                {
                    object obj3 = text;
                    text = string.Concat(obj3, Int, "/", Convert.ToInt32((bool)obj), "\\");
                }
                else
                {
                    object obj4 = text;
                    text = string.Concat(obj4, Int, "\\", (obj is byte) ? Convert.ToByte(obj).ToString() : Convert.ToInt32(obj).ToString(), "\\");
                }

                flag = true;
            }
            else if (obj is int[] || obj is uint[])
            {
                byte[] array = IntArrayToByte((int[])obj);
                object obj5 = text;
                text = string.Concat(obj5, ByteArray.ToString(), "/", array.Length, "\\");
                for (int j = 0; j < array.Length; j++)
                {
                    text += array[j].ToString("X2");
                }

                text += "\\";
                flag = true;
            }
            else if (obj is string)
            {
                string text2 = (string)obj;
                object obj6 = text;
                text = string.Concat(obj6, ByteArray.ToString(), "/", text2.Length, "\\", ((string)obj).ToHexString(), "\\");
                flag = true;
            }
            else if (obj is double num2)
            {
                string text3 = text;
                text = text3 + Float + "\\" + num2 + "\\";
                flag = true;
            }
            else if (obj is float num3)
            {
                string text3 = text;
                text = text3 + Float + "\\" + num3 + "\\";
                flag = true;
            }
            else if (obj is float[])
            {
                float[] array2 = (float[])obj;
                string text3 = text;
                text = text3 + ByteArray + "/" + array2.Length * 4 + "\\";
                for (int k = 0; k < array2.Length; k++)
                {
                    byte[] bytes = BitConverter.GetBytes(array2[k]);
                    Array.Reverse(bytes);
                    for (int l = 0; l < 4; l++)
                    {
                        text += bytes[l].ToString("X2");
                    }
                }

                text += "\\";
                flag = true;
            }
            else if (obj is byte[])
            {
                byte[] array3 = (byte[])obj;
                object obj2 = text;
                text = string.Concat(obj2, ByteArray.ToString(), "/", array3.Length, "\\");
                for (int m = 0; m < array3.Length; m++)
                {
                    text += array3[m].ToString("X2");
                }

                text += "\\";
                flag = true;
            }

            if (!flag)
            {
                string text3 = text;
                text = text3 + Uint64 + "\\" + ConvertToUInt64(obj) + "\\";
            }
        }

        text += "\"";
        string text4 = SendCommand(console, text);
        string text5 = "buf_addr=";
        while (text4.Contains(text5))
        {
            Thread.Sleep(250);
            text4 = SendCommand(console, "consolefeatures " + text5 + "0x" + uint.Parse(text4.Substring(text4.find(text5) + text5.Length), NumberStyles.HexNumber).ToString("X"));
        }

        console.ConversationTimeout = 2000u;
        console.ConnectTimeout = 5000u;
        switch (Type)
        {
            case 1u:
                {
                    uint num4 = uint.Parse(text4.Substring(text4.find(" ") + 1), NumberStyles.HexNumber);
                    if ((object)t == typeof(uint))
                    {
                        return num4;
                    }

                    if ((object)t == typeof(int))
                    {
                        return UIntToInt(num4);
                    }

                    if ((object)t == typeof(short))
                    {
                        return short.Parse(text4.Substring(text4.find(" ") + 1), NumberStyles.HexNumber);
                    }

                    if ((object)t == typeof(ushort))
                    {
                        return ushort.Parse(text4.Substring(text4.find(" ") + 1), NumberStyles.HexNumber);
                    }

                    break;
                }
            case 2u:
                {
                    string text6 = text4.Substring(text4.find(" ") + 1);
                    if ((object)t == typeof(string))
                    {
                        return text6;
                    }

                    if ((object)t == typeof(char[]))
                    {
                        return text6.ToCharArray();
                    }

                    break;
                }
            case 3u:
                if ((object)t == typeof(double))
                {
                    return double.Parse(text4.Substring(text4.find(" ") + 1));
                }

                if ((object)t == typeof(float))
                {
                    return float.Parse(text4.Substring(text4.find(" ") + 1));
                }

                break;
            case 4u:
                {
                    byte b = byte.Parse(text4.Substring(text4.find(" ") + 1), NumberStyles.HexNumber);
                    if ((object)t == typeof(byte))
                    {
                        return b;
                    }

                    if ((object)t == typeof(char))
                    {
                        return (char)b;
                    }

                    break;
                }
            case 8u:
                if ((object)t == typeof(long))
                {
                    return long.Parse(text4.Substring(text4.find(" ") + 1), NumberStyles.HexNumber);
                }

                if ((object)t == typeof(ulong))
                {
                    return ulong.Parse(text4.Substring(text4.find(" ") + 1), NumberStyles.HexNumber);
                }

                break;
        }

        switch (Type)
        {
            case 5u:
                {
                    string text14 = text4.Substring(text4.find(" ") + 1);
                    int num8 = 0;
                    string text15 = "";
                    uint[] array8 = new uint[8];
                    string text9 = text14;
                    for (int i = 0; i < text9.Length; i++)
                    {
                        char c4 = text9[i];
                        if (c4 != ',' && c4 != ';')
                        {
                            text15 += c4;
                        }
                        else
                        {
                            array8[num8] = uint.Parse(text15, NumberStyles.HexNumber);
                            num8++;
                            text15 = "";
                        }

                        if (c4 == ';')
                        {
                            break;
                        }
                    }

                    return array8;
                }
            case 6u:
                {
                    string text12 = text4.Substring(text4.find(" ") + 1);
                    int num7 = 0;
                    string text13 = "";
                    float[] array7 = new float[ArraySize];
                    string text9 = text12;
                    for (int i = 0; i < text9.Length; i++)
                    {
                        char c3 = text9[i];
                        if (c3 != ',' && c3 != ';')
                        {
                            text13 += c3;
                        }
                        else
                        {
                            array7[num7] = float.Parse(text13);
                            num7++;
                            text13 = "";
                        }

                        if (c3 == ';')
                        {
                            break;
                        }
                    }

                    return array7;
                }
            case 7u:
                {
                    string text10 = text4.Substring(text4.find(" ") + 1);
                    int num6 = 0;
                    string text11 = "";
                    byte[] array6 = new byte[ArraySize];
                    string text9 = text10;
                    for (int i = 0; i < text9.Length; i++)
                    {
                        char c2 = text9[i];
                        if (c2 != ',' && c2 != ';')
                        {
                            text11 += c2;
                        }
                        else
                        {
                            array6[num6] = byte.Parse(text11);
                            num6++;
                            text11 = "";
                        }

                        if (c2 == ';')
                        {
                            break;
                        }
                    }

                    return array6;
                }
            default:
                if (Type == Uint64Array)
                {
                    string text7 = text4.Substring(text4.find(" ") + 1);
                    int num5 = 0;
                    string text8 = "";
                    ulong[] array4 = new ulong[ArraySize];
                    string text9 = text7;
                    for (int i = 0; i < text9.Length; i++)
                    {
                        char c = text9[i];
                        if (c != ',' && c != ';')
                        {
                            text8 += c;
                        }
                        else
                        {
                            array4[num5] = ulong.Parse(text8);
                            num5++;
                            text8 = "";
                        }

                        if (c == ';')
                        {
                            break;
                        }
                    }

                    if ((object)t == typeof(ulong))
                    {
                        return array4;
                    }

                    if ((object)t == typeof(long))
                    {
                        long[] array5 = new long[ArraySize];
                        for (int n = 0; n < ArraySize; n++)
                        {
                            array5[n] = BitConverter.ToInt64(BitConverter.GetBytes(array4[n]), 0);
                        }

                        return array5;
                    }
                }

                if (Type == Void)
                {
                    return 0;
                }

                return ulong.Parse(text4.Substring(text4.find(" ") + 1), NumberStyles.HexNumber);
        }
    }
}
