# Типы и методы .NET 10

[Как выбрать API и найти перегрузку](README.md)

В наборе 127 пространств имён. Имена публичных методов приведены один раз для всех перегрузок. Пустая ячейка означает отсутствие собственных публичных методов категории Ordinary. Свойства, конструкторы, операторы, члены базовых типов и методы расширения ищи отдельно. Наличие типа не означает рекомендацию к применению.

## Microsoft.CSharp.RuntimeBinder

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.csharp.runtimebinder?view=net-10.0)

| Тип | Методы |
|---|---|
| `Binder` | BinaryOperation, Convert, GetIndex, GetMember, Invoke, InvokeConstructor, InvokeMember, IsEvent, SetIndex, SetMember, UnaryOperation |
| `CSharpArgumentInfoFlags` |  |
| `CSharpArgumentInfo` | Create |
| `CSharpBinderFlags` |  |
| `RuntimeBinderException` |  |
| `RuntimeBinderInternalCompilerException` |  |

## Microsoft.VisualBasic

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.visualbasic?view=net-10.0)

| Тип | Методы |
|---|---|
| `AppWinStyle` |  |
| `CallType` |  |
| `Collection` | Add, Clear, Contains, GetEnumerator, Remove |
| `ComClassAttribute` |  |
| `CompareMethod` |  |
| `Constants` |  |
| `ControlChars` |  |
| `Conversion` | CTypeDynamic, ErrorToString, Fix, Hex, Int, Oct, Str, Val |
| `DateAndTime` | DateAdd, DateDiff, DatePart, DateSerial, DateValue, Day, Hour, Minute, Month, MonthName, Second, TimeSerial, TimeValue, Weekday, WeekdayName, Year |
| `DateFormat` |  |
| `DateInterval` |  |
| `DueDate` |  |
| `ErrObject` | Clear, GetException, Raise |
| `FileAttribute` |  |
| `FileSystem` | ChDir, ChDrive, CurDir, Dir, EOF, FileAttr, FileClose, FileCopy, FileDateTime, FileGet, FileGetObject, FileLen, FileOpen, FilePut, FilePutObject, FileWidth, FreeFile, GetAttr, Input, InputString, Kill, LOF, LineInput, Loc, Lock, MkDir, Print, PrintLine, Rename, Reset, RmDir, SPC, Seek, SetAttr, TAB, Unlock, Write, WriteLine |
| `Financial` | DDB, FV, IPmt, IRR, MIRR, NPV, NPer, PPmt, PV, Pmt, Rate, SLN, SYD |
| `FirstDayOfWeek` |  |
| `FirstWeekOfYear` |  |
| `HideModuleNameAttribute` |  |
| `Information` | Erl, Err, IsArray, IsDBNull, IsDate, IsError, IsNothing, IsNumeric, IsReference, LBound, QBColor, RGB, SystemTypeName, TypeName, UBound, VarType, VbTypeName |
| `Interaction` | AppActivate, Beep, CallByName, Choose, Command, CreateObject, DeleteSetting, Environ, GetAllSettings, GetObject, GetSetting, IIf, InputBox, MsgBox, Partition, SaveSetting, Shell, Switch |
| `MsgBoxResult` |  |
| `MsgBoxStyle` |  |
| `MyGroupCollectionAttribute` |  |
| `OpenAccess` |  |
| `OpenMode` |  |
| `OpenShare` |  |
| `SpcInfo` |  |
| `Strings` | Asc, AscW, Chr, ChrW, Filter, Format, FormatCurrency, FormatDateTime, FormatNumber, FormatPercent, GetChar, InStr, InStrRev, Join, LCase, LSet, LTrim, Left, Len, Mid, RSet, RTrim, Replace, Right, Space, Split, StrComp, StrConv, StrDup, StrReverse, Trim, UCase |
| `TabInfo` |  |
| `TriState` |  |
| `VBFixedArrayAttribute` |  |
| `VBFixedStringAttribute` |  |
| `VBMath` | Randomize, Rnd |
| `VariantType` |  |
| `VbStrConv` |  |

## Microsoft.VisualBasic.CompilerServices

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.visualbasic.compilerservices?view=net-10.0)

| Тип | Методы |
|---|---|
| `BooleanType` | FromObject, FromString |
| `ByteType` | FromObject, FromString |
| `CharArrayType` | FromObject, FromString |
| `CharType` | FromObject, FromString |
| `Conversions` | ChangeType, FallbackUserDefinedConversion, FromCharAndCount, FromCharArray, FromCharArraySubset, ToBoolean, ToByte, ToChar, ToCharArrayRankOne, ToDate, ToDecimal, ToDouble, ToGenericParameter, ToInteger, ToLong, ToSByte, ToShort, ToSingle, ToString, ToUInteger, ToULong, ToUShort |
| `DateType` | FromObject, FromString |
| `DecimalType` | FromBoolean, FromObject, FromString, Parse |
| `DesignerGeneratedAttribute` |  |
| `DoubleType` | FromObject, FromString, Parse |
| `IncompleteInitialization` |  |
| `IntegerType` | FromObject, FromString |
| `LateBinding` | LateCall, LateGet, LateIndexGet, LateIndexSet, LateIndexSetComplex, LateSet, LateSetComplex |
| `LikeOperator` | LikeObject, LikeString |
| `LongType` | FromObject, FromString |
| `NewLateBinding` | FallbackCall, FallbackGet, FallbackIndexSet, FallbackIndexSetComplex, FallbackInvokeDefault1, FallbackInvokeDefault2, FallbackSet, FallbackSetComplex, LateCall, LateCallInvokeDefault, LateGet, LateGetInvokeDefault, LateIndexGet, LateIndexSet, LateIndexSetComplex, LateSet, LateSetComplex |
| `ObjectFlowControl.ForLoopControl` | ForLoopInitObj, ForNextCheckDec, ForNextCheckObj, ForNextCheckR4, ForNextCheckR8 |
| `ObjectFlowControl` | CheckForSyncLockOnValueType |
| `ObjectType` | AddObj, BitAndObj, BitOrObj, BitXorObj, DivObj, GetObjectValuePrimitive, IDivObj, LikeObj, ModObj, MulObj, NegObj, NotObj, ObjTst, PlusObj, PowObj, ShiftLeftObj, ShiftRightObj, StrCatObj, SubObj, XorObj |
| `Operators` | AddObject, AndObject, CompareObjectEqual, CompareObjectGreater, CompareObjectGreaterEqual, CompareObjectLess, CompareObjectLessEqual, CompareObjectNotEqual, CompareString, ConcatenateObject, ConditionalCompareObjectEqual, ConditionalCompareObjectGreater, ConditionalCompareObjectGreaterEqual, ConditionalCompareObjectLess, ConditionalCompareObjectLessEqual, ConditionalCompareObjectNotEqual, DivideObject, ExponentObject, FallbackInvokeUserDefinedOperator, IntDivideObject, LeftShiftObject, ModObject, MultiplyObject, NegateObject, NotObject, OrObject, PlusObject, RightShiftObject, SubtractObject, XorObject |
| `OptionCompareAttribute` |  |
| `OptionTextAttribute` |  |
| `ProjectData` | ClearProjectError, CreateProjectError, EndApp, SetProjectError |
| `ShortType` | FromObject, FromString |
| `SingleType` | FromObject, FromString |
| `StandardModuleAttribute` |  |
| `StaticLocalInitFlag` |  |
| `StringType` | FromBoolean, FromByte, FromChar, FromDate, FromDecimal, FromDouble, FromInteger, FromLong, FromObject, FromShort, FromSingle, MidStmtStr, StrCmp, StrLike, StrLikeBinary, StrLikeText |
| `Utils` | CopyArray, GetResourceString |
| `Versioned` | CallByName, IsNumeric, SystemTypeName, TypeName, VbTypeName |

## Microsoft.VisualBasic.FileIO

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.visualbasic.fileio?view=net-10.0)

| Тип | Методы |
|---|---|
| `DeleteDirectoryOption` |  |
| `FieldType` |  |
| `FileSystem` | CombinePath, CopyDirectory, CopyFile, CreateDirectory, DeleteDirectory, DeleteFile, DirectoryExists, FileExists, FindInFiles, GetDirectories, GetDirectoryInfo, GetDriveInfo, GetFileInfo, GetFiles, GetName, GetParentPath, GetTempFileName, MoveDirectory, MoveFile, OpenTextFieldParser, OpenTextFileReader, OpenTextFileWriter, ReadAllBytes, ReadAllText, RenameDirectory, RenameFile, WriteAllBytes, WriteAllText |
| `MalformedLineException` | GetObjectData, ToString |
| `RecycleOption` |  |
| `SearchOption` |  |
| `SpecialDirectories` |  |
| `TextFieldParser` | Close, Dispose, PeekChars, ReadFields, ReadLine, ReadToEnd, SetDelimiters, SetFieldWidths |
| `UICancelOption` |  |
| `UIOption` |  |

## Microsoft.Win32

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.win32?view=net-10.0)

| Тип | Методы |
|---|---|
| `RegistryHive` |  |
| `RegistryKeyPermissionCheck` |  |
| `RegistryKey` | Close, CreateSubKey, DeleteSubKey, DeleteSubKeyTree, DeleteValue, Dispose, Flush, FromHandle, GetAccessControl, GetSubKeyNames, GetValue, GetValueKind, GetValueNames, OpenBaseKey, OpenRemoteBaseKey, OpenSubKey, SetAccessControl, SetValue, ToString |
| `RegistryOptions` |  |
| `RegistryValueKind` |  |
| `RegistryValueOptions` |  |
| `RegistryView` |  |
| `Registry` | GetValue, SetValue |

## Microsoft.Win32.SafeHandles

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.win32.safehandles?view=net-10.0)

| Тип | Методы |
|---|---|
| `CriticalHandleMinusOneIsInvalid` |  |
| `CriticalHandleZeroOrMinusOneIsInvalid` |  |
| `SafeAccessTokenHandle` |  |
| `SafeFileHandle` |  |
| `SafeHandleMinusOneIsInvalid` |  |
| `SafeHandleZeroOrMinusOneIsInvalid` |  |
| `SafeMemoryMappedFileHandle` |  |
| `SafeMemoryMappedViewHandle` |  |
| `SafeNCryptHandle` |  |
| `SafeNCryptKeyHandle` |  |
| `SafeNCryptProviderHandle` |  |
| `SafeNCryptSecretHandle` |  |
| `SafePipeHandle` |  |
| `SafeProcessHandle` |  |
| `SafeRegistryHandle` |  |
| `SafeWaitHandle` |  |
| `SafeX509ChainHandle` |  |

## System

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system?view=net-10.0)

| Тип | Методы |
|---|---|
| `AccessViolationException` |  |
| `Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16>` | BeginInvoke, EndInvoke |
| `Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>` | BeginInvoke, EndInvoke |
| `Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>` | BeginInvoke, EndInvoke |
| `Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>` | BeginInvoke, EndInvoke |
| `Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>` | BeginInvoke, EndInvoke |
| `Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>` | BeginInvoke, EndInvoke |
| `Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>` | BeginInvoke, EndInvoke |
| `Action<T1, T2, T3, T4, T5, T6, T7, T8, T9>` | BeginInvoke, EndInvoke |
| `Action<T1, T2, T3, T4, T5, T6, T7, T8>` | BeginInvoke, EndInvoke |
| `Action<T1, T2, T3, T4, T5, T6, T7>` | BeginInvoke, EndInvoke |
| `Action<T1, T2, T3, T4, T5, T6>` | BeginInvoke, EndInvoke |
| `Action<T1, T2, T3, T4, T5>` | BeginInvoke, EndInvoke |
| `Action<T1, T2, T3, T4>` | BeginInvoke, EndInvoke |
| `Action<T1, T2, T3>` | BeginInvoke, EndInvoke |
| `Action<T1, T2>` | BeginInvoke, EndInvoke |
| `Action<T>` | BeginInvoke, EndInvoke |
| `Action` | BeginInvoke, EndInvoke |
| `Activator` | CreateInstance, CreateInstanceFrom |
| `AggregateException` | Flatten, GetBaseException, GetObjectData, Handle, ToString |
| `AppContext` | GetData, SetData, SetSwitch, TryGetSwitch |
| `AppDomainSetup` |  |
| `AppDomainUnloadedException` |  |
| `AppDomain` | AppendPrivatePath, ApplyPolicy, ClearPrivatePath, ClearShadowCopyPath, CreateDomain, CreateInstance, CreateInstanceAndUnwrap, CreateInstanceFrom, CreateInstanceFromAndUnwrap, ExecuteAssembly, ExecuteAssemblyByName, GetAssemblies, GetCurrentThreadId, GetData, IsCompatibilitySwitchSet, IsDefaultAppDomain, IsFinalizingForUnload, Load, ReflectionOnlyGetAssemblies, SetCachePath, SetData, SetDynamicBase, SetPrincipalPolicy, SetShadowCopyFiles, SetShadowCopyPath, SetThreadPrincipal, ToString, Unload |
| `ApplicationException` |  |
| `ApplicationId` | Copy, Equals, GetHashCode, ToString |
| `ArgIterator` | End, Equals, GetHashCode, GetNextArg, GetNextArgType, GetRemainingCount |
| `ArgumentException` | GetObjectData, ThrowIfNullOrEmpty, ThrowIfNullOrWhiteSpace |
| `ArgumentNullException` | ThrowIfNull |
| `ArgumentOutOfRangeException` | GetObjectData, ThrowIfEqual, ThrowIfGreaterThan, ThrowIfGreaterThanOrEqual, ThrowIfLessThan, ThrowIfLessThanOrEqual, ThrowIfNegative, ThrowIfNegativeOrZero, ThrowIfNotEqual, ThrowIfZero |
| `ArithmeticException` |  |
| `ArraySegment<T>.Enumerator` | Dispose, MoveNext |
| `ArraySegment<T>` | CopyTo, Equals, GetEnumerator, GetHashCode, Slice, ToArray |
| `ArrayTypeMismatchException` |  |
| `Array` | AsReadOnly, BinarySearch, Clear, Clone, ConstrainedCopy, ConvertAll, Copy, CopyTo, CreateInstance, CreateInstanceFromArrayType, Empty, Exists, Fill, Find, FindAll, FindIndex, FindLast, FindLastIndex, ForEach, GetEnumerator, GetLength, GetLongLength, GetLowerBound, GetUpperBound, GetValue, IndexOf, Initialize, LastIndexOf, Resize, Reverse, SetValue, Sort, TrueForAll |
| `AssemblyLoadEventArgs` |  |
| `AssemblyLoadEventHandler` | BeginInvoke, EndInvoke |
| `AsyncCallback` | BeginInvoke, EndInvoke |
| `AttributeTargets` |  |
| `AttributeUsageAttribute` |  |
| `Attribute` | Equals, GetCustomAttribute, GetCustomAttributes, GetHashCode, IsDefaultAttribute, IsDefined, Match |
| `BadImageFormatException` | GetObjectData, ToString |
| `Base64FormattingOptions` |  |
| `BitConverter` | DoubleToInt64Bits, DoubleToUInt64Bits, GetBytes, HalfToInt16Bits, HalfToUInt16Bits, Int16BitsToHalf, Int32BitsToSingle, Int64BitsToDouble, SingleToInt32Bits, SingleToUInt32Bits, ToBoolean, ToChar, ToDouble, ToHalf, ToInt128, ToInt16, ToInt32, ToInt64, ToSingle, ToString, ToUInt128, ToUInt16, ToUInt32, ToUInt64, TryWriteBytes, UInt16BitsToHalf, UInt32BitsToSingle, UInt64BitsToDouble |
| `Boolean` | CompareTo, Equals, GetHashCode, GetTypeCode, Parse, ToString, TryFormat, TryParse |
| `Buffer` | BlockCopy, ByteLength, GetByte, MemoryCopy, SetByte |
| `Byte` | Clamp, CompareTo, CreateChecked, CreateSaturating, CreateTruncating, DivRem, Equals, GetHashCode, GetTypeCode, IsEvenInteger, IsOddInteger, IsPow2, LeadingZeroCount, Log2, Max, Min, Parse, PopCount, RotateLeft, RotateRight, Sign, ToString, TrailingZeroCount, TryFormat, TryParse |
| `CLSCompliantAttribute` |  |
| `CannotUnloadAppDomainException` |  |
| `CharEnumerator` | Clone, Dispose, MoveNext, Reset |
| `Char` | CompareTo, ConvertFromUtf32, ConvertToUtf32, Equals, GetHashCode, GetNumericValue, GetTypeCode, GetUnicodeCategory, IsAscii, IsAsciiDigit, IsAsciiHexDigit, IsAsciiHexDigitLower, IsAsciiHexDigitUpper, IsAsciiLetter, IsAsciiLetterLower, IsAsciiLetterOrDigit, IsAsciiLetterUpper, IsBetween, IsControl, IsDigit, IsHighSurrogate, IsLetter, IsLetterOrDigit, IsLowSurrogate, IsLower, IsNumber, IsPunctuation, IsSeparator, IsSurrogate, IsSurrogatePair, IsSymbol, IsUpper, IsWhiteSpace, Parse, ToLower, ToLowerInvariant, ToString, ToUpper, ToUpperInvariant, TryParse |
| `Comparison<T>` | BeginInvoke, EndInvoke |
| `ConsoleCancelEventArgs` |  |
| `ConsoleCancelEventHandler` | BeginInvoke, EndInvoke |
| `ConsoleColor` |  |
| `ConsoleKeyInfo` | Equals, GetHashCode |
| `ConsoleKey` |  |
| `ConsoleModifiers` |  |
| `ConsoleSpecialKey` |  |
| `Console` | Beep, Clear, GetCursorPosition, MoveBufferArea, OpenStandardError, OpenStandardInput, OpenStandardOutput, Read, ReadKey, ReadLine, ResetColor, SetBufferSize, SetCursorPosition, SetError, SetIn, SetOut, SetWindowPosition, SetWindowSize, Write, WriteLine |
| `ContextBoundObject` |  |
| `ContextMarshalException` |  |
| `ContextStaticAttribute` |  |
| `Convert` | ChangeType, FromBase64CharArray, FromBase64String, FromHexString, GetTypeCode, IsDBNull, ToBase64CharArray, ToBase64String, ToBoolean, ToByte, ToChar, ToDateTime, ToDecimal, ToDouble, ToHexString, ToHexStringLower, ToInt16, ToInt32, ToInt64, ToSByte, ToSingle, ToString, ToUInt16, ToUInt32, ToUInt64, TryFromBase64Chars, TryFromBase64String, TryToBase64Chars, TryToHexString, TryToHexStringLower |
| `Converter<TInput, TOutput>` | BeginInvoke, EndInvoke |
| `DBNull` | GetObjectData, GetTypeCode, ToString |
| `DataMisalignedException` |  |
| `DateOnly` | AddDays, AddMonths, AddYears, CompareTo, Deconstruct, Equals, FromDateTime, FromDayNumber, GetHashCode, Parse, ParseExact, ToDateTime, ToLongDateString, ToShortDateString, ToString, TryFormat, TryParse, TryParseExact |
| `DateTimeKind` |  |
| `DateTimeOffset` | Add, AddDays, AddHours, AddMicroseconds, AddMilliseconds, AddMinutes, AddMonths, AddSeconds, AddTicks, AddYears, Compare, CompareTo, Deconstruct, Equals, EqualsExact, FromFileTime, FromUnixTimeMilliseconds, FromUnixTimeSeconds, GetHashCode, Parse, ParseExact, Subtract, ToFileTime, ToLocalTime, ToOffset, ToString, ToUniversalTime, ToUnixTimeMilliseconds, ToUnixTimeSeconds, TryFormat, TryParse, TryParseExact |
| `DateTime` | Add, AddDays, AddHours, AddMicroseconds, AddMilliseconds, AddMinutes, AddMonths, AddSeconds, AddTicks, AddYears, Compare, CompareTo, DaysInMonth, Deconstruct, Equals, FromBinary, FromFileTime, FromFileTimeUtc, FromOADate, GetDateTimeFormats, GetHashCode, GetTypeCode, IsDaylightSavingTime, IsLeapYear, Parse, ParseExact, SpecifyKind, Subtract, ToBinary, ToFileTime, ToFileTimeUtc, ToLocalTime, ToLongDateString, ToLongTimeString, ToOADate, ToShortDateString, ToShortTimeString, ToString, ToUniversalTime, TryFormat, TryParse, TryParseExact |
| `DayOfWeek` |  |
| `Decimal` | Abs, Add, Ceiling, Clamp, Compare, CompareTo, ConvertToInteger, ConvertToIntegerNative, CopySign, CreateChecked, CreateSaturating, CreateTruncating, Divide, Equals, Floor, FromOACurrency, GetBits, GetHashCode, GetTypeCode, IsCanonical, IsEvenInteger, IsInteger, IsNegative, IsOddInteger, IsPositive, Max, MaxMagnitude, Min, MinMagnitude, Multiply, Negate, Parse, Remainder, Round, Sign, Subtract, ToByte, ToDouble, ToInt16, ToInt32, ToInt64, ToOACurrency, ToSByte, ToSingle, ToString, ToUInt16, ToUInt32, ToUInt64, Truncate, TryFormat, TryGetBits, TryParse |
| `Delegate.InvocationListEnumerator<TDelegate>` | GetEnumerator, MoveNext |
| `Delegate` | Clone, Combine, CreateDelegate, DynamicInvoke, EnumerateInvocationList, Equals, GetHashCode, GetInvocationList, GetObjectData, Remove, RemoveAll |
| `DivideByZeroException` |  |
| `DllNotFoundException` |  |
| `Double` | Abs, Acos, AcosPi, Acosh, Asin, AsinPi, Asinh, Atan, Atan2, Atan2Pi, AtanPi, Atanh, BitDecrement, BitIncrement, Cbrt, Ceiling, Clamp, ClampNative, CompareTo, ConvertToInteger, ConvertToIntegerNative, CopySign, Cos, CosPi, Cosh, CreateChecked, CreateSaturating, CreateTruncating, DegreesToRadians, Equals, Exp, Exp10, Exp10M1, Exp2, Exp2M1, ExpM1, Floor, FusedMultiplyAdd, GetHashCode, GetTypeCode, Hypot, ILogB, Ieee754Remainder, IsEvenInteger, IsFinite, IsInfinity, IsInteger, IsNaN, IsNegative, IsNegativeInfinity, IsNormal, IsOddInteger, IsPositive, IsPositiveInfinity, IsPow2, IsRealNumber, IsSubnormal, Lerp, Log, Log10, Log10P1, Log2, Log2P1, LogP1, Max, MaxMagnitude, MaxMagnitudeNumber, MaxNative, MaxNumber, Min, MinMagnitude, MinMagnitudeNumber, MinNative, MinNumber, MultiplyAddEstimate, Parse, Pow, RadiansToDegrees, ReciprocalEstimate, ReciprocalSqrtEstimate, RootN, Round, ScaleB, Sign, Sin, SinCos, SinCosPi, SinPi, Sinh, Sqrt, Tan, TanPi, Tanh, ToString, Truncate, TryFormat, TryParse |
| `DuplicateWaitObjectException` |  |
| `EntryPointNotFoundException` |  |
| `Enum` | CompareTo, Equals, Format, GetHashCode, GetName, GetNames, GetTypeCode, GetUnderlyingType, GetValues, GetValuesAsUnderlyingType, HasFlag, IsDefined, Parse, ToObject, ToString, TryFormat, TryParse |
| `Environment.ProcessCpuUsage` |  |
| `Environment.SpecialFolderOption` |  |
| `Environment.SpecialFolder` |  |
| `EnvironmentVariableTarget` |  |
| `Environment` | Exit, ExpandEnvironmentVariables, FailFast, GetCommandLineArgs, GetEnvironmentVariable, GetEnvironmentVariables, GetFolderPath, GetLogicalDrives, SetEnvironmentVariable |
| `EventArgs` |  |
| `EventHandler<TEventArgs>` | BeginInvoke, EndInvoke |
| `EventHandler<TSender, TEventArgs>` | BeginInvoke, EndInvoke |
| `EventHandler` | BeginInvoke, EndInvoke |
| `Exception` | GetBaseException, GetObjectData, GetType, ToString |
| `ExecutionEngineException` |  |
| `FieldAccessException` |  |
| `FileStyleUriParser` |  |
| `FlagsAttribute` |  |
| `FormatException` |  |
| `FormattableString` | CurrentCulture, GetArgument, GetArguments, Invariant, ToString |
| `FtpStyleUriParser` |  |
| `Func<T, TResult>` | BeginInvoke, EndInvoke |
| `Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TResult>` | BeginInvoke, EndInvoke |
| `Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TResult>` | BeginInvoke, EndInvoke |
| `Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TResult>` | BeginInvoke, EndInvoke |
| `Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TResult>` | BeginInvoke, EndInvoke |
| `Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TResult>` | BeginInvoke, EndInvoke |
| `Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TResult>` | BeginInvoke, EndInvoke |
| `Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>` | BeginInvoke, EndInvoke |
| `Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>` | BeginInvoke, EndInvoke |
| `Func<T1, T2, T3, T4, T5, T6, T7, T8, TResult>` | BeginInvoke, EndInvoke |
| `Func<T1, T2, T3, T4, T5, T6, T7, TResult>` | BeginInvoke, EndInvoke |
| `Func<T1, T2, T3, T4, T5, T6, TResult>` | BeginInvoke, EndInvoke |
| `Func<T1, T2, T3, T4, T5, TResult>` | BeginInvoke, EndInvoke |
| `Func<T1, T2, T3, T4, TResult>` | BeginInvoke, EndInvoke |
| `Func<T1, T2, T3, TResult>` | BeginInvoke, EndInvoke |
| `Func<T1, T2, TResult>` | BeginInvoke, EndInvoke |
| `Func<TResult>` | BeginInvoke, EndInvoke |
| `GCCollectionMode` |  |
| `GCGenerationInfo` |  |
| `GCKind` |  |
| `GCMemoryInfo` |  |
| `GCNotificationStatus` |  |
| `GC` | AddMemoryPressure, AllocateArray, AllocateUninitializedArray, CancelFullGCNotification, Collect, CollectionCount, EndNoGCRegion, GetAllocatedBytesForCurrentThread, GetConfigurationVariables, GetGCMemoryInfo, GetGeneration, GetTotalAllocatedBytes, GetTotalMemory, GetTotalPauseDuration, KeepAlive, ReRegisterForFinalize, RefreshMemoryLimit, RegisterForFullGCNotification, RegisterNoGCRegionCallback, RemoveMemoryPressure, SuppressFinalize, TryStartNoGCRegion, WaitForFullGCApproach, WaitForFullGCComplete, WaitForPendingFinalizers |
| `GenericUriParserOptions` |  |
| `GenericUriParser` |  |
| `GopherStyleUriParser` |  |
| `Guid` | CompareTo, CreateVersion7, Equals, GetHashCode, NewGuid, Parse, ParseExact, ToByteArray, ToString, TryFormat, TryParse, TryParseExact, TryWriteBytes |
| `Half` | Abs, Acos, AcosPi, Acosh, Asin, AsinPi, Asinh, Atan, Atan2, Atan2Pi, AtanPi, Atanh, BitDecrement, BitIncrement, Cbrt, Ceiling, Clamp, ClampNative, CompareTo, ConvertToInteger, ConvertToIntegerNative, CopySign, Cos, CosPi, Cosh, CreateChecked, CreateSaturating, CreateTruncating, DegreesToRadians, Equals, Exp, Exp10, Exp10M1, Exp2, Exp2M1, ExpM1, Floor, FusedMultiplyAdd, GetHashCode, Hypot, ILogB, Ieee754Remainder, IsEvenInteger, IsFinite, IsInfinity, IsInteger, IsNaN, IsNegative, IsNegativeInfinity, IsNormal, IsOddInteger, IsPositive, IsPositiveInfinity, IsPow2, IsRealNumber, IsSubnormal, Lerp, Log, Log10, Log10P1, Log2, Log2P1, LogP1, Max, MaxMagnitude, MaxMagnitudeNumber, MaxNative, MaxNumber, Min, MinMagnitude, MinMagnitudeNumber, MinNative, MinNumber, MultiplyAddEstimate, Parse, Pow, RadiansToDegrees, ReciprocalEstimate, ReciprocalSqrtEstimate, RootN, Round, ScaleB, Sign, Sin, SinCos, SinCosPi, SinPi, Sinh, Sqrt, Tan, TanPi, Tanh, ToString, Truncate, TryFormat, TryParse |
| `HashCode` | Add, AddBytes, Combine, Equals, GetHashCode, ToHashCode |
| `HttpStyleUriParser` |  |
| `IAsyncDisposable` | DisposeAsync |
| `IAsyncResult` |  |
| `ICloneable` | Clone |
| `IComparable<T>` | CompareTo |
| `IComparable` | CompareTo |
| `IConvertible` | GetTypeCode, ToBoolean, ToByte, ToChar, ToDateTime, ToDecimal, ToDouble, ToInt16, ToInt32, ToInt64, ToSByte, ToSingle, ToString, ToType, ToUInt16, ToUInt32, ToUInt64 |
| `ICustomFormatter` | Format |
| `IDisposable` | Dispose |
| `IEquatable<T>` | Equals |
| `IFormatProvider` | GetFormat |
| `IFormattable` | ToString |
| `IObservable<T>` | Subscribe |
| `IObserver<T>` | OnCompleted, OnError, OnNext |
| `IParsable<TSelf>` | Parse, TryParse |
| `IProgress<T>` | Report |
| `IServiceProvider` | GetService |
| `ISpanFormattable` | TryFormat |
| `ISpanParsable<TSelf>` | Parse, TryParse |
| `IUtf8SpanFormattable` | TryFormat |
| `IUtf8SpanParsable<TSelf>` | Parse, TryParse |
| `IndexOutOfRangeException` |  |
| `Index` | Equals, FromEnd, FromStart, GetHashCode, GetOffset, ToString |
| `InsufficientExecutionStackException` |  |
| `InsufficientMemoryException` |  |
| `Int128` | Abs, BigMul, Clamp, CompareTo, CopySign, CreateChecked, CreateSaturating, CreateTruncating, DivRem, Equals, GetHashCode, IsEvenInteger, IsNegative, IsOddInteger, IsPositive, IsPow2, LeadingZeroCount, Log2, Max, MaxMagnitude, Min, MinMagnitude, Parse, PopCount, RotateLeft, RotateRight, Sign, ToString, TrailingZeroCount, TryFormat, TryParse |
| `Int16` | Abs, Clamp, CompareTo, CopySign, CreateChecked, CreateSaturating, CreateTruncating, DivRem, Equals, GetHashCode, GetTypeCode, IsEvenInteger, IsNegative, IsOddInteger, IsPositive, IsPow2, LeadingZeroCount, Log2, Max, MaxMagnitude, Min, MinMagnitude, Parse, PopCount, RotateLeft, RotateRight, Sign, ToString, TrailingZeroCount, TryFormat, TryParse |
| `Int32` | Abs, BigMul, Clamp, CompareTo, CopySign, CreateChecked, CreateSaturating, CreateTruncating, DivRem, Equals, GetHashCode, GetTypeCode, IsEvenInteger, IsNegative, IsOddInteger, IsPositive, IsPow2, LeadingZeroCount, Log2, Max, MaxMagnitude, Min, MinMagnitude, Parse, PopCount, RotateLeft, RotateRight, Sign, ToString, TrailingZeroCount, TryFormat, TryParse |
| `Int64` | Abs, BigMul, Clamp, CompareTo, CopySign, CreateChecked, CreateSaturating, CreateTruncating, DivRem, Equals, GetHashCode, GetTypeCode, IsEvenInteger, IsNegative, IsOddInteger, IsPositive, IsPow2, LeadingZeroCount, Log2, Max, MaxMagnitude, Min, MinMagnitude, Parse, PopCount, RotateLeft, RotateRight, Sign, ToString, TrailingZeroCount, TryFormat, TryParse |
| `IntPtr` | Abs, Add, BigMul, Clamp, CompareTo, CopySign, CreateChecked, CreateSaturating, CreateTruncating, DivRem, Equals, GetHashCode, IsEvenInteger, IsNegative, IsOddInteger, IsPositive, IsPow2, LeadingZeroCount, Log2, Max, MaxMagnitude, Min, MinMagnitude, Parse, PopCount, RotateLeft, RotateRight, Sign, Subtract, ToInt32, ToInt64, ToPointer, ToString, TrailingZeroCount, TryFormat, TryParse |
| `InvalidCastException` |  |
| `InvalidOperationException` |  |
| `InvalidProgramException` |  |
| `InvalidTimeZoneException` |  |
| `Lazy<T, TMetadata>` |  |
| `Lazy<T>` | ToString |
| `LdapStyleUriParser` |  |
| `LoaderOptimizationAttribute` |  |
| `LoaderOptimization` |  |
| `LocalDataStoreSlot` |  |
| `MTAThreadAttribute` |  |
| `MarshalByRefObject` | GetLifetimeService, InitializeLifetimeService |
| `MathF` | Abs, Acos, Acosh, Asin, Asinh, Atan, Atan2, Atanh, BitDecrement, BitIncrement, Cbrt, Ceiling, CopySign, Cos, Cosh, Exp, Floor, FusedMultiplyAdd, IEEERemainder, ILogB, Log, Log10, Log2, Max, MaxMagnitude, Min, MinMagnitude, Pow, ReciprocalEstimate, ReciprocalSqrtEstimate, Round, ScaleB, Sign, Sin, SinCos, Sinh, Sqrt, Tan, Tanh, Truncate |
| `Math` | Abs, Acos, Acosh, Asin, Asinh, Atan, Atan2, Atanh, BigMul, BitDecrement, BitIncrement, Cbrt, Ceiling, Clamp, CopySign, Cos, Cosh, DivRem, Exp, Floor, FusedMultiplyAdd, IEEERemainder, ILogB, Log, Log10, Log2, Max, MaxMagnitude, Min, MinMagnitude, Pow, ReciprocalEstimate, ReciprocalSqrtEstimate, Round, ScaleB, Sign, Sin, SinCos, Sinh, Sqrt, Tan, Tanh, Truncate |
| `MemberAccessException` |  |
| `Memory<T>` | CopyTo, Equals, GetHashCode, Pin, Slice, ToArray, ToString, TryCopyTo |
| `MemoryExtensions.SpanSplitEnumerator<T>` | GetEnumerator, MoveNext |
| `MemoryExtensions.TryWriteInterpolatedStringHandler` | AppendFormatted, AppendLiteral |
| `MemoryExtensions` | AsMemory, AsSpan, BinarySearch, CommonPrefixLength, CompareTo, Contains, ContainsAny, ContainsAnyExcept, ContainsAnyExceptInRange, ContainsAnyInRange, CopyTo, Count, CountAny, EndsWith, EnumerateLines, EnumerateRunes, Equals, IndexOf, IndexOfAny, IndexOfAnyExcept, IndexOfAnyExceptInRange, IndexOfAnyInRange, IsWhiteSpace, LastIndexOf, LastIndexOfAny, LastIndexOfAnyExcept, LastIndexOfAnyExceptInRange, LastIndexOfAnyInRange, Overlaps, Replace, ReplaceAny, ReplaceAnyExcept, Reverse, SequenceCompareTo, SequenceEqual, Sort, Split, SplitAny, StartsWith, ToLower, ToLowerInvariant, ToUpper, ToUpperInvariant, Trim, TrimEnd, TrimStart, TryWrite |
| `MethodAccessException` |  |
| `MidpointRounding` |  |
| `MissingFieldException` |  |
| `MissingMemberException` | GetObjectData |
| `MissingMethodException` |  |
| `ModuleHandle` | Equals, GetHashCode, GetRuntimeFieldHandleFromMetadataToken, GetRuntimeMethodHandleFromMetadataToken, GetRuntimeTypeHandleFromMetadataToken, ResolveFieldHandle, ResolveMethodHandle, ResolveTypeHandle |
| `MulticastDelegate` | Equals, GetHashCode, GetInvocationList, GetObjectData |
| `MulticastNotSupportedException` |  |
| `NetPipeStyleUriParser` |  |
| `NetTcpStyleUriParser` |  |
| `NewsStyleUriParser` |  |
| `NonSerializedAttribute` |  |
| `NotFiniteNumberException` | GetObjectData |
| `NotImplementedException` |  |
| `NotSupportedException` |  |
| `NullReferenceException` |  |
| `Nullable<T>` | Equals, GetHashCode, GetValueOrDefault, ToString |
| `Nullable` | Compare, Equals, GetUnderlyingType, GetValueRefOrDefaultRef |
| `ObjectDisposedException` | GetObjectData, ThrowIf |
| `Object` | Equals, GetHashCode, GetType, ReferenceEquals, ToString |
| `ObsoleteAttribute` |  |
| `OperatingSystem` | Clone, GetObjectData, IsAndroid, IsAndroidVersionAtLeast, IsBrowser, IsFreeBSD, IsFreeBSDVersionAtLeast, IsIOS, IsIOSVersionAtLeast, IsLinux, IsMacCatalyst, IsMacCatalystVersionAtLeast, IsMacOS, IsMacOSVersionAtLeast, IsOSPlatform, IsOSPlatformVersionAtLeast, IsTvOS, IsTvOSVersionAtLeast, IsWasi, IsWatchOS, IsWatchOSVersionAtLeast, IsWindows, IsWindowsVersionAtLeast, ToString |
| `OperationCanceledException` |  |
| `OutOfMemoryException` |  |
| `OverflowException` |  |
| `ParamArrayAttribute` |  |
| `PlatformID` |  |
| `PlatformNotSupportedException` |  |
| `Predicate<T>` | BeginInvoke, EndInvoke |
| `Progress<T>` |  |
| `Random` | GetHexString, GetItems, GetString, Next, NextBytes, NextDouble, NextInt64, NextSingle, Shuffle |
| `Range` | EndAt, Equals, GetHashCode, GetOffsetAndLength, StartAt, ToString |
| `RankException` |  |
| `ReadOnlyMemory<T>` | CopyTo, Equals, GetHashCode, Pin, Slice, ToArray, ToString, TryCopyTo |
| `ReadOnlySpan<T>.Enumerator` | MoveNext |
| `ReadOnlySpan<T>` | CastUp, CopyTo, Equals, GetEnumerator, GetHashCode, GetPinnableReference, Slice, ToArray, ToString, TryCopyTo |
| `ResolveEventArgs` |  |
| `ResolveEventHandler` | BeginInvoke, EndInvoke |
| `RuntimeArgumentHandle` |  |
| `RuntimeFieldHandle` | Equals, FromIntPtr, GetHashCode, GetObjectData, ToIntPtr |
| `RuntimeMethodHandle` | Equals, FromIntPtr, GetFunctionPointer, GetHashCode, GetObjectData, ToIntPtr |
| `RuntimeTypeHandle` | Equals, FromIntPtr, GetHashCode, GetModuleHandle, GetObjectData, ToIntPtr |
| `SByte` | Abs, Clamp, CompareTo, CopySign, CreateChecked, CreateSaturating, CreateTruncating, DivRem, Equals, GetHashCode, GetTypeCode, IsEvenInteger, IsNegative, IsOddInteger, IsPositive, IsPow2, LeadingZeroCount, Log2, Max, MaxMagnitude, Min, MinMagnitude, Parse, PopCount, RotateLeft, RotateRight, Sign, ToString, TrailingZeroCount, TryFormat, TryParse |
| `STAThreadAttribute` |  |
| `SequencePosition` | Equals, GetHashCode, GetInteger, GetObject |
| `SerializableAttribute` |  |
| `Single` | Abs, Acos, AcosPi, Acosh, Asin, AsinPi, Asinh, Atan, Atan2, Atan2Pi, AtanPi, Atanh, BitDecrement, BitIncrement, Cbrt, Ceiling, Clamp, ClampNative, CompareTo, ConvertToInteger, ConvertToIntegerNative, CopySign, Cos, CosPi, Cosh, CreateChecked, CreateSaturating, CreateTruncating, DegreesToRadians, Equals, Exp, Exp10, Exp10M1, Exp2, Exp2M1, ExpM1, Floor, FusedMultiplyAdd, GetHashCode, GetTypeCode, Hypot, ILogB, Ieee754Remainder, IsEvenInteger, IsFinite, IsInfinity, IsInteger, IsNaN, IsNegative, IsNegativeInfinity, IsNormal, IsOddInteger, IsPositive, IsPositiveInfinity, IsPow2, IsRealNumber, IsSubnormal, Lerp, Log, Log10, Log10P1, Log2, Log2P1, LogP1, Max, MaxMagnitude, MaxMagnitudeNumber, MaxNative, MaxNumber, Min, MinMagnitude, MinMagnitudeNumber, MinNative, MinNumber, MultiplyAddEstimate, Parse, Pow, RadiansToDegrees, ReciprocalEstimate, ReciprocalSqrtEstimate, RootN, Round, ScaleB, Sign, Sin, SinCos, SinCosPi, SinPi, Sinh, Sqrt, Tan, TanPi, Tanh, ToString, Truncate, TryFormat, TryParse |
| `Span<T>.Enumerator` | MoveNext |
| `Span<T>` | Clear, CopyTo, Equals, Fill, GetEnumerator, GetHashCode, GetPinnableReference, Slice, ToArray, ToString, TryCopyTo |
| `StackOverflowException` |  |
| `StringComparer` | Compare, Create, Equals, FromComparison, GetHashCode, IsWellKnownCultureAwareComparer, IsWellKnownOrdinalComparer |
| `StringComparison` |  |
| `StringNormalizationExtensions` | GetNormalizedLength, IsNormalized, Normalize, TryNormalize |
| `StringSplitOptions` |  |
| `String` | Clone, Compare, CompareOrdinal, CompareTo, Concat, Contains, Copy, CopyTo, Create, EndsWith, EnumerateRunes, Equals, Format, GetEnumerator, GetHashCode, GetPinnableReference, GetTypeCode, IndexOf, IndexOfAny, Insert, Intern, IsInterned, IsNormalized, IsNullOrEmpty, IsNullOrWhiteSpace, Join, LastIndexOf, LastIndexOfAny, Normalize, PadLeft, PadRight, Remove, Replace, ReplaceLineEndings, Split, StartsWith, Substring, ToCharArray, ToLower, ToLowerInvariant, ToString, ToUpper, ToUpperInvariant, Trim, TrimEnd, TrimStart, TryCopyTo |
| `SystemException` |  |
| `ThreadStaticAttribute` |  |
| `TimeOnly` | Add, AddHours, AddMinutes, CompareTo, Deconstruct, Equals, FromDateTime, FromTimeSpan, GetHashCode, IsBetween, Parse, ParseExact, ToLongTimeString, ToShortTimeString, ToString, ToTimeSpan, TryFormat, TryParse, TryParseExact |
| `TimeProvider` | CreateTimer, GetElapsedTime, GetLocalNow, GetTimestamp, GetUtcNow |
| `TimeSpan` | Add, Compare, CompareTo, Divide, Duration, Equals, FromDays, FromHours, FromMicroseconds, FromMilliseconds, FromMinutes, FromSeconds, FromTicks, GetHashCode, Multiply, Negate, Parse, ParseExact, Subtract, ToString, TryFormat, TryParse, TryParseExact |
| `TimeZoneInfo.AdjustmentRule` | CreateAdjustmentRule, Equals, GetHashCode |
| `TimeZoneInfo.TransitionTime` | CreateFixedDateRule, CreateFloatingDateRule, Equals, GetHashCode |
| `TimeZoneInfo` | ClearCachedData, ConvertTime, ConvertTimeBySystemTimeZoneId, ConvertTimeFromUtc, ConvertTimeToUtc, CreateCustomTimeZone, Equals, FindSystemTimeZoneById, FromSerializedString, GetAdjustmentRules, GetAmbiguousTimeOffsets, GetHashCode, GetSystemTimeZones, GetUtcOffset, HasSameRules, IsAmbiguousTime, IsDaylightSavingTime, IsInvalidTime, ToSerializedString, ToString, TryConvertIanaIdToWindowsId, TryConvertWindowsIdToIanaId, TryFindSystemTimeZoneById |
| `TimeZoneNotFoundException` |  |
| `TimeZone` | GetDaylightChanges, GetUtcOffset, IsDaylightSavingTime, ToLocalTime, ToUniversalTime |
| `TimeoutException` |  |
| `Tuple<T1, T2, T3, T4, T5, T6, T7, TRest>` | Equals, GetHashCode, ToString |
| `Tuple<T1, T2, T3, T4, T5, T6, T7>` | Equals, GetHashCode, ToString |
| `Tuple<T1, T2, T3, T4, T5, T6>` | Equals, GetHashCode, ToString |
| `Tuple<T1, T2, T3, T4, T5>` | Equals, GetHashCode, ToString |
| `Tuple<T1, T2, T3, T4>` | Equals, GetHashCode, ToString |
| `Tuple<T1, T2, T3>` | Equals, GetHashCode, ToString |
| `Tuple<T1, T2>` | Equals, GetHashCode, ToString |
| `Tuple<T1>` | Equals, GetHashCode, ToString |
| `TupleExtensions` | Deconstruct, ToTuple, ToValueTuple |
| `Tuple` | Create |
| `TypeAccessException` |  |
| `TypeCode` |  |
| `TypeInitializationException` | GetObjectData |
| `TypeLoadException` | GetObjectData |
| `TypeUnloadedException` |  |
| `Type` | Equals, FindInterfaces, FindMembers, GetArrayRank, GetConstructor, GetConstructors, GetDefaultMembers, GetElementType, GetEnumName, GetEnumNames, GetEnumUnderlyingType, GetEnumValues, GetEnumValuesAsUnderlyingType, GetEvent, GetEvents, GetField, GetFields, GetFunctionPointerCallingConventions, GetFunctionPointerParameterTypes, GetFunctionPointerReturnType, GetGenericArguments, GetGenericParameterConstraints, GetGenericTypeDefinition, GetHashCode, GetInterface, GetInterfaceMap, GetInterfaces, GetMember, GetMemberWithSameMetadataDefinitionAs, GetMembers, GetMethod, GetMethods, GetNestedType, GetNestedTypes, GetOptionalCustomModifiers, GetProperties, GetProperty, GetRequiredCustomModifiers, GetType, GetTypeArray, GetTypeCode, GetTypeFromCLSID, GetTypeFromHandle, GetTypeFromProgID, GetTypeHandle, InvokeMember, IsAssignableFrom, IsAssignableTo, IsEnumDefined, IsEquivalentTo, IsInstanceOfType, IsSubclassOf, MakeArrayType, MakeByRefType, MakeGenericMethodParameter, MakeGenericSignatureType, MakeGenericType, MakePointerType, ReflectionOnlyGetType, ToString |
| `TypedReference` | Equals, GetHashCode, GetTargetType, MakeTypedReference, SetTypedReference, TargetTypeToken, ToObject |
| `UInt128` | BigMul, Clamp, CompareTo, CreateChecked, CreateSaturating, CreateTruncating, DivRem, Equals, GetHashCode, IsEvenInteger, IsOddInteger, IsPow2, LeadingZeroCount, Log2, Max, Min, Parse, PopCount, RotateLeft, RotateRight, Sign, ToString, TrailingZeroCount, TryFormat, TryParse |
| `UInt16` | Clamp, CompareTo, CreateChecked, CreateSaturating, CreateTruncating, DivRem, Equals, GetHashCode, GetTypeCode, IsEvenInteger, IsOddInteger, IsPow2, LeadingZeroCount, Log2, Max, Min, Parse, PopCount, RotateLeft, RotateRight, Sign, ToString, TrailingZeroCount, TryFormat, TryParse |
| `UInt32` | BigMul, Clamp, CompareTo, CreateChecked, CreateSaturating, CreateTruncating, DivRem, Equals, GetHashCode, GetTypeCode, IsEvenInteger, IsOddInteger, IsPow2, LeadingZeroCount, Log2, Max, Min, Parse, PopCount, RotateLeft, RotateRight, Sign, ToString, TrailingZeroCount, TryFormat, TryParse |
| `UInt64` | BigMul, Clamp, CompareTo, CreateChecked, CreateSaturating, CreateTruncating, DivRem, Equals, GetHashCode, GetTypeCode, IsEvenInteger, IsOddInteger, IsPow2, LeadingZeroCount, Log2, Max, Min, Parse, PopCount, RotateLeft, RotateRight, Sign, ToString, TrailingZeroCount, TryFormat, TryParse |
| `UIntPtr` | Add, BigMul, Clamp, CompareTo, CreateChecked, CreateSaturating, CreateTruncating, DivRem, Equals, GetHashCode, IsEvenInteger, IsOddInteger, IsPow2, LeadingZeroCount, Log2, Max, Min, Parse, PopCount, RotateLeft, RotateRight, Sign, Subtract, ToPointer, ToString, ToUInt32, ToUInt64, TrailingZeroCount, TryFormat, TryParse |
| `UnauthorizedAccessException` |  |
| `UnhandledExceptionEventArgs` |  |
| `UnhandledExceptionEventHandler` | BeginInvoke, EndInvoke |
| `UriBuilder` | Equals, GetHashCode, ToString |
| `UriComponents` |  |
| `UriCreationOptions` |  |
| `UriFormatException` |  |
| `UriFormat` |  |
| `UriHostNameType` |  |
| `UriKind` |  |
| `UriParser` | IsKnownScheme, Register |
| `UriPartial` |  |
| `UriTypeConverter` | CanConvertFrom, CanConvertTo, ConvertFrom, ConvertTo, IsValid |
| `Uri` | CheckHostName, CheckSchemeName, Compare, Equals, EscapeDataString, EscapeUriString, FromHex, GetComponents, GetHashCode, GetLeftPart, HexEscape, HexUnescape, IsBaseOf, IsHexDigit, IsHexEncoding, IsWellFormedOriginalString, IsWellFormedUriString, MakeRelative, MakeRelativeUri, ToString, TryCreate, TryEscapeDataString, TryFormat, TryUnescapeDataString, UnescapeDataString |
| `ValueTuple<T1, T2, T3, T4, T5, T6, T7, TRest>` | CompareTo, Equals, GetHashCode, ToString |
| `ValueTuple<T1, T2, T3, T4, T5, T6, T7>` | CompareTo, Equals, GetHashCode, ToString |
| `ValueTuple<T1, T2, T3, T4, T5, T6>` | CompareTo, Equals, GetHashCode, ToString |
| `ValueTuple<T1, T2, T3, T4, T5>` | CompareTo, Equals, GetHashCode, ToString |
| `ValueTuple<T1, T2, T3, T4>` | CompareTo, Equals, GetHashCode, ToString |
| `ValueTuple<T1, T2, T3>` | CompareTo, Equals, GetHashCode, ToString |
| `ValueTuple<T1, T2>` | CompareTo, Equals, GetHashCode, ToString |
| `ValueTuple<T1>` | CompareTo, Equals, GetHashCode, ToString |
| `ValueTuple` | CompareTo, Create, Equals, GetHashCode, ToString |
| `ValueType` | Equals, GetHashCode, ToString |
| `Version` | Clone, CompareTo, Equals, GetHashCode, Parse, ToString, TryFormat, TryParse |
| `Void` |  |
| `WeakReference<T>` | GetObjectData, SetTarget, TryGetTarget |
| `WeakReference` | GetObjectData |

## System.Buffers

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.buffers?view=net-10.0)

| Тип | Методы |
|---|---|
| `ArrayBufferWriter<T>` | Advance, Clear, GetMemory, GetSpan, ResetWrittenCount |
| `ArrayPool<T>` | Create, Rent, Return |
| `BuffersExtensions` | CopyTo, PositionOf, ToArray, Write |
| `IBufferWriter<T>` | Advance, GetMemory, GetSpan |
| `IMemoryOwner<T>` |  |
| `IPinnable` | Pin, Unpin |
| `MemoryHandle` | Dispose |
| `MemoryManager<T>` | GetSpan, Pin, Unpin |
| `MemoryPool<T>` | Dispose, Rent |
| `OperationStatus` |  |
| `ReadOnlySequence<T>.Enumerator` | MoveNext |
| `ReadOnlySequence<T>` | GetEnumerator, GetOffset, GetPosition, Slice, ToString, TryGet |
| `ReadOnlySequenceSegment<T>` |  |
| `ReadOnlySpanAction<T, TArg>` | BeginInvoke, EndInvoke |
| `SearchValues<T>` | Contains |
| `SearchValues` | Create |
| `SequenceReader<T>` | Advance, AdvancePast, AdvancePastAny, AdvanceToEnd, IsNext, Rewind, TryAdvanceTo, TryAdvanceToAny, TryCopyTo, TryPeek, TryRead, TryReadExact, TryReadTo, TryReadToAny |
| `SequenceReaderExtensions` | TryReadBigEndian, TryReadLittleEndian |
| `SpanAction<T, TArg>` | BeginInvoke, EndInvoke |
| `StandardFormat` | Equals, GetHashCode, Parse, ToString, TryParse |

## System.Buffers.Binary

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.buffers.binary?view=net-10.0)

| Тип | Методы |
|---|---|
| `BinaryPrimitives` | ReadDoubleBigEndian, ReadDoubleLittleEndian, ReadHalfBigEndian, ReadHalfLittleEndian, ReadInt128BigEndian, ReadInt128LittleEndian, ReadInt16BigEndian, ReadInt16LittleEndian, ReadInt32BigEndian, ReadInt32LittleEndian, ReadInt64BigEndian, ReadInt64LittleEndian, ReadIntPtrBigEndian, ReadIntPtrLittleEndian, ReadSingleBigEndian, ReadSingleLittleEndian, ReadUInt128BigEndian, ReadUInt128LittleEndian, ReadUInt16BigEndian, ReadUInt16LittleEndian, ReadUInt32BigEndian, ReadUInt32LittleEndian, ReadUInt64BigEndian, ReadUInt64LittleEndian, ReadUIntPtrBigEndian, ReadUIntPtrLittleEndian, ReverseEndianness, TryReadDoubleBigEndian, TryReadDoubleLittleEndian, TryReadHalfBigEndian, TryReadHalfLittleEndian, TryReadInt128BigEndian, TryReadInt128LittleEndian, TryReadInt16BigEndian, TryReadInt16LittleEndian, TryReadInt32BigEndian, TryReadInt32LittleEndian, TryReadInt64BigEndian, TryReadInt64LittleEndian, TryReadIntPtrBigEndian, TryReadIntPtrLittleEndian, TryReadSingleBigEndian, TryReadSingleLittleEndian, TryReadUInt128BigEndian, TryReadUInt128LittleEndian, TryReadUInt16BigEndian, TryReadUInt16LittleEndian, TryReadUInt32BigEndian, TryReadUInt32LittleEndian, TryReadUInt64BigEndian, TryReadUInt64LittleEndian, TryReadUIntPtrBigEndian, TryReadUIntPtrLittleEndian, TryWriteDoubleBigEndian, TryWriteDoubleLittleEndian, TryWriteHalfBigEndian, TryWriteHalfLittleEndian, TryWriteInt128BigEndian, TryWriteInt128LittleEndian, TryWriteInt16BigEndian, TryWriteInt16LittleEndian, TryWriteInt32BigEndian, TryWriteInt32LittleEndian, TryWriteInt64BigEndian, TryWriteInt64LittleEndian, TryWriteIntPtrBigEndian, TryWriteIntPtrLittleEndian, TryWriteSingleBigEndian, TryWriteSingleLittleEndian, TryWriteUInt128BigEndian, TryWriteUInt128LittleEndian, TryWriteUInt16BigEndian, TryWriteUInt16LittleEndian, TryWriteUInt32BigEndian, TryWriteUInt32LittleEndian, TryWriteUInt64BigEndian, TryWriteUInt64LittleEndian, TryWriteUIntPtrBigEndian, TryWriteUIntPtrLittleEndian, WriteDoubleBigEndian, WriteDoubleLittleEndian, WriteHalfBigEndian, WriteHalfLittleEndian, WriteInt128BigEndian, WriteInt128LittleEndian, WriteInt16BigEndian, WriteInt16LittleEndian, WriteInt32BigEndian, WriteInt32LittleEndian, WriteInt64BigEndian, WriteInt64LittleEndian, WriteIntPtrBigEndian, WriteIntPtrLittleEndian, WriteSingleBigEndian, WriteSingleLittleEndian, WriteUInt128BigEndian, WriteUInt128LittleEndian, WriteUInt16BigEndian, WriteUInt16LittleEndian, WriteUInt32BigEndian, WriteUInt32LittleEndian, WriteUInt64BigEndian, WriteUInt64LittleEndian, WriteUIntPtrBigEndian, WriteUIntPtrLittleEndian |

## System.Buffers.Text

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.buffers.text?view=net-10.0)

| Тип | Методы |
|---|---|
| `Base64Url` | DecodeFromChars, DecodeFromUtf8, DecodeFromUtf8InPlace, EncodeToChars, EncodeToString, EncodeToUtf8, GetEncodedLength, GetMaxDecodedLength, IsValid, TryDecodeFromChars, TryDecodeFromUtf8, TryEncodeToChars, TryEncodeToUtf8, TryEncodeToUtf8InPlace |
| `Base64` | DecodeFromUtf8, DecodeFromUtf8InPlace, EncodeToUtf8, EncodeToUtf8InPlace, GetMaxDecodedFromUtf8Length, GetMaxEncodedToUtf8Length, IsValid |
| `Utf8Formatter` | TryFormat |
| `Utf8Parser` | TryParse |

## System.CodeDom.Compiler

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.codedom.compiler?view=net-10.0)

| Тип | Методы |
|---|---|
| `GeneratedCodeAttribute` |  |
| `IndentedTextWriter` | Close, DisposeAsync, Flush, FlushAsync, Write, WriteAsync, WriteLine, WriteLineAsync, WriteLineNoTabs, WriteLineNoTabsAsync |

## System.Collections

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.collections?view=net-10.0)

| Тип | Методы |
|---|---|
| `ArrayList` | Adapter, Add, AddRange, BinarySearch, Clear, Clone, Contains, CopyTo, FixedSize, GetEnumerator, GetRange, IndexOf, Insert, InsertRange, LastIndexOf, ReadOnly, Remove, RemoveAt, RemoveRange, Repeat, Reverse, SetRange, Sort, Synchronized, ToArray, TrimToSize |
| `BitArray` | And, Clone, CopyTo, Get, GetEnumerator, HasAllSet, HasAnySet, LeftShift, Not, Or, RightShift, Set, SetAll, Xor |
| `CaseInsensitiveComparer` | Compare |
| `CaseInsensitiveHashCodeProvider` | GetHashCode |
| `CollectionBase` | Clear, GetEnumerator, RemoveAt |
| `Comparer` | Compare, GetObjectData |
| `DictionaryBase` | Clear, CopyTo, GetEnumerator |
| `DictionaryEntry` | Deconstruct |
| `Hashtable` | Add, Clear, Clone, Contains, ContainsKey, ContainsValue, CopyTo, GetEnumerator, GetObjectData, OnDeserialization, Remove, Synchronized |
| `ICollection` | CopyTo |
| `IComparer` | Compare |
| `IDictionaryEnumerator` |  |
| `IDictionary` | Add, Clear, Contains, GetEnumerator, Remove |
| `IEnumerable` | GetEnumerator |
| `IEnumerator` | MoveNext, Reset |
| `IEqualityComparer` | Equals, GetHashCode |
| `IHashCodeProvider` | GetHashCode |
| `IList` | Add, Clear, Contains, IndexOf, Insert, Remove, RemoveAt |
| `IStructuralComparable` | CompareTo |
| `IStructuralEquatable` | Equals, GetHashCode |
| `Queue` | Clear, Clone, Contains, CopyTo, Dequeue, Enqueue, GetEnumerator, Peek, Synchronized, ToArray, TrimToSize |
| `ReadOnlyCollectionBase` | GetEnumerator |
| `SortedList` | Add, Clear, Clone, Contains, ContainsKey, ContainsValue, CopyTo, GetByIndex, GetEnumerator, GetKey, GetKeyList, GetValueList, IndexOfKey, IndexOfValue, Remove, RemoveAt, SetByIndex, Synchronized, TrimToSize |
| `Stack` | Clear, Clone, Contains, CopyTo, GetEnumerator, Peek, Pop, Push, Synchronized, ToArray |
| `StructuralComparisons` |  |

## System.Collections.Concurrent

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.collections.concurrent?view=net-10.0)

| Тип | Методы |
|---|---|
| `BlockingCollection<T>` | Add, AddToAny, CompleteAdding, CopyTo, Dispose, GetConsumingEnumerable, Take, TakeFromAny, ToArray, TryAdd, TryAddToAny, TryTake, TryTakeFromAny |
| `ConcurrentBag<T>` | Add, Clear, CopyTo, GetEnumerator, ToArray, TryPeek, TryTake |
| `ConcurrentDictionary<TKey, TValue>.AlternateLookup<TAlternateKey>` | ContainsKey, TryAdd, TryGetValue, TryRemove |
| `ConcurrentDictionary<TKey, TValue>` | AddOrUpdate, Clear, ContainsKey, GetAlternateLookup, GetEnumerator, GetOrAdd, ToArray, TryAdd, TryGetAlternateLookup, TryGetValue, TryRemove, TryUpdate |
| `ConcurrentQueue<T>` | Clear, CopyTo, Enqueue, GetEnumerator, ToArray, TryDequeue, TryPeek |
| `ConcurrentStack<T>` | Clear, CopyTo, GetEnumerator, Push, PushRange, ToArray, TryPeek, TryPop, TryPopRange |
| `EnumerablePartitionerOptions` |  |
| `IProducerConsumerCollection<T>` | CopyTo, ToArray, TryAdd, TryTake |
| `OrderablePartitioner<TSource>` | GetDynamicPartitions, GetOrderableDynamicPartitions, GetOrderablePartitions, GetPartitions |
| `Partitioner<TSource>` | GetDynamicPartitions, GetPartitions |
| `Partitioner` | Create |

## System.Collections.Frozen

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.collections.frozen?view=net-10.0)

| Тип | Методы |
|---|---|
| `FrozenDictionary<TKey, TValue>.AlternateLookup<TAlternateKey>` | ContainsKey, TryGetValue |
| `FrozenDictionary<TKey, TValue>.Enumerator` | MoveNext |
| `FrozenDictionary<TKey, TValue>` | ContainsKey, CopyTo, GetAlternateLookup, GetEnumerator, GetValueRefOrNullRef, TryGetAlternateLookup, TryGetValue |
| `FrozenDictionary` | Create, ToFrozenDictionary |
| `FrozenSet<T>.AlternateLookup<TAlternate>` | Contains, TryGetValue |
| `FrozenSet<T>.Enumerator` | MoveNext |
| `FrozenSet<T>` | Contains, CopyTo, GetAlternateLookup, GetEnumerator, IsProperSubsetOf, IsProperSupersetOf, IsSubsetOf, IsSupersetOf, Overlaps, SetEquals, TryGetAlternateLookup, TryGetValue |
| `FrozenSet` | Create, ToFrozenSet |

## System.Collections.Generic

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.collections.generic?view=net-10.0)

| Тип | Методы |
|---|---|
| `CollectionExtensions` | AddRange, AsReadOnly, CopyTo, GetValueOrDefault, InsertRange, Remove, TryAdd |
| `Comparer<T>` | Compare, Create |
| `Dictionary<TKey, TValue>.AlternateLookup<TAlternateKey>` | ContainsKey, Remove, TryAdd, TryGetValue |
| `Dictionary<TKey, TValue>.Enumerator` | Dispose, MoveNext |
| `Dictionary<TKey, TValue>.KeyCollection.Enumerator` | Dispose, MoveNext |
| `Dictionary<TKey, TValue>.KeyCollection` | Contains, CopyTo, GetEnumerator |
| `Dictionary<TKey, TValue>.ValueCollection.Enumerator` | Dispose, MoveNext |
| `Dictionary<TKey, TValue>.ValueCollection` | CopyTo, GetEnumerator |
| `Dictionary<TKey, TValue>` | Add, Clear, ContainsKey, ContainsValue, EnsureCapacity, GetAlternateLookup, GetEnumerator, GetObjectData, OnDeserialization, Remove, TrimExcess, TryAdd, TryGetAlternateLookup, TryGetValue |
| `EqualityComparer<T>` | Create, Equals, GetHashCode |
| `HashSet<T>.AlternateLookup<TAlternate>` | Add, Contains, Remove, TryGetValue |
| `HashSet<T>.Enumerator` | Dispose, MoveNext |
| `HashSet<T>` | Add, Clear, Contains, CopyTo, CreateSetComparer, EnsureCapacity, ExceptWith, GetAlternateLookup, GetEnumerator, GetObjectData, IntersectWith, IsProperSubsetOf, IsProperSupersetOf, IsSubsetOf, IsSupersetOf, OnDeserialization, Overlaps, Remove, RemoveWhere, SetEquals, SymmetricExceptWith, TrimExcess, TryGetAlternateLookup, TryGetValue, UnionWith |
| `IAlternateEqualityComparer<TAlternate, T>` | Create, Equals, GetHashCode |
| `IAsyncEnumerable<T>` | GetAsyncEnumerator |
| `IAsyncEnumerator<T>` | MoveNextAsync |
| `ICollection<T>` | Add, Clear, Contains, CopyTo, Remove |
| `IComparer<T>` | Compare |
| `IDictionary<TKey, TValue>` | Add, ContainsKey, Remove, TryGetValue |
| `IEnumerable<T>` | GetEnumerator |
| `IEnumerator<T>` |  |
| `IEqualityComparer<T>` | Equals, GetHashCode |
| `IList<T>` | IndexOf, Insert, RemoveAt |
| `IReadOnlyCollection<T>` |  |
| `IReadOnlyDictionary<TKey, TValue>` | ContainsKey, TryGetValue |
| `IReadOnlyList<T>` |  |
| `IReadOnlySet<T>` | Contains, IsProperSubsetOf, IsProperSupersetOf, IsSubsetOf, IsSupersetOf, Overlaps, SetEquals |
| `ISet<T>` | Add, ExceptWith, IntersectWith, IsProperSubsetOf, IsProperSupersetOf, IsSubsetOf, IsSupersetOf, Overlaps, SetEquals, SymmetricExceptWith, UnionWith |
| `KeyNotFoundException` |  |
| `KeyValuePair<TKey, TValue>` | Deconstruct, ToString |
| `KeyValuePair` | Create |
| `LinkedList<T>.Enumerator` | Dispose, MoveNext |
| `LinkedList<T>` | AddAfter, AddBefore, AddFirst, AddLast, Clear, Contains, CopyTo, Find, FindLast, GetEnumerator, GetObjectData, OnDeserialization, Remove, RemoveFirst, RemoveLast |
| `LinkedListNode<T>` |  |
| `List<T>.Enumerator` | Dispose, MoveNext |
| `List<T>` | Add, AddRange, AsReadOnly, BinarySearch, Clear, Contains, ConvertAll, CopyTo, EnsureCapacity, Exists, Find, FindAll, FindIndex, FindLast, FindLastIndex, ForEach, GetEnumerator, GetRange, IndexOf, Insert, InsertRange, LastIndexOf, Remove, RemoveAll, RemoveAt, RemoveRange, Reverse, Slice, Sort, ToArray, TrimExcess, TrueForAll |
| `OrderedDictionary<TKey, TValue>.Enumerator` | MoveNext |
| `OrderedDictionary<TKey, TValue>.KeyCollection.Enumerator` | MoveNext |
| `OrderedDictionary<TKey, TValue>.KeyCollection` | Contains, CopyTo, GetEnumerator |
| `OrderedDictionary<TKey, TValue>.ValueCollection.Enumerator` | MoveNext |
| `OrderedDictionary<TKey, TValue>.ValueCollection` | CopyTo, GetEnumerator |
| `OrderedDictionary<TKey, TValue>` | Add, Clear, ContainsKey, ContainsValue, EnsureCapacity, GetAt, GetEnumerator, IndexOf, Insert, Remove, RemoveAt, SetAt, TrimExcess, TryAdd, TryGetValue |
| `PriorityQueue<TElement, TPriority>.UnorderedItemsCollection.Enumerator` | Dispose, MoveNext |
| `PriorityQueue<TElement, TPriority>.UnorderedItemsCollection` | GetEnumerator |
| `PriorityQueue<TElement, TPriority>` | Clear, Dequeue, DequeueEnqueue, Enqueue, EnqueueDequeue, EnqueueRange, EnsureCapacity, Peek, Remove, TrimExcess, TryDequeue, TryPeek |
| `Queue<T>.Enumerator` | Dispose, MoveNext |
| `Queue<T>` | Clear, Contains, CopyTo, Dequeue, Enqueue, EnsureCapacity, GetEnumerator, Peek, ToArray, TrimExcess, TryDequeue, TryPeek |
| `ReferenceEqualityComparer` | Equals, GetHashCode |
| `SortedDictionary<TKey, TValue>.Enumerator` | Dispose, MoveNext |
| `SortedDictionary<TKey, TValue>.KeyCollection.Enumerator` | Dispose, MoveNext |
| `SortedDictionary<TKey, TValue>.KeyCollection` | Contains, CopyTo, GetEnumerator |
| `SortedDictionary<TKey, TValue>.ValueCollection.Enumerator` | Dispose, MoveNext |
| `SortedDictionary<TKey, TValue>.ValueCollection` | CopyTo, GetEnumerator |
| `SortedDictionary<TKey, TValue>` | Add, Clear, ContainsKey, ContainsValue, CopyTo, GetEnumerator, Remove, TryGetValue |
| `SortedList<TKey, TValue>` | Add, Clear, ContainsKey, ContainsValue, GetEnumerator, GetKeyAtIndex, GetValueAtIndex, IndexOfKey, IndexOfValue, Remove, RemoveAt, SetValueAtIndex, TrimExcess, TryGetValue |
| `SortedSet<T>.Enumerator` | Dispose, MoveNext |
| `SortedSet<T>` | Add, Clear, Contains, CopyTo, CreateSetComparer, ExceptWith, GetEnumerator, GetViewBetween, IntersectWith, IsProperSubsetOf, IsProperSupersetOf, IsSubsetOf, IsSupersetOf, Overlaps, Remove, RemoveWhere, Reverse, SetEquals, SymmetricExceptWith, TryGetValue, UnionWith |
| `Stack<T>.Enumerator` | Dispose, MoveNext |
| `Stack<T>` | Clear, Contains, CopyTo, EnsureCapacity, GetEnumerator, Peek, Pop, Push, ToArray, TrimExcess, TryPeek, TryPop |

## System.Collections.Immutable

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.collections.immutable?view=net-10.0)

| Тип | Методы |
|---|---|
| `IImmutableDictionary<TKey, TValue>` | Add, AddRange, Clear, Contains, Remove, RemoveRange, SetItem, SetItems, TryGetKey |
| `IImmutableList<T>` | Add, AddRange, Clear, IndexOf, Insert, InsertRange, LastIndexOf, Remove, RemoveAll, RemoveAt, RemoveRange, Replace, SetItem |
| `IImmutableQueue<T>` | Clear, Dequeue, Enqueue, Peek |
| `IImmutableSet<T>` | Add, Clear, Contains, Except, Intersect, IsProperSubsetOf, IsProperSupersetOf, IsSubsetOf, IsSupersetOf, Overlaps, Remove, SetEquals, SymmetricExcept, TryGetValue, Union |
| `IImmutableStack<T>` | Clear, Peek, Pop, Push |
| `ImmutableArray<T>.Builder` | Add, AddRange, Clear, Contains, CopyTo, DrainToImmutable, GetEnumerator, IndexOf, Insert, InsertRange, ItemRef, LastIndexOf, MoveToImmutable, Remove, RemoveAll, RemoveAt, RemoveRange, Replace, Reverse, Sort, ToArray, ToImmutable |
| `ImmutableArray<T>.Enumerator` | MoveNext |
| `ImmutableArray<T>` | Add, AddRange, As, AsMemory, AsSpan, CastArray, CastUp, Clear, Contains, CopyTo, Equals, GetEnumerator, GetHashCode, IndexOf, Insert, InsertRange, ItemRef, LastIndexOf, OfType, Remove, RemoveAll, RemoveAt, RemoveRange, Replace, SetItem, Slice, Sort, ToBuilder |
| `ImmutableArray` | BinarySearch, Create, CreateBuilder, CreateRange, ToImmutableArray |
| `ImmutableDictionary<TKey, TValue>.Builder` | Add, AddRange, Clear, Contains, ContainsKey, ContainsValue, GetEnumerator, GetValueOrDefault, Remove, RemoveRange, ToImmutable, TryGetKey, TryGetValue |
| `ImmutableDictionary<TKey, TValue>.Enumerator` | Dispose, MoveNext, Reset |
| `ImmutableDictionary<TKey, TValue>` | Add, AddRange, Clear, Contains, ContainsKey, ContainsValue, GetEnumerator, Remove, RemoveRange, SetItem, SetItems, ToBuilder, TryGetKey, TryGetValue, WithComparers |
| `ImmutableDictionary` | Contains, Create, CreateBuilder, CreateRange, CreateRangeWithOverwrite, GetValueOrDefault, ToImmutableDictionary |
| `ImmutableHashSet<T>.Builder` | Add, Clear, Contains, ExceptWith, GetEnumerator, IntersectWith, IsProperSubsetOf, IsProperSupersetOf, IsSubsetOf, IsSupersetOf, Overlaps, Remove, SetEquals, SymmetricExceptWith, ToImmutable, TryGetValue, UnionWith |
| `ImmutableHashSet<T>.Enumerator` | Dispose, MoveNext, Reset |
| `ImmutableHashSet<T>` | Add, Clear, Contains, Except, GetEnumerator, Intersect, IsProperSubsetOf, IsProperSupersetOf, IsSubsetOf, IsSupersetOf, Overlaps, Remove, SetEquals, SymmetricExcept, ToBuilder, TryGetValue, Union, WithComparer |
| `ImmutableHashSet` | Create, CreateBuilder, CreateRange, ToImmutableHashSet |
| `ImmutableInterlocked` | AddOrUpdate, Enqueue, GetOrAdd, InterlockedCompareExchange, InterlockedExchange, InterlockedInitialize, Push, TryAdd, TryDequeue, TryPop, TryRemove, TryUpdate, Update |
| `ImmutableList<T>.Builder` | Add, AddRange, BinarySearch, Clear, Contains, ConvertAll, CopyTo, Exists, Find, FindAll, FindIndex, FindLast, FindLastIndex, ForEach, GetEnumerator, GetRange, IndexOf, Insert, InsertRange, ItemRef, LastIndexOf, Remove, RemoveAll, RemoveAt, RemoveRange, Replace, Reverse, Sort, ToImmutable, TrueForAll |
| `ImmutableList<T>.Enumerator` | Dispose, MoveNext, Reset |
| `ImmutableList<T>` | Add, AddRange, BinarySearch, Clear, Contains, ConvertAll, CopyTo, Exists, Find, FindAll, FindIndex, FindLast, FindLastIndex, ForEach, GetEnumerator, GetRange, IndexOf, Insert, InsertRange, ItemRef, LastIndexOf, Remove, RemoveAll, RemoveAt, RemoveRange, Replace, Reverse, SetItem, Sort, ToBuilder, TrueForAll |
| `ImmutableList` | Create, CreateBuilder, CreateRange, IndexOf, LastIndexOf, Remove, RemoveRange, Replace, ToImmutableList |
| `ImmutableQueue<T>.Enumerator` | MoveNext |
| `ImmutableQueue<T>` | Clear, Dequeue, Enqueue, GetEnumerator, Peek, PeekRef |
| `ImmutableQueue` | Create, CreateRange, Dequeue |
| `ImmutableSortedDictionary<TKey, TValue>.Builder` | Add, AddRange, Clear, Contains, ContainsKey, ContainsValue, GetEnumerator, GetValueOrDefault, Remove, RemoveRange, ToImmutable, TryGetKey, TryGetValue, ValueRef |
| `ImmutableSortedDictionary<TKey, TValue>.Enumerator` | Dispose, MoveNext, Reset |
| `ImmutableSortedDictionary<TKey, TValue>` | Add, AddRange, Clear, Contains, ContainsKey, ContainsValue, GetEnumerator, Remove, RemoveRange, SetItem, SetItems, ToBuilder, TryGetKey, TryGetValue, ValueRef, WithComparers |
| `ImmutableSortedDictionary` | Create, CreateBuilder, CreateRange, ToImmutableSortedDictionary |
| `ImmutableSortedSet<T>.Builder` | Add, Clear, Contains, ExceptWith, GetEnumerator, IndexOf, IntersectWith, IsProperSubsetOf, IsProperSupersetOf, IsSubsetOf, IsSupersetOf, ItemRef, Overlaps, Remove, Reverse, SetEquals, SymmetricExceptWith, ToImmutable, TryGetValue, UnionWith |
| `ImmutableSortedSet<T>.Enumerator` | Dispose, MoveNext, Reset |
| `ImmutableSortedSet<T>` | Add, Clear, Contains, Except, GetEnumerator, IndexOf, Intersect, IsProperSubsetOf, IsProperSupersetOf, IsSubsetOf, IsSupersetOf, ItemRef, Overlaps, Remove, Reverse, SetEquals, SymmetricExcept, ToBuilder, TryGetValue, Union, WithComparer |
| `ImmutableSortedSet` | Create, CreateBuilder, CreateRange, ToImmutableSortedSet |
| `ImmutableStack<T>.Enumerator` | MoveNext |
| `ImmutableStack<T>` | Clear, GetEnumerator, Peek, PeekRef, Pop, Push |
| `ImmutableStack` | Create, CreateRange, Pop |

## System.Collections.ObjectModel

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.collections.objectmodel?view=net-10.0)

| Тип | Методы |
|---|---|
| `Collection<T>` | Add, Clear, Contains, CopyTo, GetEnumerator, IndexOf, Insert, Remove, RemoveAt |
| `KeyedCollection<TKey, TItem>` | Contains, Remove, TryGetValue |
| `ObservableCollection<T>` | Move |
| `ReadOnlyCollection<T>` | Contains, CopyTo, GetEnumerator, IndexOf |
| `ReadOnlyCollection` | CreateCollection, CreateSet |
| `ReadOnlyDictionary<TKey, TValue>.KeyCollection` | Contains, CopyTo, GetEnumerator |
| `ReadOnlyDictionary<TKey, TValue>.ValueCollection` | CopyTo, GetEnumerator |
| `ReadOnlyDictionary<TKey, TValue>` | ContainsKey, GetEnumerator, TryGetValue |
| `ReadOnlyObservableCollection<T>` |  |
| `ReadOnlySet<T>` | Contains, GetEnumerator, IsProperSubsetOf, IsProperSupersetOf, IsSubsetOf, IsSupersetOf, Overlaps, SetEquals |

## System.Collections.Specialized

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.collections.specialized?view=net-10.0)

| Тип | Методы |
|---|---|
| `BitVector32.Section` | Equals, GetHashCode, ToString |
| `BitVector32` | CreateMask, CreateSection, Equals, GetHashCode, ToString |
| `CollectionsUtil` | CreateCaseInsensitiveHashtable, CreateCaseInsensitiveSortedList |
| `HybridDictionary` | Add, Clear, Contains, CopyTo, GetEnumerator, Remove |
| `INotifyCollectionChanged` |  |
| `IOrderedDictionary` | GetEnumerator, Insert, RemoveAt |
| `ListDictionary` | Add, Clear, Contains, CopyTo, GetEnumerator, Remove |
| `NameObjectCollectionBase.KeysCollection` | Get, GetEnumerator |
| `NameObjectCollectionBase` | GetEnumerator, GetObjectData, OnDeserialization |
| `NameValueCollection` | Add, Clear, CopyTo, Get, GetKey, GetValues, HasKeys, Remove, Set |
| `NotifyCollectionChangedAction` |  |
| `NotifyCollectionChangedEventArgs` |  |
| `NotifyCollectionChangedEventHandler` | BeginInvoke, EndInvoke |
| `OrderedDictionary` | Add, AsReadOnly, Clear, Contains, CopyTo, GetEnumerator, GetObjectData, Insert, Remove, RemoveAt |
| `StringCollection` | Add, AddRange, Clear, Contains, CopyTo, GetEnumerator, IndexOf, Insert, Remove, RemoveAt |
| `StringDictionary` | Add, Clear, ContainsKey, ContainsValue, CopyTo, GetEnumerator, Remove |
| `StringEnumerator` | MoveNext, Reset |

## System.ComponentModel

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.componentmodel?view=net-10.0)

| Тип | Методы |
|---|---|
| `AddingNewEventArgs` |  |
| `AddingNewEventHandler` | BeginInvoke, EndInvoke |
| `AmbientValueAttribute` | Equals, GetHashCode |
| `ArrayConverter` | ConvertTo, GetProperties, GetPropertiesSupported |
| `AsyncCompletedEventArgs` |  |
| `AsyncCompletedEventHandler` | BeginInvoke, EndInvoke |
| `AsyncOperationManager` | CreateOperation |
| `AsyncOperation` | OperationCompleted, Post, PostOperationCompleted |
| `AttributeCollection` | Contains, CopyTo, FromExisting, GetEnumerator, Matches |
| `AttributeProviderAttribute` |  |
| `BackgroundWorker` | CancelAsync, ReportProgress, RunWorkerAsync |
| `BaseNumberConverter` | CanConvertFrom, CanConvertTo, ConvertFrom, ConvertTo |
| `BindableAttribute` | Equals, GetHashCode, IsDefaultAttribute |
| `BindableSupport` |  |
| `BindingDirection` |  |
| `BindingList<T>` | AddNew, CancelNew, EndNew, ResetBindings, ResetItem |
| `BooleanConverter` | CanConvertFrom, ConvertFrom, GetStandardValues, GetStandardValuesExclusive, GetStandardValuesSupported |
| `BrowsableAttribute` | Equals, GetHashCode, IsDefaultAttribute |
| `ByteConverter` |  |
| `CancelEventArgs` |  |
| `CancelEventHandler` | BeginInvoke, EndInvoke |
| `CategoryAttribute` | Equals, GetHashCode, IsDefaultAttribute |
| `CharConverter` | CanConvertFrom, ConvertFrom, ConvertTo |
| `CollectionChangeAction` |  |
| `CollectionChangeEventArgs` |  |
| `CollectionChangeEventHandler` | BeginInvoke, EndInvoke |
| `CollectionConverter` | ConvertTo, GetProperties |
| `ComplexBindingPropertiesAttribute` | Equals, GetHashCode |
| `ComponentCollection` | CopyTo |
| `ComponentConverter` | GetProperties, GetPropertiesSupported |
| `ComponentEditor` | EditComponent |
| `ComponentResourceManager` | ApplyResources, ApplyResourcesToRegisteredType |
| `Component` | Dispose, ToString |
| `ContainerFilterService` | FilterComponents |
| `Container` | Add, Dispose, Remove |
| `CultureInfoConverter` | CanConvertFrom, CanConvertTo, ConvertFrom, ConvertTo, GetStandardValues, GetStandardValuesExclusive, GetStandardValuesSupported |
| `CustomTypeDescriptor` | GetAttributes, GetClassName, GetComponentName, GetConverter, GetConverterFromRegisteredType, GetDefaultEvent, GetDefaultProperty, GetEditor, GetEvents, GetEventsFromRegisteredType, GetProperties, GetPropertiesFromRegisteredType, GetPropertyOwner |
| `DataErrorsChangedEventArgs` |  |
| `DataObjectAttribute` | Equals, GetHashCode, IsDefaultAttribute |
| `DataObjectFieldAttribute` | Equals, GetHashCode |
| `DataObjectMethodAttribute` | Equals, GetHashCode, Match |
| `DataObjectMethodType` |  |
| `DateOnlyConverter` | CanConvertFrom, CanConvertTo, ConvertFrom, ConvertTo |
| `DateTimeConverter` | CanConvertFrom, CanConvertTo, ConvertFrom, ConvertTo |
| `DateTimeOffsetConverter` | CanConvertFrom, CanConvertTo, ConvertFrom, ConvertTo |
| `DecimalConverter` | CanConvertTo, ConvertTo |
| `DefaultBindingPropertyAttribute` | Equals, GetHashCode |
| `DefaultEventAttribute` | Equals, GetHashCode |
| `DefaultPropertyAttribute` | Equals, GetHashCode |
| `DefaultValueAttribute` | Equals, GetHashCode |
| `DescriptionAttribute` | Equals, GetHashCode, IsDefaultAttribute |
| `DesignOnlyAttribute` | Equals, GetHashCode, IsDefaultAttribute |
| `DesignTimeVisibleAttribute` | Equals, GetHashCode, IsDefaultAttribute |
| `DesignerAttribute` | Equals, GetHashCode |
| `DesignerCategoryAttribute` | Equals, GetHashCode, IsDefaultAttribute |
| `DesignerSerializationVisibilityAttribute` | Equals, GetHashCode, IsDefaultAttribute |
| `DesignerSerializationVisibility` |  |
| `DisplayNameAttribute` | Equals, GetHashCode, IsDefaultAttribute |
| `DoWorkEventArgs` |  |
| `DoWorkEventHandler` | BeginInvoke, EndInvoke |
| `DoubleConverter` |  |
| `EditorAttribute` | Equals, GetHashCode |
| `EditorBrowsableAttribute` | Equals, GetHashCode |
| `EditorBrowsableState` |  |
| `EnumConverter` | CanConvertFrom, CanConvertTo, ConvertFrom, ConvertTo, GetStandardValues, GetStandardValuesExclusive, GetStandardValuesSupported, IsValid |
| `EventDescriptorCollection` | Add, Clear, Contains, Find, GetEnumerator, IndexOf, Insert, Remove, RemoveAt, Sort |
| `EventDescriptor` | AddEventHandler, RemoveEventHandler |
| `EventHandlerList` | AddHandler, AddHandlers, Dispose, RemoveHandler |
| `ExpandableObjectConverter` | GetProperties, GetPropertiesSupported |
| `ExtenderProvidedPropertyAttribute` | Equals, GetHashCode, IsDefaultAttribute |
| `GuidConverter` | CanConvertFrom, CanConvertTo, ConvertFrom, ConvertTo |
| `HalfConverter` |  |
| `HandledEventArgs` |  |
| `HandledEventHandler` | BeginInvoke, EndInvoke |
| `IBindingListView` | ApplySort, RemoveFilter |
| `IBindingList` | AddIndex, AddNew, ApplySort, Find, RemoveIndex, RemoveSort |
| `ICancelAddNew` | CancelNew, EndNew |
| `IChangeTracking` | AcceptChanges |
| `IComNativeDescriptorHandler` | GetAttributes, GetClassName, GetConverter, GetDefaultEvent, GetDefaultProperty, GetEditor, GetEvents, GetName, GetProperties, GetPropertyValue |
| `IComponent` |  |
| `IContainer` | Add, Remove |
| `ICustomTypeDescriptor` | GetAttributes, GetClassName, GetComponentName, GetConverter, GetConverterFromRegisteredType, GetDefaultEvent, GetDefaultProperty, GetEditor, GetEvents, GetEventsFromRegisteredType, GetProperties, GetPropertiesFromRegisteredType, GetPropertyOwner |
| `IDataErrorInfo` |  |
| `IEditableObject` | BeginEdit, CancelEdit, EndEdit |
| `IExtenderProvider` | CanExtend |
| `IIntellisenseBuilder` | Show |
| `IListSource` | GetList |
| `INestedContainer` |  |
| `INestedSite` |  |
| `INotifyDataErrorInfo` | GetErrors |
| `INotifyPropertyChanged` |  |
| `INotifyPropertyChanging` |  |
| `IRaiseItemChangedEvents` |  |
| `IRevertibleChangeTracking` | RejectChanges |
| `ISite` |  |
| `ISupportInitializeNotification` |  |
| `ISupportInitialize` | BeginInit, EndInit |
| `ISynchronizeInvoke` | BeginInvoke, EndInvoke, Invoke |
| `ITypeDescriptorContext` | OnComponentChanged, OnComponentChanging |
| `ITypedList` | GetItemProperties, GetListName |
| `ImmutableObjectAttribute` | Equals, GetHashCode, IsDefaultAttribute |
| `InheritanceAttribute` | Equals, GetHashCode, IsDefaultAttribute, ToString |
| `InheritanceLevel` |  |
| `InitializationEventAttribute` |  |
| `InstallerTypeAttribute` | Equals, GetHashCode |
| `InstanceCreationEditor` | CreateInstance |
| `Int128Converter` |  |
| `Int16Converter` |  |
| `Int32Converter` |  |
| `Int64Converter` |  |
| `InvalidAsynchronousStateException` |  |
| `InvalidEnumArgumentException` |  |
| `LicFileLicenseProvider` | GetLicense |
| `LicenseContext` | GetSavedLicenseKey, GetService, SetSavedLicenseKey |
| `LicenseException` | GetObjectData |
| `LicenseManager` | CreateWithContext, IsLicensed, IsValid, LockContext, UnlockContext, Validate |
| `LicenseProviderAttribute` | Equals, GetHashCode |
| `LicenseProvider` | GetLicense |
| `LicenseUsageMode` |  |
| `License` | Dispose |
| `ListBindableAttribute` | Equals, GetHashCode, IsDefaultAttribute |
| `ListChangedEventArgs` |  |
| `ListChangedEventHandler` | BeginInvoke, EndInvoke |
| `ListChangedType` |  |
| `ListSortDescriptionCollection` | Contains, CopyTo, IndexOf |
| `ListSortDescription` |  |
| `ListSortDirection` |  |
| `LocalizableAttribute` | Equals, GetHashCode, IsDefaultAttribute |
| `LookupBindingPropertiesAttribute` | Equals, GetHashCode |
| `MarshalByValueComponent` | Dispose, GetService, ToString |
| `MaskedTextProvider` | Add, Clear, Clone, FindAssignedEditPositionFrom, FindAssignedEditPositionInRange, FindEditPositionFrom, FindEditPositionInRange, FindNonEditPositionFrom, FindNonEditPositionInRange, FindUnassignedEditPositionFrom, FindUnassignedEditPositionInRange, GetOperationResultFromHint, InsertAt, IsAvailablePosition, IsEditPosition, IsValidInputChar, IsValidMaskChar, IsValidPasswordChar, Remove, RemoveAt, Replace, Set, ToDisplayString, ToString, VerifyChar, VerifyEscapeChar, VerifyString |
| `MaskedTextResultHint` |  |
| `MemberDescriptor` | Equals, GetHashCode |
| `MergablePropertyAttribute` | Equals, GetHashCode, IsDefaultAttribute |
| `MultilineStringConverter` | ConvertTo, GetProperties, GetPropertiesSupported |
| `NestedContainer` |  |
| `NotifyParentPropertyAttribute` | Equals, GetHashCode, IsDefaultAttribute |
| `NullableConverter` | CanConvertFrom, CanConvertTo, ConvertFrom, ConvertTo, CreateInstance, GetCreateInstanceSupported, GetProperties, GetPropertiesSupported, GetStandardValues, GetStandardValuesExclusive, GetStandardValuesSupported, IsValid |
| `ParenthesizePropertyNameAttribute` | Equals, GetHashCode, IsDefaultAttribute |
| `PasswordPropertyTextAttribute` | Equals, GetHashCode, IsDefaultAttribute |
| `ProgressChangedEventArgs` |  |
| `ProgressChangedEventHandler` | BeginInvoke, EndInvoke |
| `PropertyChangedEventArgs` |  |
| `PropertyChangedEventHandler` | BeginInvoke, EndInvoke |
| `PropertyChangingEventArgs` |  |
| `PropertyChangingEventHandler` | BeginInvoke, EndInvoke |
| `PropertyDescriptorCollection` | Add, Clear, Contains, CopyTo, Find, GetEnumerator, IndexOf, Insert, Remove, RemoveAt, Sort |
| `PropertyDescriptor` | AddValueChanged, CanResetValue, Equals, GetChildProperties, GetEditor, GetHashCode, GetValue, RemoveValueChanged, ResetValue, SetValue, ShouldSerializeValue |
| `PropertyTabAttribute` | Equals, GetHashCode |
| `PropertyTabScope` |  |
| `ProvidePropertyAttribute` | Equals, GetHashCode |
| `ReadOnlyAttribute` | Equals, GetHashCode, IsDefaultAttribute |
| `RecommendedAsConfigurableAttribute` | Equals, GetHashCode, IsDefaultAttribute |
| `ReferenceConverter` | CanConvertFrom, ConvertFrom, ConvertTo, GetStandardValues, GetStandardValuesExclusive, GetStandardValuesSupported |
| `RefreshEventArgs` |  |
| `RefreshEventHandler` | BeginInvoke, EndInvoke |
| `RefreshPropertiesAttribute` | Equals, GetHashCode, IsDefaultAttribute |
| `RefreshProperties` |  |
| `RunInstallerAttribute` | Equals, GetHashCode, IsDefaultAttribute |
| `RunWorkerCompletedEventArgs` |  |
| `RunWorkerCompletedEventHandler` | BeginInvoke, EndInvoke |
| `SByteConverter` |  |
| `SettingsBindableAttribute` | Equals, GetHashCode |
| `SingleConverter` |  |
| `StringConverter` | CanConvertFrom, ConvertFrom |
| `SyntaxCheck` | CheckMachineName, CheckPath, CheckRootedPath |
| `TimeOnlyConverter` | CanConvertFrom, CanConvertTo, ConvertFrom, ConvertTo |
| `TimeSpanConverter` | CanConvertFrom, CanConvertTo, ConvertFrom, ConvertTo |
| `ToolboxItemAttribute` | Equals, GetHashCode, IsDefaultAttribute |
| `ToolboxItemFilterAttribute` | Equals, GetHashCode, Match, ToString |
| `ToolboxItemFilterType` |  |
| `TypeConverter.StandardValuesCollection` | CopyTo, GetEnumerator |
| `TypeConverterAttribute` | Equals, GetHashCode |
| `TypeConverter` | CanConvertFrom, CanConvertTo, ConvertFrom, ConvertFromInvariantString, ConvertFromString, ConvertTo, ConvertToInvariantString, ConvertToString, CreateInstance, GetCreateInstanceSupported, GetProperties, GetPropertiesSupported, GetStandardValues, GetStandardValuesExclusive, GetStandardValuesSupported, IsValid |
| `TypeDescriptionProviderAttribute` |  |
| `TypeDescriptionProvider` | CreateInstance, GetCache, GetExtendedTypeDescriptor, GetExtendedTypeDescriptorFromRegisteredType, GetFullComponentName, GetReflectionType, GetRuntimeType, GetTypeDescriptor, GetTypeDescriptorFromRegisteredType, IsRegisteredType, IsSupportedType, RegisterType |
| `TypeDescriptor` | AddAttributes, AddEditorTable, AddProvider, AddProviderTransparent, CreateAssociation, CreateDesigner, CreateEvent, CreateInstance, CreateProperty, GetAssociation, GetAttributes, GetClassName, GetComponentName, GetConverter, GetConverterFromRegisteredType, GetDefaultEvent, GetDefaultProperty, GetEditor, GetEvents, GetEventsFromRegisteredType, GetFullComponentName, GetProperties, GetPropertiesFromRegisteredType, GetProvider, GetReflectionType, Refresh, RegisterType, RemoveAssociation, RemoveAssociations, RemoveProvider, RemoveProviderTransparent, SortDescriptorArray |
| `TypeListConverter` | CanConvertFrom, CanConvertTo, ConvertFrom, ConvertTo, GetStandardValues, GetStandardValuesExclusive, GetStandardValuesSupported |
| `UInt128Converter` |  |
| `UInt16Converter` |  |
| `UInt32Converter` |  |
| `UInt64Converter` |  |
| `VersionConverter` | CanConvertFrom, CanConvertTo, ConvertFrom, ConvertTo, IsValid |
| `WarningException` | GetObjectData |
| `Win32Exception` | GetObjectData, ToString |

## System.ComponentModel.DataAnnotations

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.componentmodel.dataannotations?view=net-10.0)

| Тип | Методы |
|---|---|
| `AllowedValuesAttribute` | IsValid |
| `AssociatedMetadataTypeTypeDescriptionProvider` | GetTypeDescriptor |
| `AssociationAttribute` |  |
| `Base64StringAttribute` | IsValid |
| `CompareAttribute` | FormatErrorMessage |
| `ConcurrencyCheckAttribute` |  |
| `CreditCardAttribute` | IsValid |
| `CustomValidationAttribute` | FormatErrorMessage |
| `DataTypeAttribute` | GetDataTypeName, IsValid |
| `DataType` |  |
| `DeniedValuesAttribute` | IsValid |
| `DisplayAttribute` | GetAutoGenerateField, GetAutoGenerateFilter, GetDescription, GetGroupName, GetName, GetOrder, GetPrompt, GetShortName |
| `DisplayColumnAttribute` |  |
| `DisplayFormatAttribute` | GetNullDisplayText |
| `EditableAttribute` |  |
| `EmailAddressAttribute` | IsValid |
| `EnumDataTypeAttribute` | IsValid |
| `FileExtensionsAttribute` | FormatErrorMessage, IsValid |
| `FilterUIHintAttribute` | Equals, GetHashCode |
| `IValidatableObject` | Validate |
| `KeyAttribute` |  |
| `LengthAttribute` | FormatErrorMessage, IsValid |
| `MaxLengthAttribute` | FormatErrorMessage, IsValid |
| `MetadataTypeAttribute` |  |
| `MinLengthAttribute` | FormatErrorMessage, IsValid |
| `PhoneAttribute` | IsValid |
| `RangeAttribute` | FormatErrorMessage, IsValid |
| `RegularExpressionAttribute` | FormatErrorMessage, IsValid |
| `RequiredAttribute` | IsValid |
| `ScaffoldColumnAttribute` |  |
| `StringLengthAttribute` | FormatErrorMessage, IsValid |
| `TimestampAttribute` |  |
| `UIHintAttribute` | Equals, GetHashCode |
| `UrlAttribute` | IsValid |
| `ValidationAttribute` | FormatErrorMessage, GetValidationResult, IsValid, Validate |
| `ValidationContext` | GetService, InitializeServiceProvider |
| `ValidationException` |  |
| `ValidationResult` | ToString |
| `Validator` | TryValidateObject, TryValidateProperty, TryValidateValue, ValidateObject, ValidateProperty, ValidateValue |

## System.ComponentModel.DataAnnotations.Schema

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.componentmodel.dataannotations.schema?view=net-10.0)

| Тип | Методы |
|---|---|
| `ColumnAttribute` |  |
| `ComplexTypeAttribute` |  |
| `DatabaseGeneratedAttribute` |  |
| `DatabaseGeneratedOption` |  |
| `ForeignKeyAttribute` |  |
| `InversePropertyAttribute` |  |
| `NotMappedAttribute` |  |
| `TableAttribute` |  |

## System.ComponentModel.Design

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.componentmodel.design?view=net-10.0)

| Тип | Методы |
|---|---|
| `ActiveDesignerEventArgs` |  |
| `ActiveDesignerEventHandler` | BeginInvoke, EndInvoke |
| `CheckoutException` |  |
| `CommandID` | Equals, GetHashCode, ToString |
| `ComponentChangedEventArgs` |  |
| `ComponentChangedEventHandler` | BeginInvoke, EndInvoke |
| `ComponentChangingEventArgs` |  |
| `ComponentChangingEventHandler` | BeginInvoke, EndInvoke |
| `ComponentEventArgs` |  |
| `ComponentEventHandler` | BeginInvoke, EndInvoke |
| `ComponentRenameEventArgs` |  |
| `ComponentRenameEventHandler` | BeginInvoke, EndInvoke |
| `DesignerCollection` | GetEnumerator |
| `DesignerEventArgs` |  |
| `DesignerEventHandler` | BeginInvoke, EndInvoke |
| `DesignerOptionService.DesignerOptionCollection` | CopyTo, GetEnumerator, IndexOf, ShowDialog |
| `DesignerOptionService` |  |
| `DesignerTransactionCloseEventArgs` |  |
| `DesignerTransactionCloseEventHandler` | BeginInvoke, EndInvoke |
| `DesignerTransaction` | Cancel, Commit |
| `DesignerVerbCollection` | Add, AddRange, Contains, CopyTo, IndexOf, Insert, Remove |
| `DesignerVerb` | ToString |
| `DesigntimeLicenseContextSerializer` | Serialize |
| `DesigntimeLicenseContext` | GetSavedLicenseKey, SetSavedLicenseKey |
| `HelpContextType` |  |
| `HelpKeywordAttribute` | Equals, GetHashCode, IsDefaultAttribute |
| `HelpKeywordType` |  |
| `IComponentChangeService` | OnComponentChanged, OnComponentChanging |
| `IComponentDiscoveryService` | GetComponentTypes |
| `IComponentInitializer` | InitializeExistingComponent, InitializeNewComponent |
| `IDesignerEventService` |  |
| `IDesignerFilter` | PostFilterAttributes, PostFilterEvents, PostFilterProperties, PreFilterAttributes, PreFilterEvents, PreFilterProperties |
| `IDesignerHostTransactionState` |  |
| `IDesignerHost` | Activate, CreateComponent, CreateTransaction, DestroyComponent, GetDesigner, GetType |
| `IDesignerOptionService` | GetOptionValue, SetOptionValue |
| `IDesigner` | DoDefaultAction, Initialize |
| `IDictionaryService` | GetKey, GetValue, SetValue |
| `IEventBindingService` | CreateUniqueMethodName, GetCompatibleMethods, GetEvent, GetEventProperties, GetEventProperty, ShowCode |
| `IExtenderListService` | GetExtenderProviders |
| `IExtenderProviderService` | AddExtenderProvider, RemoveExtenderProvider |
| `IHelpService` | AddContextAttribute, ClearContextAttributes, CreateLocalContext, RemoveContextAttribute, RemoveLocalContext, ShowHelpFromKeyword, ShowHelpFromUrl |
| `IInheritanceService` | AddInheritedComponents, GetInheritanceAttribute |
| `IMenuCommandService` | AddCommand, AddVerb, FindCommand, GlobalInvoke, RemoveCommand, RemoveVerb, ShowContextMenu |
| `IReferenceService` | GetComponent, GetName, GetReference, GetReferences |
| `IResourceService` | GetResourceReader, GetResourceWriter |
| `IRootDesigner` | GetView |
| `ISelectionService` | GetComponentSelected, GetSelectedComponents, SetSelectedComponents |
| `IServiceContainer` | AddService, RemoveService |
| `ITreeDesigner` |  |
| `ITypeDescriptorFilterService` | FilterAttributes, FilterEvents, FilterProperties |
| `ITypeDiscoveryService` | GetTypes |
| `ITypeResolutionService` | GetAssembly, GetPathOfAssembly, GetType, ReferenceAssembly |
| `MenuCommand` | Invoke, ToString |
| `SelectionTypes` |  |
| `ServiceContainer` | AddService, Dispose, GetService, RemoveService |
| `ServiceCreatorCallback` | BeginInvoke, EndInvoke |
| `StandardCommands` |  |
| `StandardToolWindows` |  |
| `TypeDescriptionProviderService` | GetProvider |
| `ViewTechnology` |  |

## System.ComponentModel.Design.Serialization

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.componentmodel.design.serialization?view=net-10.0)

| Тип | Методы |
|---|---|
| `ComponentSerializationService` | CreateStore, Deserialize, DeserializeTo, LoadStore, Serialize, SerializeAbsolute, SerializeMember, SerializeMemberAbsolute |
| `ContextStack` | Append, Pop, Push |
| `DefaultSerializationProviderAttribute` |  |
| `DesignerLoader` | BeginLoad, Dispose, Flush |
| `DesignerSerializerAttribute` |  |
| `IDesignerLoaderHost2` |  |
| `IDesignerLoaderHost` | EndLoad, Reload |
| `IDesignerLoaderService` | AddLoadDependency, DependentLoadComplete, Reload |
| `IDesignerSerializationManager` | AddSerializationProvider, CreateInstance, GetInstance, GetName, GetSerializer, GetType, RemoveSerializationProvider, ReportError, SetName |
| `IDesignerSerializationProvider` | GetSerializer |
| `IDesignerSerializationService` | Deserialize, Serialize |
| `INameCreationService` | CreateName, IsValidName, ValidateName |
| `InstanceDescriptor` | Invoke |
| `MemberRelationshipService` | SupportsRelationship |
| `MemberRelationship` | Equals, GetHashCode |
| `ResolveNameEventArgs` |  |
| `ResolveNameEventHandler` | BeginInvoke, EndInvoke |
| `RootDesignerSerializerAttribute` |  |
| `SerializationStore` | Close, Save |

## System.Configuration.Assemblies

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.configuration.assemblies?view=net-10.0)

| Тип | Методы |
|---|---|
| `AssemblyHashAlgorithm` |  |
| `AssemblyVersionCompatibility` |  |

## System.Data

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.data?view=net-10.0)

| Тип | Методы |
|---|---|
| `AcceptRejectRule` |  |
| `CommandBehavior` |  |
| `CommandType` |  |
| `ConflictOption` |  |
| `ConnectionState` |  |
| `ConstraintCollection` | Add, AddRange, CanRemove, Clear, Contains, CopyTo, IndexOf, Remove, RemoveAt |
| `ConstraintException` |  |
| `Constraint` | ToString |
| `DBConcurrencyException` | CopyToRows, GetObjectData |
| `DataColumnChangeEventArgs` |  |
| `DataColumnChangeEventHandler` | BeginInvoke, EndInvoke |
| `DataColumnCollection` | Add, AddRange, CanRemove, Clear, Contains, CopyTo, IndexOf, Remove, RemoveAt |
| `DataColumn` | SetOrdinal, ToString |
| `DataException` |  |
| `DataReaderExtensions` | GetBoolean, GetByte, GetBytes, GetChar, GetChars, GetData, GetDataTypeName, GetDateTime, GetDecimal, GetDouble, GetFieldType, GetFieldValue, GetFieldValueAsync, GetFloat, GetGuid, GetInt16, GetInt32, GetInt64, GetProviderSpecificFieldType, GetProviderSpecificValue, GetStream, GetString, GetTextReader, GetValue, IsDBNull, IsDBNullAsync |
| `DataRelationCollection` | Add, AddRange, CanRemove, Clear, Contains, CopyTo, IndexOf, Remove, RemoveAt |
| `DataRelation` | ToString |
| `DataRowAction` |  |
| `DataRowBuilder` |  |
| `DataRowChangeEventArgs` |  |
| `DataRowChangeEventHandler` | BeginInvoke, EndInvoke |
| `DataRowCollection` | Add, Clear, Contains, CopyTo, Find, GetEnumerator, IndexOf, InsertAt, Remove, RemoveAt |
| `DataRowComparer<TRow>` | Equals, GetHashCode |
| `DataRowComparer` |  |
| `DataRowExtensions` | Field, SetField |
| `DataRowState` |  |
| `DataRowVersion` |  |
| `DataRowView` | BeginEdit, CancelEdit, CreateChildView, Delete, EndEdit, Equals, GetHashCode |
| `DataRow` | AcceptChanges, BeginEdit, CancelEdit, ClearErrors, Delete, EndEdit, GetChildRows, GetColumnError, GetColumnsInError, GetParentRow, GetParentRows, HasVersion, IsNull, RejectChanges, SetAdded, SetColumnError, SetModified, SetParentRow |
| `DataSetDateTime` |  |
| `DataSet` | AcceptChanges, BeginInit, Clear, Clone, Copy, CreateDataReader, EndInit, GetChanges, GetDataSetSchema, GetObjectData, GetXml, GetXmlSchema, HasChanges, InferXmlSchema, Load, Merge, ReadXml, ReadXmlSchema, RejectChanges, Reset, WriteXml, WriteXmlSchema |
| `DataSysDescriptionAttribute` |  |
| `DataTableClearEventArgs` |  |
| `DataTableClearEventHandler` | BeginInvoke, EndInvoke |
| `DataTableCollection` | Add, AddRange, CanRemove, Clear, Contains, CopyTo, IndexOf, Remove, RemoveAt |
| `DataTableExtensions` | AsDataView, AsEnumerable, CopyToDataTable |
| `DataTableNewRowEventArgs` |  |
| `DataTableNewRowEventHandler` | BeginInvoke, EndInvoke |
| `DataTableReader` | Close, GetBoolean, GetByte, GetBytes, GetChar, GetChars, GetDataTypeName, GetDateTime, GetDecimal, GetDouble, GetEnumerator, GetFieldType, GetFloat, GetGuid, GetInt16, GetInt32, GetInt64, GetName, GetOrdinal, GetProviderSpecificFieldType, GetProviderSpecificValue, GetProviderSpecificValues, GetSchemaTable, GetString, GetValue, GetValues, IsDBNull, NextResult, Read |
| `DataTable` | AcceptChanges, BeginInit, BeginLoadData, Clear, Clone, Compute, Copy, CreateDataReader, EndInit, EndLoadData, GetChanges, GetDataTableSchema, GetErrors, GetObjectData, ImportRow, Load, LoadDataRow, Merge, NewRow, ReadXml, ReadXmlSchema, RejectChanges, Reset, Select, ToString, WriteXml, WriteXmlSchema |
| `DataViewManager` | CreateDataView |
| `DataViewRowState` |  |
| `DataViewSettingCollection` | CopyTo, GetEnumerator |
| `DataViewSetting` |  |
| `DataView` | AddNew, BeginInit, CopyTo, Delete, EndInit, Equals, Find, FindRows, GetEnumerator, ToTable |
| `DbType` |  |
| `DeletedRowInaccessibleException` |  |
| `DuplicateNameException` |  |
| `EnumerableRowCollection<TRow>` | GetEnumerator |
| `EnumerableRowCollectionExtensions` | Cast, OrderBy, OrderByDescending, Select, ThenBy, ThenByDescending, Where |
| `EnumerableRowCollection` |  |
| `EvaluateException` |  |
| `FillErrorEventArgs` |  |
| `FillErrorEventHandler` | BeginInvoke, EndInvoke |
| `ForeignKeyConstraint` | Equals, GetHashCode |
| `IColumnMappingCollection` | Add, Contains, GetByDataSetColumn, IndexOf, RemoveAt |
| `IColumnMapping` |  |
| `IDataAdapter` | Fill, FillSchema, GetFillParameters, Update |
| `IDataParameterCollection` | Contains, IndexOf, RemoveAt |
| `IDataParameter` |  |
| `IDataReader` | Close, GetSchemaTable, NextResult, Read |
| `IDataRecord` | GetBoolean, GetByte, GetBytes, GetChar, GetChars, GetData, GetDataTypeName, GetDateTime, GetDecimal, GetDouble, GetFieldType, GetFloat, GetGuid, GetInt16, GetInt32, GetInt64, GetName, GetOrdinal, GetString, GetValue, GetValues, IsDBNull |
| `IDbCommand` | Cancel, CreateParameter, ExecuteNonQuery, ExecuteReader, ExecuteScalar, Prepare |
| `IDbConnection` | BeginTransaction, ChangeDatabase, Close, CreateCommand, Open |
| `IDbDataAdapter` |  |
| `IDbDataParameter` |  |
| `IDbTransaction` | Commit, Rollback |
| `ITableMappingCollection` | Add, Contains, GetByDataSetTable, IndexOf, RemoveAt |
| `ITableMapping` |  |
| `InRowChangingEventException` |  |
| `InternalDataCollectionBase` | CopyTo, GetEnumerator |
| `InvalidConstraintException` |  |
| `InvalidExpressionException` |  |
| `IsolationLevel` |  |
| `KeyRestrictionBehavior` |  |
| `LoadOption` |  |
| `MappingType` |  |
| `MergeFailedEventArgs` |  |
| `MergeFailedEventHandler` | BeginInvoke, EndInvoke |
| `MissingMappingAction` |  |
| `MissingPrimaryKeyException` |  |
| `MissingSchemaAction` |  |
| `NoNullAllowedException` |  |
| `OrderedEnumerableRowCollection<TRow>` |  |
| `ParameterDirection` |  |
| `PropertyCollection` | Clone |
| `ReadOnlyException` |  |
| `RowNotInTableException` |  |
| `Rule` |  |
| `SchemaSerializationMode` |  |
| `SchemaType` |  |
| `SerializationFormat` |  |
| `SqlDbType` |  |
| `StateChangeEventArgs` |  |
| `StateChangeEventHandler` | BeginInvoke, EndInvoke |
| `StatementCompletedEventArgs` |  |
| `StatementCompletedEventHandler` | BeginInvoke, EndInvoke |
| `StatementType` |  |
| `StrongTypingException` |  |
| `SyntaxErrorException` |  |
| `TypedTableBase<T>` | Cast, GetEnumerator |
| `TypedTableBaseExtensions` | AsEnumerable, ElementAtOrDefault, OrderBy, OrderByDescending, Select, Where |
| `UniqueConstraint` | Equals, GetHashCode |
| `UpdateRowSource` |  |
| `UpdateStatus` |  |
| `VersionNotFoundException` |  |
| `XmlReadMode` |  |
| `XmlWriteMode` |  |

## System.Data.Common

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.data.common?view=net-10.0)

| Тип | Методы |
|---|---|
| `CatalogLocation` |  |
| `DataAdapter` | Fill, FillSchema, GetFillParameters, ResetFillLoadOption, ShouldSerializeAcceptChangesDuringFill, ShouldSerializeFillLoadOption, Update |
| `DataColumnMappingCollection` | Add, AddRange, Clear, Contains, CopyTo, GetByDataSetColumn, GetColumnMappingBySchemaAction, GetDataColumn, GetEnumerator, IndexOf, IndexOfDataSetColumn, Insert, Remove, RemoveAt |
| `DataColumnMapping` | GetDataColumnBySchemaAction, ToString |
| `DataTableMappingCollection` | Add, AddRange, Clear, Contains, CopyTo, GetByDataSetTable, GetEnumerator, GetTableMappingBySchemaAction, IndexOf, IndexOfDataSetTable, Insert, Remove, RemoveAt |
| `DataTableMapping` | GetColumnMappingBySchemaAction, GetDataColumn, GetDataTableBySchemaAction, ToString |
| `DbBatchCommandCollection` | Add, Clear, Contains, CopyTo, GetEnumerator, IndexOf, Insert, Remove, RemoveAt |
| `DbBatchCommand` | CreateParameter |
| `DbBatch` | Cancel, CreateBatchCommand, Dispose, DisposeAsync, ExecuteNonQuery, ExecuteNonQueryAsync, ExecuteReader, ExecuteReaderAsync, ExecuteScalar, ExecuteScalarAsync, Prepare, PrepareAsync |
| `DbColumn` |  |
| `DbCommandBuilder` | GetDeleteCommand, GetInsertCommand, GetUpdateCommand, QuoteIdentifier, RefreshSchema, UnquoteIdentifier |
| `DbCommand` | Cancel, CreateParameter, DisposeAsync, ExecuteNonQuery, ExecuteNonQueryAsync, ExecuteReader, ExecuteReaderAsync, ExecuteScalar, ExecuteScalarAsync, Prepare, PrepareAsync |
| `DbConnectionStringBuilder` | Add, AppendKeyValuePair, Clear, ContainsKey, EquivalentTo, Remove, ShouldSerialize, ToString, TryGetValue |
| `DbConnection` | BeginTransaction, BeginTransactionAsync, ChangeDatabase, ChangeDatabaseAsync, Close, CloseAsync, CreateBatch, CreateCommand, DisposeAsync, EnlistTransaction, GetSchema, GetSchemaAsync, Open, OpenAsync |
| `DbDataAdapter` | Fill, FillSchema, GetFillParameters, Update |
| `DbDataReaderExtensions` | CanGetColumnSchema, GetColumnSchema |
| `DbDataReader` | Close, CloseAsync, Dispose, DisposeAsync, GetBoolean, GetByte, GetBytes, GetChar, GetChars, GetColumnSchemaAsync, GetData, GetDataTypeName, GetDateTime, GetDecimal, GetDouble, GetEnumerator, GetFieldType, GetFieldValue, GetFieldValueAsync, GetFloat, GetGuid, GetInt16, GetInt32, GetInt64, GetName, GetOrdinal, GetProviderSpecificFieldType, GetProviderSpecificValue, GetProviderSpecificValues, GetSchemaTable, GetSchemaTableAsync, GetStream, GetString, GetTextReader, GetValue, GetValues, IsDBNull, IsDBNullAsync, NextResult, NextResultAsync, Read, ReadAsync |
| `DbDataRecord` | GetBoolean, GetByte, GetBytes, GetChar, GetChars, GetData, GetDataTypeName, GetDateTime, GetDecimal, GetDouble, GetFieldType, GetFloat, GetGuid, GetInt16, GetInt32, GetInt64, GetName, GetOrdinal, GetString, GetValue, GetValues, IsDBNull |
| `DbDataSourceEnumerator` | GetDataSources |
| `DbDataSource` | CreateBatch, CreateCommand, CreateConnection, Dispose, DisposeAsync, OpenConnection, OpenConnectionAsync |
| `DbEnumerator` | MoveNext, Reset |
| `DbException` |  |
| `DbMetaDataCollectionNames` |  |
| `DbMetaDataColumnNames` |  |
| `DbParameterCollection` | Add, AddRange, Clear, Contains, CopyTo, GetEnumerator, IndexOf, Insert, Remove, RemoveAt |
| `DbParameter` | ResetDbType |
| `DbProviderFactories` | GetFactory, GetFactoryClasses, GetProviderInvariantNames, RegisterFactory, TryGetFactory, UnregisterFactory |
| `DbProviderFactory` | CreateBatch, CreateBatchCommand, CreateCommand, CreateCommandBuilder, CreateConnection, CreateConnectionStringBuilder, CreateDataAdapter, CreateDataSource, CreateDataSourceEnumerator, CreateParameter |
| `DbProviderSpecificTypePropertyAttribute` |  |
| `DbTransaction` | Commit, CommitAsync, Dispose, DisposeAsync, Release, ReleaseAsync, Rollback, RollbackAsync, Save, SaveAsync |
| `GroupByBehavior` |  |
| `IDbColumnSchemaGenerator` | GetColumnSchema |
| `IdentifierCase` |  |
| `RowUpdatedEventArgs` | CopyToRows |
| `RowUpdatingEventArgs` |  |
| `SchemaTableColumn` |  |
| `SchemaTableOptionalColumn` |  |
| `SupportedJoinOperators` |  |

## System.Data.SqlTypes

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.data.sqltypes?view=net-10.0)

| Тип | Методы |
|---|---|
| `INullable` |  |
| `SqlAlreadyFilledException` |  |
| `SqlBinary` | Add, CompareTo, Concat, Equals, GetHashCode, GetXsdType, GreaterThan, GreaterThanOrEqual, LessThan, LessThanOrEqual, NotEquals, ToSqlGuid, ToString, WrapBytes |
| `SqlBoolean` | And, CompareTo, Equals, GetHashCode, GetXsdType, GreaterThan, GreaterThanOrEquals, LessThan, LessThanOrEquals, NotEquals, OnesComplement, Or, Parse, ToSqlByte, ToSqlDecimal, ToSqlDouble, ToSqlInt16, ToSqlInt32, ToSqlInt64, ToSqlMoney, ToSqlSingle, ToSqlString, ToString, Xor |
| `SqlByte` | Add, BitwiseAnd, BitwiseOr, CompareTo, Divide, Equals, GetHashCode, GetXsdType, GreaterThan, GreaterThanOrEqual, LessThan, LessThanOrEqual, Mod, Modulus, Multiply, NotEquals, OnesComplement, Parse, Subtract, ToSqlBoolean, ToSqlDecimal, ToSqlDouble, ToSqlInt16, ToSqlInt32, ToSqlInt64, ToSqlMoney, ToSqlSingle, ToSqlString, ToString, Xor |
| `SqlBytes` | GetXsdType, Read, SetLength, SetNull, ToSqlBinary, Write |
| `SqlChars` | GetXsdType, Read, SetLength, SetNull, ToSqlString, Write |
| `SqlCompareOptions` |  |
| `SqlDateTime` | Add, CompareTo, Equals, GetHashCode, GetXsdType, GreaterThan, GreaterThanOrEqual, LessThan, LessThanOrEqual, NotEquals, Parse, Subtract, ToSqlString, ToString |
| `SqlDecimal` | Abs, Add, AdjustScale, Ceiling, CompareTo, ConvertToPrecScale, Divide, Equals, Floor, GetHashCode, GetXsdType, GreaterThan, GreaterThanOrEqual, LessThan, LessThanOrEqual, Multiply, NotEquals, Parse, Power, Round, Sign, Subtract, ToDouble, ToSqlBoolean, ToSqlByte, ToSqlDouble, ToSqlInt16, ToSqlInt32, ToSqlInt64, ToSqlMoney, ToSqlSingle, ToSqlString, ToString, Truncate, WriteTdsValue |
| `SqlDouble` | Add, CompareTo, Divide, Equals, GetHashCode, GetXsdType, GreaterThan, GreaterThanOrEqual, LessThan, LessThanOrEqual, Multiply, NotEquals, Parse, Subtract, ToSqlBoolean, ToSqlByte, ToSqlDecimal, ToSqlInt16, ToSqlInt32, ToSqlInt64, ToSqlMoney, ToSqlSingle, ToSqlString, ToString |
| `SqlGuid` | CompareTo, Equals, GetHashCode, GetXsdType, GreaterThan, GreaterThanOrEqual, LessThan, LessThanOrEqual, NotEquals, Parse, ToByteArray, ToSqlBinary, ToSqlString, ToString |
| `SqlInt16` | Add, BitwiseAnd, BitwiseOr, CompareTo, Divide, Equals, GetHashCode, GetXsdType, GreaterThan, GreaterThanOrEqual, LessThan, LessThanOrEqual, Mod, Modulus, Multiply, NotEquals, OnesComplement, Parse, Subtract, ToSqlBoolean, ToSqlByte, ToSqlDecimal, ToSqlDouble, ToSqlInt32, ToSqlInt64, ToSqlMoney, ToSqlSingle, ToSqlString, ToString, Xor |
| `SqlInt32` | Add, BitwiseAnd, BitwiseOr, CompareTo, Divide, Equals, GetHashCode, GetXsdType, GreaterThan, GreaterThanOrEqual, LessThan, LessThanOrEqual, Mod, Modulus, Multiply, NotEquals, OnesComplement, Parse, Subtract, ToSqlBoolean, ToSqlByte, ToSqlDecimal, ToSqlDouble, ToSqlInt16, ToSqlInt64, ToSqlMoney, ToSqlSingle, ToSqlString, ToString, Xor |
| `SqlInt64` | Add, BitwiseAnd, BitwiseOr, CompareTo, Divide, Equals, GetHashCode, GetXsdType, GreaterThan, GreaterThanOrEqual, LessThan, LessThanOrEqual, Mod, Modulus, Multiply, NotEquals, OnesComplement, Parse, Subtract, ToSqlBoolean, ToSqlByte, ToSqlDecimal, ToSqlDouble, ToSqlInt16, ToSqlInt32, ToSqlMoney, ToSqlSingle, ToSqlString, ToString, Xor |
| `SqlMoney` | Add, CompareTo, Divide, Equals, FromTdsValue, GetHashCode, GetTdsValue, GetXsdType, GreaterThan, GreaterThanOrEqual, LessThan, LessThanOrEqual, Multiply, NotEquals, Parse, Subtract, ToDecimal, ToDouble, ToInt32, ToInt64, ToSqlBoolean, ToSqlByte, ToSqlDecimal, ToSqlDouble, ToSqlInt16, ToSqlInt32, ToSqlInt64, ToSqlSingle, ToSqlString, ToString |
| `SqlNotFilledException` |  |
| `SqlNullValueException` |  |
| `SqlSingle` | Add, CompareTo, Divide, Equals, GetHashCode, GetXsdType, GreaterThan, GreaterThanOrEqual, LessThan, LessThanOrEqual, Multiply, NotEquals, Parse, Subtract, ToSqlBoolean, ToSqlByte, ToSqlDecimal, ToSqlDouble, ToSqlInt16, ToSqlInt32, ToSqlInt64, ToSqlMoney, ToSqlString, ToString |
| `SqlString` | Add, Clone, CompareOptionsFromSqlCompareOptions, CompareTo, Concat, Equals, GetHashCode, GetNonUnicodeBytes, GetUnicodeBytes, GetXsdType, GreaterThan, GreaterThanOrEqual, LessThan, LessThanOrEqual, NotEquals, ToSqlBoolean, ToSqlByte, ToSqlDateTime, ToSqlDecimal, ToSqlDouble, ToSqlGuid, ToSqlInt16, ToSqlInt32, ToSqlInt64, ToSqlMoney, ToSqlSingle, ToString |
| `SqlTruncateException` |  |
| `SqlTypeException` |  |
| `SqlXml` | CreateReader, GetXsdType |
| `StorageState` |  |

## System.Diagnostics

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.diagnostics?view=net-10.0)

| Тип | Методы |
|---|---|
| `Activity.Enumerator<T>` | GetEnumerator, MoveNext |
| `ActivityChangedEventArgs` |  |
| `ActivityContext` | Equals, GetHashCode, Parse, TryParse |
| `ActivityCreationOptions<T>` |  |
| `ActivityEvent` | EnumerateTagObjects |
| `ActivityIdFormat` |  |
| `ActivityKind` |  |
| `ActivityLink` | EnumerateTagObjects, Equals, GetHashCode |
| `ActivityListener` | Dispose |
| `ActivitySamplingResult` |  |
| `ActivitySourceOptions` |  |
| `ActivitySource` | AddActivityListener, CreateActivity, Dispose, HasListeners, StartActivity |
| `ActivitySpanId` | CopyTo, CreateFromBytes, CreateFromString, CreateFromUtf8String, CreateRandom, Equals, GetHashCode, ToHexString, ToString |
| `ActivityStatusCode` |  |
| `ActivityTagsCollection.Enumerator` | Dispose, MoveNext |
| `ActivityTagsCollection` | Add, Clear, Contains, ContainsKey, CopyTo, GetEnumerator, Remove, TryGetValue |
| `ActivityTraceFlags` |  |
| `ActivityTraceId` | CopyTo, CreateFromBytes, CreateFromString, CreateFromUtf8String, CreateRandom, Equals, GetHashCode, ToHexString, ToString |
| `Activity` | AddBaggage, AddEvent, AddException, AddLink, AddTag, Dispose, EnumerateEvents, EnumerateLinks, EnumerateTagObjects, GetBaggageItem, GetCustomProperty, GetTagItem, SetBaggage, SetCustomProperty, SetEndTime, SetIdFormat, SetParentId, SetStartTime, SetStatus, SetTag, Start, Stop |
| `BooleanSwitch` |  |
| `ConditionalAttribute` |  |
| `ConsoleTraceListener` | Close |
| `CorrelationManager` | StartLogicalOperation, StopLogicalOperation |
| `DataReceivedEventArgs` |  |
| `DataReceivedEventHandler` | BeginInvoke, EndInvoke |
| `Debug.AssertInterpolatedStringHandler` | AppendFormatted, AppendLiteral |
| `Debug.WriteIfInterpolatedStringHandler` | AppendFormatted, AppendLiteral |
| `Debug` | Assert, Close, Fail, Flush, Indent, Print, Unindent, Write, WriteIf, WriteLine, WriteLineIf |
| `DebuggableAttribute.DebuggingModes` |  |
| `DebuggableAttribute` |  |
| `DebuggerBrowsableAttribute` |  |
| `DebuggerBrowsableState` |  |
| `DebuggerDisableUserUnhandledExceptionsAttribute` |  |
| `DebuggerDisplayAttribute` |  |
| `DebuggerHiddenAttribute` |  |
| `DebuggerNonUserCodeAttribute` |  |
| `DebuggerStepThroughAttribute` |  |
| `DebuggerStepperBoundaryAttribute` |  |
| `DebuggerTypeProxyAttribute` |  |
| `DebuggerVisualizerAttribute` |  |
| `Debugger` | Break, BreakForUserUnhandledException, IsLogging, Launch, Log, NotifyOfCrossThreadDependency |
| `DefaultTraceListener` | Fail, Write, WriteLine |
| `DelimitedListTraceListener` | TraceData, TraceEvent |
| `DiagnosticListener` | Dispose, IsEnabled, OnActivityExport, OnActivityImport, Subscribe, ToString, Write |
| `DiagnosticMethodInfo` | Create |
| `DiagnosticSource` | IsEnabled, OnActivityExport, OnActivityImport, StartActivity, StopActivity, Write |
| `DistributedContextPropagator.PropagatorGetterCallback` | BeginInvoke, EndInvoke |
| `DistributedContextPropagator.PropagatorSetterCallback` | BeginInvoke, EndInvoke |
| `DistributedContextPropagator` | CreateDefaultPropagator, CreateNoOutputPropagator, CreatePassThroughPropagator, CreatePreW3CPropagator, CreateW3CPropagator, ExtractBaggage, ExtractTraceIdAndState, Inject |
| `EventTypeFilter` | ShouldTrace |
| `ExceptionRecorder` | BeginInvoke, EndInvoke |
| `FileVersionInfo` | GetVersionInfo, ToString |
| `InitializingSwitchEventArgs` |  |
| `InitializingTraceSourceEventArgs` |  |
| `MonitoringDescriptionAttribute` |  |
| `ProcessModuleCollection` | Contains, CopyTo, IndexOf |
| `ProcessModule` | ToString |
| `ProcessPriorityClass` |  |
| `ProcessStartInfo` |  |
| `ProcessThreadCollection` | Add, Contains, CopyTo, IndexOf, Insert, Remove |
| `ProcessThread` | ResetIdealProcessor |
| `ProcessWindowStyle` |  |
| `Process` | BeginErrorReadLine, BeginOutputReadLine, CancelErrorRead, CancelOutputRead, Close, CloseMainWindow, EnterDebugMode, GetCurrentProcess, GetProcessById, GetProcesses, GetProcessesByName, Kill, LeaveDebugMode, Refresh, Start, ToString, WaitForExit, WaitForExitAsync, WaitForInputIdle |
| `SampleActivity<T>` | BeginInvoke, EndInvoke |
| `SourceFilter` | ShouldTrace |
| `SourceLevels` |  |
| `SourceSwitch` | ShouldTrace |
| `StackFrameExtensions` | GetNativeIP, GetNativeImageBase, HasILOffset, HasMethod, HasNativeImage, HasSource |
| `StackFrame` | GetFileColumnNumber, GetFileLineNumber, GetFileName, GetILOffset, GetMethod, GetNativeOffset, ToString |
| `StackTraceHiddenAttribute` |  |
| `StackTrace` | GetFrame, GetFrames, ToString |
| `Stopwatch` | GetElapsedTime, GetTimestamp, Reset, Restart, Start, StartNew, Stop, ToString |
| `SwitchAttribute` | GetAll |
| `SwitchLevelAttribute` |  |
| `Switch` | Refresh |
| `TagList.Enumerator` | Dispose, MoveNext, Reset |
| `TagList` | Add, Clear, Contains, CopyTo, GetEnumerator, IndexOf, Insert, Remove, RemoveAt |
| `TextWriterTraceListener` | Close, Flush, Write, WriteLine |
| `ThreadPriorityLevel` |  |
| `ThreadState` |  |
| `ThreadWaitReason` |  |
| `TraceEventCache` |  |
| `TraceEventType` |  |
| `TraceFilter` | ShouldTrace |
| `TraceLevel` |  |
| `TraceListenerCollection` | Add, AddRange, Clear, Contains, CopyTo, GetEnumerator, IndexOf, Insert, Remove, RemoveAt |
| `TraceListener` | Close, Dispose, Fail, Flush, TraceData, TraceEvent, TraceTransfer, Write, WriteLine |
| `TraceOptions` |  |
| `TraceSource` | Close, Flush, TraceData, TraceEvent, TraceInformation, TraceTransfer |
| `TraceSwitch` |  |
| `Trace` | Assert, Close, Fail, Flush, Indent, Refresh, TraceError, TraceInformation, TraceWarning, Unindent, Write, WriteIf, WriteLine, WriteLineIf |
| `UnreachableException` |  |
| `XmlWriterTraceListener` | Close, Fail, TraceData, TraceEvent, TraceTransfer, Write, WriteLine |

## System.Diagnostics.CodeAnalysis

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.diagnostics.codeanalysis?view=net-10.0)

| Тип | Методы |
|---|---|
| `AllowNullAttribute` |  |
| `ConstantExpectedAttribute` |  |
| `DisallowNullAttribute` |  |
| `DoesNotReturnAttribute` |  |
| `DoesNotReturnIfAttribute` |  |
| `DynamicDependencyAttribute` |  |
| `DynamicallyAccessedMemberTypes` |  |
| `DynamicallyAccessedMembersAttribute` |  |
| `ExcludeFromCodeCoverageAttribute` |  |
| `ExperimentalAttribute` |  |
| `FeatureGuardAttribute` |  |
| `FeatureSwitchDefinitionAttribute` |  |
| `MaybeNullAttribute` |  |
| `MaybeNullWhenAttribute` |  |
| `MemberNotNullAttribute` |  |
| `MemberNotNullWhenAttribute` |  |
| `NotNullAttribute` |  |
| `NotNullIfNotNullAttribute` |  |
| `NotNullWhenAttribute` |  |
| `RequiresAssemblyFilesAttribute` |  |
| `RequiresDynamicCodeAttribute` |  |
| `RequiresUnreferencedCodeAttribute` |  |
| `SetsRequiredMembersAttribute` |  |
| `StringSyntaxAttribute` |  |
| `SuppressMessageAttribute` |  |
| `UnconditionalSuppressMessageAttribute` |  |
| `UnscopedRefAttribute` |  |

## System.Diagnostics.Contracts

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.diagnostics.contracts?view=net-10.0)

| Тип | Методы |
|---|---|
| `ContractAbbreviatorAttribute` |  |
| `ContractArgumentValidatorAttribute` |  |
| `ContractClassAttribute` |  |
| `ContractClassForAttribute` |  |
| `ContractFailedEventArgs` | SetHandled, SetUnwind |
| `ContractFailureKind` |  |
| `ContractInvariantMethodAttribute` |  |
| `ContractOptionAttribute` |  |
| `ContractPublicPropertyNameAttribute` |  |
| `ContractReferenceAssemblyAttribute` |  |
| `ContractRuntimeIgnoredAttribute` |  |
| `ContractVerificationAttribute` |  |
| `Contract` | Assert, Assume, EndContractBlock, Ensures, EnsuresOnThrow, Exists, ForAll, Invariant, OldValue, Requires, Result, ValueAtReturn |
| `PureAttribute` |  |

## System.Diagnostics.Metrics

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.diagnostics.metrics?view=net-10.0)

| Тип | Методы |
|---|---|
| `Counter<T>` | Add |
| `Gauge<T>` | Record |
| `Histogram<T>` | Record |
| `IMeterFactory` | Create |
| `Instrument<T>` |  |
| `InstrumentAdvice<T>` |  |
| `Instrument` |  |
| `Measurement<T>` |  |
| `MeasurementCallback<T>` | BeginInvoke, EndInvoke |
| `MeterFactoryExtensions` | Create |
| `MeterListener` | DisableMeasurementEvents, Dispose, EnableMeasurementEvents, RecordObservableInstruments, SetMeasurementEventCallback, Start |
| `MeterOptions` |  |
| `Meter` | CreateCounter, CreateGauge, CreateHistogram, CreateObservableCounter, CreateObservableGauge, CreateObservableUpDownCounter, CreateUpDownCounter, Dispose |
| `ObservableCounter<T>` |  |
| `ObservableGauge<T>` |  |
| `ObservableInstrument<T>` |  |
| `ObservableUpDownCounter<T>` |  |
| `UpDownCounter<T>` | Add |

## System.Diagnostics.SymbolStore

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.diagnostics.symbolstore?view=net-10.0)

| Тип | Методы |
|---|---|
| `ISymbolBinder1` | GetReader |
| `ISymbolBinder` | GetReader |
| `ISymbolDocumentWriter` | SetCheckSum, SetSource |
| `ISymbolDocument` | FindClosestLine, GetCheckSum, GetSourceRange |
| `ISymbolMethod` | GetNamespace, GetOffset, GetParameters, GetRanges, GetScope, GetSequencePoints, GetSourceStartEnd |
| `ISymbolNamespace` | GetNamespaces, GetVariables |
| `ISymbolReader` | GetDocument, GetDocuments, GetGlobalVariables, GetMethod, GetMethodFromDocumentPosition, GetNamespaces, GetSymAttribute, GetVariables |
| `ISymbolScope` | GetChildren, GetLocals, GetNamespaces |
| `ISymbolVariable` | GetSignature |
| `ISymbolWriter` | Close, CloseMethod, CloseNamespace, CloseScope, DefineDocument, DefineField, DefineGlobalVariable, DefineLocalVariable, DefineParameter, DefineSequencePoints, Initialize, OpenMethod, OpenNamespace, OpenScope, SetMethodSourceRange, SetScopeRange, SetSymAttribute, SetUnderlyingWriter, SetUserEntryPoint, UsingNamespace |
| `SymAddressKind` |  |
| `SymDocumentType` |  |
| `SymLanguageType` |  |
| `SymLanguageVendor` |  |
| `SymbolToken` | Equals, GetHashCode, GetToken |

## System.Diagnostics.Tracing

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.diagnostics.tracing?view=net-10.0)

| Тип | Методы |
|---|---|
| `DiagnosticCounter` | AddMetadata, Dispose |
| `EventActivityOptions` |  |
| `EventAttribute` |  |
| `EventChannel` |  |
| `EventCommandEventArgs` | DisableEvent, EnableEvent |
| `EventCommand` |  |
| `EventCounter` | ToString, WriteMetric |
| `EventDataAttribute` |  |
| `EventFieldAttribute` |  |
| `EventFieldFormat` |  |
| `EventFieldTags` |  |
| `EventIgnoreAttribute` |  |
| `EventKeywords` |  |
| `EventLevel` |  |
| `EventListener` | DisableEvents, Dispose, EnableEvents |
| `EventManifestOptions` |  |
| `EventOpcode` |  |
| `EventSource.EventSourcePrimitive` |  |
| `EventSourceAttribute` |  |
| `EventSourceCreatedEventArgs` |  |
| `EventSourceException` |  |
| `EventSourceOptions` |  |
| `EventSourceSettings` |  |
| `EventSource` | Dispose, GenerateManifest, GetGuid, GetName, GetSources, GetTrait, IsEnabled, SendCommand, SetCurrentThreadActivityId, ToString, Write |
| `EventTags` |  |
| `EventTask` |  |
| `EventWrittenEventArgs` |  |
| `IncrementingEventCounter` | Increment, ToString |
| `IncrementingPollingCounter` | ToString |
| `NonEventAttribute` |  |
| `PollingCounter` | ToString |

## System.Drawing

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.drawing?view=net-10.0)

| Тип | Методы |
|---|---|
| `ColorConverter` | CanConvertFrom, CanConvertTo, ConvertFrom, ConvertTo, GetStandardValues, GetStandardValuesSupported |
| `ColorTranslator` | FromHtml, FromOle, FromWin32, ToHtml, ToOle, ToWin32 |
| `Color` | Equals, FromArgb, FromKnownColor, FromName, GetBrightness, GetHashCode, GetHue, GetSaturation, ToArgb, ToKnownColor, ToString |
| `KnownColor` |  |
| `PointConverter` | CanConvertFrom, CanConvertTo, ConvertFrom, ConvertTo, CreateInstance, GetCreateInstanceSupported, GetProperties, GetPropertiesSupported |
| `PointF` | Add, Equals, GetHashCode, Subtract, ToString, ToVector2 |
| `Point` | Add, Ceiling, Equals, GetHashCode, Offset, Round, Subtract, ToString, Truncate |
| `RectangleConverter` | CanConvertFrom, CanConvertTo, ConvertFrom, ConvertTo, CreateInstance, GetCreateInstanceSupported, GetProperties, GetPropertiesSupported |
| `RectangleF` | Contains, Equals, FromLTRB, GetHashCode, Inflate, Intersect, IntersectsWith, Offset, ToString, ToVector4, Union |
| `Rectangle` | Ceiling, Contains, Equals, FromLTRB, GetHashCode, Inflate, Intersect, IntersectsWith, Offset, Round, ToString, Truncate, Union |
| `SizeConverter` | CanConvertFrom, CanConvertTo, ConvertFrom, ConvertTo, CreateInstance, GetCreateInstanceSupported, GetProperties, GetPropertiesSupported |
| `SizeFConverter` | CanConvertFrom, CanConvertTo, ConvertFrom, ConvertTo, CreateInstance, GetCreateInstanceSupported, GetProperties, GetPropertiesSupported |
| `SizeF` | Add, Equals, GetHashCode, Subtract, ToPointF, ToSize, ToString, ToVector2 |
| `Size` | Add, Ceiling, Equals, GetHashCode, Round, Subtract, ToString, Truncate |
| `SystemColors` |  |

## System.Dynamic

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.dynamic?view=net-10.0)

| Тип | Методы |
|---|---|
| `BinaryOperationBinder` | Bind, FallbackBinaryOperation |
| `BindingRestrictions` | Combine, GetExpressionRestriction, GetInstanceRestriction, GetTypeRestriction, Merge, ToExpression |
| `CallInfo` | Equals, GetHashCode |
| `ConvertBinder` | Bind, FallbackConvert |
| `CreateInstanceBinder` | Bind, FallbackCreateInstance |
| `DeleteIndexBinder` | Bind, FallbackDeleteIndex |
| `DeleteMemberBinder` | Bind, FallbackDeleteMember |
| `DynamicMetaObjectBinder` | Bind, Defer, GetUpdateExpression |
| `DynamicMetaObject` | BindBinaryOperation, BindConvert, BindCreateInstance, BindDeleteIndex, BindDeleteMember, BindGetIndex, BindGetMember, BindInvoke, BindInvokeMember, BindSetIndex, BindSetMember, BindUnaryOperation, Create, GetDynamicMemberNames |
| `DynamicObject` | GetDynamicMemberNames, GetMetaObject, TryBinaryOperation, TryConvert, TryCreateInstance, TryDeleteIndex, TryDeleteMember, TryGetIndex, TryGetMember, TryInvoke, TryInvokeMember, TrySetIndex, TrySetMember, TryUnaryOperation |
| `ExpandoObject` |  |
| `GetIndexBinder` | Bind, FallbackGetIndex |
| `GetMemberBinder` | Bind, FallbackGetMember |
| `IDynamicMetaObjectProvider` | GetMetaObject |
| `IInvokeOnGetBinder` |  |
| `InvokeBinder` | Bind, FallbackInvoke |
| `InvokeMemberBinder` | Bind, FallbackInvoke, FallbackInvokeMember |
| `SetIndexBinder` | Bind, FallbackSetIndex |
| `SetMemberBinder` | Bind, FallbackSetMember |
| `UnaryOperationBinder` | Bind, FallbackUnaryOperation |

## System.Formats.Asn1

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.formats.asn1?view=net-10.0)

| Тип | Методы |
|---|---|
| `Asn1Tag` | AsConstructed, AsPrimitive, CalculateEncodedSize, Decode, Encode, Equals, GetHashCode, HasSameClassAndValue, ToString, TryDecode, TryEncode |
| `AsnContentException` |  |
| `AsnDecoder` | DecodeLength, ReadBitString, ReadBoolean, ReadCharacterString, ReadEncodedValue, ReadEnumeratedBytes, ReadEnumeratedValue, ReadGeneralizedTime, ReadInteger, ReadIntegerBytes, ReadNamedBitList, ReadNamedBitListValue, ReadNull, ReadObjectIdentifier, ReadOctetString, ReadSequence, ReadSetOf, ReadUtcTime, TryDecodeLength, TryReadBitString, TryReadCharacterString, TryReadCharacterStringBytes, TryReadEncodedValue, TryReadInt32, TryReadInt64, TryReadOctetString, TryReadPrimitiveBitString, TryReadPrimitiveCharacterStringBytes, TryReadPrimitiveOctetString, TryReadUInt32, TryReadUInt64 |
| `AsnEncodingRules` |  |
| `AsnReaderOptions` |  |
| `AsnReader` | Clone, PeekContentBytes, PeekEncodedValue, PeekTag, ReadBitString, ReadBoolean, ReadCharacterString, ReadEncodedValue, ReadEnumeratedBytes, ReadEnumeratedValue, ReadGeneralizedTime, ReadInteger, ReadIntegerBytes, ReadNamedBitList, ReadNamedBitListValue, ReadNull, ReadObjectIdentifier, ReadOctetString, ReadSequence, ReadSetOf, ReadUtcTime, ThrowIfNotEmpty, TryReadBitString, TryReadCharacterString, TryReadCharacterStringBytes, TryReadInt32, TryReadInt64, TryReadOctetString, TryReadPrimitiveBitString, TryReadPrimitiveCharacterStringBytes, TryReadPrimitiveOctetString, TryReadUInt32, TryReadUInt64 |
| `AsnWriter.Scope` | Dispose |
| `AsnWriter` | CopyTo, Encode, EncodedValueEquals, GetEncodedLength, PopOctetString, PopSequence, PopSetOf, PushOctetString, PushSequence, PushSetOf, Reset, TryEncode, WriteBitString, WriteBoolean, WriteCharacterString, WriteEncodedValue, WriteEnumeratedValue, WriteGeneralizedTime, WriteInteger, WriteIntegerUnsigned, WriteNamedBitList, WriteNull, WriteObjectIdentifier, WriteOctetString, WriteUtcTime |
| `TagClass` |  |
| `UniversalTagNumber` |  |

## System.Formats.Tar

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.formats.tar?view=net-10.0)

| Тип | Методы |
|---|---|
| `GnuTarEntry` |  |
| `PaxGlobalExtendedAttributesTarEntry` |  |
| `PaxTarEntry` |  |
| `PosixTarEntry` |  |
| `TarEntryFormat` |  |
| `TarEntryType` |  |
| `TarEntry` | ExtractToFile, ExtractToFileAsync, ToString |
| `TarFile` | CreateFromDirectory, CreateFromDirectoryAsync, ExtractToDirectory, ExtractToDirectoryAsync |
| `TarReader` | Dispose, DisposeAsync, GetNextEntry, GetNextEntryAsync |
| `TarWriter` | Dispose, DisposeAsync, WriteEntry, WriteEntryAsync |
| `UstarTarEntry` |  |
| `V7TarEntry` |  |

## System.Globalization

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.globalization?view=net-10.0)

| Тип | Методы |
|---|---|
| `CalendarAlgorithmType` |  |
| `CalendarWeekRule` |  |
| `Calendar` | AddDays, AddHours, AddMilliseconds, AddMinutes, AddMonths, AddSeconds, AddWeeks, AddYears, Clone, GetDayOfMonth, GetDayOfWeek, GetDayOfYear, GetDaysInMonth, GetDaysInYear, GetEra, GetHour, GetLeapMonth, GetMilliseconds, GetMinute, GetMonth, GetMonthsInYear, GetSecond, GetWeekOfYear, GetYear, IsLeapDay, IsLeapMonth, IsLeapYear, ReadOnly, ToDateTime, ToFourDigitYear |
| `CharUnicodeInfo` | GetDecimalDigitValue, GetDigitValue, GetNumericValue, GetUnicodeCategory |
| `ChineseLunisolarCalendar` | GetEra |
| `CompareInfo` | Compare, Equals, GetCompareInfo, GetHashCode, GetSortKey, GetSortKeyLength, IndexOf, IsPrefix, IsSortable, IsSuffix, LastIndexOf, ToString |
| `CompareOptions` |  |
| `CultureInfo` | ClearCachedData, Clone, CreateSpecificCulture, Equals, GetConsoleFallbackUICulture, GetCultureInfo, GetCultureInfoByIetfLanguageTag, GetCultures, GetFormat, GetHashCode, ReadOnly, ToString |
| `CultureNotFoundException` | GetObjectData |
| `CultureTypes` |  |
| `DateTimeFormatInfo` | Clone, GetAbbreviatedDayName, GetAbbreviatedEraName, GetAbbreviatedMonthName, GetAllDateTimePatterns, GetDayName, GetEra, GetEraName, GetFormat, GetInstance, GetMonthName, GetShortestDayName, ReadOnly, SetAllDateTimePatterns |
| `DateTimeStyles` |  |
| `DaylightTime` |  |
| `DigitShapes` |  |
| `EastAsianLunisolarCalendar` | AddMonths, AddYears, GetCelestialStem, GetDayOfMonth, GetDayOfWeek, GetDayOfYear, GetDaysInMonth, GetDaysInYear, GetLeapMonth, GetMonth, GetMonthsInYear, GetSexagenaryYear, GetTerrestrialBranch, GetYear, IsLeapDay, IsLeapMonth, IsLeapYear, ToDateTime, ToFourDigitYear |
| `GlobalizationExtensions` | GetStringComparer |
| `GregorianCalendarTypes` |  |
| `GregorianCalendar` | AddMonths, AddYears, GetDayOfMonth, GetDayOfWeek, GetDayOfYear, GetDaysInMonth, GetDaysInYear, GetEra, GetLeapMonth, GetMonth, GetMonthsInYear, GetYear, IsLeapDay, IsLeapMonth, IsLeapYear, ToDateTime, ToFourDigitYear |
| `HebrewCalendar` | AddMonths, AddYears, GetDayOfMonth, GetDayOfWeek, GetDayOfYear, GetDaysInMonth, GetDaysInYear, GetEra, GetLeapMonth, GetMonth, GetMonthsInYear, GetYear, IsLeapDay, IsLeapMonth, IsLeapYear, ToDateTime, ToFourDigitYear |
| `HijriCalendar` | AddMonths, AddYears, GetDayOfMonth, GetDayOfWeek, GetDayOfYear, GetDaysInMonth, GetDaysInYear, GetEra, GetLeapMonth, GetMonth, GetMonthsInYear, GetYear, IsLeapDay, IsLeapMonth, IsLeapYear, ToDateTime, ToFourDigitYear |
| `ISOWeek` | GetWeekOfYear, GetWeeksInYear, GetYear, GetYearEnd, GetYearStart, ToDateOnly, ToDateTime |
| `IdnMapping` | Equals, GetAscii, GetHashCode, GetUnicode |
| `JapaneseCalendar` | AddMonths, AddYears, GetDayOfMonth, GetDayOfWeek, GetDayOfYear, GetDaysInMonth, GetDaysInYear, GetEra, GetLeapMonth, GetMonth, GetMonthsInYear, GetWeekOfYear, GetYear, IsLeapDay, IsLeapMonth, IsLeapYear, ToDateTime, ToFourDigitYear |
| `JapaneseLunisolarCalendar` | GetEra |
| `JulianCalendar` | AddMonths, AddYears, GetDayOfMonth, GetDayOfWeek, GetDayOfYear, GetDaysInMonth, GetDaysInYear, GetEra, GetLeapMonth, GetMonth, GetMonthsInYear, GetYear, IsLeapDay, IsLeapMonth, IsLeapYear, ToDateTime, ToFourDigitYear |
| `KoreanCalendar` | AddMonths, AddYears, GetDayOfMonth, GetDayOfWeek, GetDayOfYear, GetDaysInMonth, GetDaysInYear, GetEra, GetLeapMonth, GetMonth, GetMonthsInYear, GetWeekOfYear, GetYear, IsLeapDay, IsLeapMonth, IsLeapYear, ToDateTime, ToFourDigitYear |
| `KoreanLunisolarCalendar` | GetEra |
| `NumberFormatInfo` | Clone, GetFormat, GetInstance, ReadOnly |
| `NumberStyles` |  |
| `PersianCalendar` | AddMonths, AddYears, GetDayOfMonth, GetDayOfWeek, GetDayOfYear, GetDaysInMonth, GetDaysInYear, GetEra, GetLeapMonth, GetMonth, GetMonthsInYear, GetYear, IsLeapDay, IsLeapMonth, IsLeapYear, ToDateTime, ToFourDigitYear |
| `RegionInfo` | Equals, GetHashCode, ToString |
| `SortKey` | Compare, Equals, GetHashCode, ToString |
| `SortVersion` | Equals, GetHashCode |
| `StringInfo` | Equals, GetHashCode, GetNextTextElement, GetNextTextElementLength, GetTextElementEnumerator, ParseCombiningCharacters, SubstringByTextElements |
| `TaiwanCalendar` | AddMonths, AddYears, GetDayOfMonth, GetDayOfWeek, GetDayOfYear, GetDaysInMonth, GetDaysInYear, GetEra, GetLeapMonth, GetMonth, GetMonthsInYear, GetWeekOfYear, GetYear, IsLeapDay, IsLeapMonth, IsLeapYear, ToDateTime, ToFourDigitYear |
| `TaiwanLunisolarCalendar` | GetEra |
| `TextElementEnumerator` | GetTextElement, MoveNext, Reset |
| `TextInfo` | Clone, Equals, GetHashCode, ReadOnly, ToLower, ToString, ToTitleCase, ToUpper |
| `ThaiBuddhistCalendar` | AddMonths, AddYears, GetDayOfMonth, GetDayOfWeek, GetDayOfYear, GetDaysInMonth, GetDaysInYear, GetEra, GetLeapMonth, GetMonth, GetMonthsInYear, GetWeekOfYear, GetYear, IsLeapDay, IsLeapMonth, IsLeapYear, ToDateTime, ToFourDigitYear |
| `TimeSpanStyles` |  |
| `UmAlQuraCalendar` | AddMonths, AddYears, GetDayOfMonth, GetDayOfWeek, GetDayOfYear, GetDaysInMonth, GetDaysInYear, GetEra, GetLeapMonth, GetMonth, GetMonthsInYear, GetYear, IsLeapDay, IsLeapMonth, IsLeapYear, ToDateTime, ToFourDigitYear |
| `UnicodeCategory` |  |

## System.IO

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.io?view=net-10.0)

| Тип | Методы |
|---|---|
| `BinaryReader` | Close, Dispose, PeekChar, Read, Read7BitEncodedInt, Read7BitEncodedInt64, ReadBoolean, ReadByte, ReadBytes, ReadChar, ReadChars, ReadDecimal, ReadDouble, ReadExactly, ReadHalf, ReadInt16, ReadInt32, ReadInt64, ReadSByte, ReadSingle, ReadString, ReadUInt16, ReadUInt32, ReadUInt64 |
| `BinaryWriter` | Close, Dispose, DisposeAsync, Flush, Seek, Write, Write7BitEncodedInt, Write7BitEncodedInt64 |
| `BufferedStream` | BeginRead, BeginWrite, CopyTo, CopyToAsync, DisposeAsync, EndRead, EndWrite, Flush, FlushAsync, Read, ReadAsync, ReadByte, Seek, SetLength, Write, WriteAsync, WriteByte |
| `DirectoryInfo` | Create, CreateSubdirectory, Delete, EnumerateDirectories, EnumerateFileSystemInfos, EnumerateFiles, GetDirectories, GetFileSystemInfos, GetFiles, MoveTo |
| `DirectoryNotFoundException` |  |
| `Directory` | CreateDirectory, CreateSymbolicLink, CreateTempSubdirectory, Delete, EnumerateDirectories, EnumerateFileSystemEntries, EnumerateFiles, Exists, GetCreationTime, GetCreationTimeUtc, GetCurrentDirectory, GetDirectories, GetDirectoryRoot, GetFileSystemEntries, GetFiles, GetLastAccessTime, GetLastAccessTimeUtc, GetLastWriteTime, GetLastWriteTimeUtc, GetLogicalDrives, GetParent, Move, ResolveLinkTarget, SetCreationTime, SetCreationTimeUtc, SetCurrentDirectory, SetLastAccessTime, SetLastAccessTimeUtc, SetLastWriteTime, SetLastWriteTimeUtc |
| `DriveInfo` | GetDrives, ToString |
| `DriveNotFoundException` |  |
| `DriveType` |  |
| `EndOfStreamException` |  |
| `EnumerationOptions` |  |
| `ErrorEventArgs` | GetException |
| `ErrorEventHandler` | BeginInvoke, EndInvoke |
| `FileAccess` |  |
| `FileAttributes` |  |
| `FileInfo` | AppendText, CopyTo, Create, CreateText, Decrypt, Delete, Encrypt, MoveTo, Open, OpenRead, OpenText, OpenWrite, Replace |
| `FileLoadException` | GetObjectData, ToString |
| `FileMode` |  |
| `FileNotFoundException` | GetObjectData, ToString |
| `FileOptions` |  |
| `FileShare` |  |
| `FileStreamOptions` |  |
| `FileStream` | BeginRead, BeginWrite, CopyTo, CopyToAsync, DisposeAsync, EndRead, EndWrite, Flush, FlushAsync, Lock, Read, ReadAsync, ReadByte, Seek, SetLength, Unlock, Write, WriteAsync, WriteByte |
| `FileSystemAclExtensions` | Create, CreateDirectory, GetAccessControl, SetAccessControl |
| `FileSystemEventArgs` |  |
| `FileSystemEventHandler` | BeginInvoke, EndInvoke |
| `FileSystemInfo` | CreateAsSymbolicLink, Delete, GetObjectData, Refresh, ResolveLinkTarget, ToString |
| `FileSystemWatcher` | BeginInit, EndInit, WaitForChanged |
| `File` | AppendAllBytes, AppendAllBytesAsync, AppendAllLines, AppendAllLinesAsync, AppendAllText, AppendAllTextAsync, AppendText, Copy, Create, CreateSymbolicLink, CreateText, Decrypt, Delete, Encrypt, Exists, GetAttributes, GetCreationTime, GetCreationTimeUtc, GetLastAccessTime, GetLastAccessTimeUtc, GetLastWriteTime, GetLastWriteTimeUtc, GetUnixFileMode, Move, Open, OpenHandle, OpenRead, OpenText, OpenWrite, ReadAllBytes, ReadAllBytesAsync, ReadAllLines, ReadAllLinesAsync, ReadAllText, ReadAllTextAsync, ReadLines, ReadLinesAsync, Replace, ResolveLinkTarget, SetAttributes, SetCreationTime, SetCreationTimeUtc, SetLastAccessTime, SetLastAccessTimeUtc, SetLastWriteTime, SetLastWriteTimeUtc, SetUnixFileMode, WriteAllBytes, WriteAllBytesAsync, WriteAllLines, WriteAllLinesAsync, WriteAllText, WriteAllTextAsync |
| `HandleInheritability` |  |
| `IOException` |  |
| `InternalBufferOverflowException` |  |
| `InvalidDataException` |  |
| `MatchCasing` |  |
| `MatchType` |  |
| `MemoryStream` | BeginRead, BeginWrite, CopyTo, CopyToAsync, EndRead, EndWrite, Flush, FlushAsync, GetBuffer, Read, ReadAsync, ReadByte, Seek, SetLength, ToArray, TryGetBuffer, Write, WriteAsync, WriteByte, WriteTo |
| `NotifyFilters` |  |
| `PathTooLongException` |  |
| `Path` | ChangeExtension, Combine, EndsInDirectorySeparator, Exists, GetDirectoryName, GetExtension, GetFileName, GetFileNameWithoutExtension, GetFullPath, GetInvalidFileNameChars, GetInvalidPathChars, GetPathRoot, GetRandomFileName, GetRelativePath, GetTempFileName, GetTempPath, HasExtension, IsPathFullyQualified, IsPathRooted, Join, TrimEndingDirectorySeparator, TryJoin |
| `RandomAccess` | FlushToDisk, GetLength, Read, ReadAsync, SetLength, Write, WriteAsync |
| `RenamedEventArgs` |  |
| `RenamedEventHandler` | BeginInvoke, EndInvoke |
| `SearchOption` |  |
| `SeekOrigin` |  |
| `StreamReader` | Close, DiscardBufferedData, Peek, Read, ReadAsync, ReadBlock, ReadBlockAsync, ReadLine, ReadLineAsync, ReadToEnd, ReadToEndAsync |
| `StreamWriter` | Close, DisposeAsync, Flush, FlushAsync, Write, WriteAsync, WriteLine, WriteLineAsync |
| `Stream` | BeginRead, BeginWrite, Close, CopyTo, CopyToAsync, Dispose, DisposeAsync, EndRead, EndWrite, Flush, FlushAsync, Read, ReadAsync, ReadAtLeast, ReadAtLeastAsync, ReadByte, ReadExactly, ReadExactlyAsync, Seek, SetLength, Synchronized, Write, WriteAsync, WriteByte |
| `StringReader` | Close, Peek, Read, ReadAsync, ReadBlock, ReadBlockAsync, ReadLine, ReadLineAsync, ReadToEnd, ReadToEndAsync |
| `StringWriter` | Close, FlushAsync, GetStringBuilder, ToString, Write, WriteAsync, WriteLine, WriteLineAsync |
| `TextReader` | Close, Dispose, Peek, Read, ReadAsync, ReadBlock, ReadBlockAsync, ReadLine, ReadLineAsync, ReadToEnd, ReadToEndAsync, Synchronized |
| `TextWriter` | Close, CreateBroadcasting, Dispose, DisposeAsync, Flush, FlushAsync, Synchronized, Write, WriteAsync, WriteLine, WriteLineAsync |
| `UnixFileMode` |  |
| `UnmanagedMemoryAccessor` | Dispose, Read, ReadArray, ReadBoolean, ReadByte, ReadChar, ReadDecimal, ReadDouble, ReadInt16, ReadInt32, ReadInt64, ReadSByte, ReadSingle, ReadUInt16, ReadUInt32, ReadUInt64, Write, WriteArray |
| `UnmanagedMemoryStream` | Flush, FlushAsync, Read, ReadAsync, ReadByte, Seek, SetLength, Write, WriteAsync, WriteByte |
| `WaitForChangedResult` |  |
| `WatcherChangeTypes` |  |

## System.IO.Compression

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.io.compression?view=net-10.0)

| Тип | Методы |
|---|---|
| `BrotliCompressionOptions` |  |
| `BrotliDecoder` | Decompress, Dispose, TryDecompress |
| `BrotliEncoder` | Compress, Dispose, Flush, GetMaxCompressedLength, TryCompress |
| `BrotliStream` | BeginRead, BeginWrite, DisposeAsync, EndRead, EndWrite, Flush, FlushAsync, Read, ReadAsync, ReadByte, Seek, SetLength, Write, WriteAsync, WriteByte |
| `CompressionLevel` |  |
| `CompressionMode` |  |
| `DeflateStream` | BeginRead, BeginWrite, CopyTo, CopyToAsync, DisposeAsync, EndRead, EndWrite, Flush, FlushAsync, Read, ReadAsync, ReadByte, Seek, SetLength, Write, WriteAsync, WriteByte |
| `GZipStream` | BeginRead, BeginWrite, CopyTo, CopyToAsync, DisposeAsync, EndRead, EndWrite, Flush, FlushAsync, Read, ReadAsync, ReadByte, Seek, SetLength, Write, WriteAsync, WriteByte |
| `ZLibCompressionOptions` |  |
| `ZLibCompressionStrategy` |  |
| `ZLibStream` | BeginRead, BeginWrite, CopyTo, CopyToAsync, DisposeAsync, EndRead, EndWrite, Flush, FlushAsync, Read, ReadAsync, ReadByte, Seek, SetLength, Write, WriteAsync, WriteByte |
| `ZipArchiveEntry` | Delete, Open, OpenAsync, ToString |
| `ZipArchiveMode` |  |
| `ZipArchive` | CreateAsync, CreateEntry, Dispose, DisposeAsync, GetEntry |
| `ZipFileExtensions` | CreateEntryFromFile, CreateEntryFromFileAsync, ExtractToDirectory, ExtractToDirectoryAsync, ExtractToFile, ExtractToFileAsync |
| `ZipFile` | CreateFromDirectory, CreateFromDirectoryAsync, ExtractToDirectory, ExtractToDirectoryAsync, Open, OpenAsync, OpenRead, OpenReadAsync |

## System.IO.Enumeration

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.io.enumeration?view=net-10.0)

| Тип | Методы |
|---|---|
| `FileSystemEntry` | ToFileSystemInfo, ToFullPath, ToSpecifiedFullPath |
| `FileSystemEnumerable<TResult>.FindPredicate` | BeginInvoke, EndInvoke |
| `FileSystemEnumerable<TResult>.FindTransform` | BeginInvoke, EndInvoke |
| `FileSystemEnumerable<TResult>` | GetEnumerator |
| `FileSystemEnumerator<TResult>` | Dispose, MoveNext, Reset |
| `FileSystemName` | MatchesSimpleExpression, MatchesWin32Expression, TranslateWin32Expression |

## System.IO.IsolatedStorage

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.io.isolatedstorage?view=net-10.0)

| Тип | Методы |
|---|---|
| `INormalizeForIsolatedStorage` | Normalize |
| `IsolatedStorageException` |  |
| `IsolatedStorageFileStream` | BeginRead, BeginWrite, DisposeAsync, EndRead, EndWrite, Flush, FlushAsync, Lock, Read, ReadAsync, ReadByte, Seek, SetLength, Unlock, Write, WriteAsync, WriteByte |
| `IsolatedStorageFile` | Close, CopyFile, CreateDirectory, CreateFile, DeleteDirectory, DeleteFile, DirectoryExists, Dispose, FileExists, GetCreationTime, GetDirectoryNames, GetEnumerator, GetFileNames, GetLastAccessTime, GetLastWriteTime, GetMachineStoreForApplication, GetMachineStoreForAssembly, GetMachineStoreForDomain, GetStore, GetUserStoreForApplication, GetUserStoreForAssembly, GetUserStoreForDomain, GetUserStoreForSite, IncreaseQuotaTo, MoveDirectory, MoveFile, OpenFile, Remove |
| `IsolatedStorageScope` |  |
| `IsolatedStorage` | IncreaseQuotaTo, Remove |

## System.IO.MemoryMappedFiles

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.io.memorymappedfiles?view=net-10.0)

| Тип | Методы |
|---|---|
| `MemoryMappedFileAccess` |  |
| `MemoryMappedFileOptions` |  |
| `MemoryMappedFileRights` |  |
| `MemoryMappedFile` | CreateFromFile, CreateNew, CreateOrOpen, CreateViewAccessor, CreateViewStream, Dispose, OpenExisting |
| `MemoryMappedViewAccessor` | Flush |
| `MemoryMappedViewStream` | Flush, SetLength |

## System.IO.Pipelines

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.io.pipelines?view=net-10.0)

| Тип | Методы |
|---|---|
| `FlushResult` |  |
| `IDuplexPipe` |  |
| `PipeOptions` |  |
| `PipeReader` | AdvanceTo, AsStream, CancelPendingRead, Complete, CompleteAsync, CopyToAsync, Create, OnWriterCompleted, ReadAsync, ReadAtLeastAsync, TryRead |
| `PipeScheduler` | Schedule |
| `PipeWriter` | Advance, AsStream, CancelPendingFlush, Complete, CompleteAsync, Create, FlushAsync, GetMemory, GetSpan, OnReaderCompleted, WriteAsync |
| `Pipe` | Reset |
| `ReadResult` |  |
| `StreamPipeExtensions` | CopyToAsync |
| `StreamPipeReaderOptions` |  |
| `StreamPipeWriterOptions` |  |

## System.IO.Pipes

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.io.pipes?view=net-10.0)

| Тип | Методы |
|---|---|
| `AnonymousPipeClientStream` |  |
| `AnonymousPipeServerStreamAcl` | Create |
| `AnonymousPipeServerStream` | DisposeLocalCopyOfClientHandle, GetClientHandleAsString |
| `NamedPipeClientStream` | Connect, ConnectAsync |
| `NamedPipeServerStreamAcl` | Create |
| `NamedPipeServerStream` | BeginWaitForConnection, Disconnect, EndWaitForConnection, GetImpersonationUserName, RunAsClient, WaitForConnection, WaitForConnectionAsync |
| `PipeAccessRights` |  |
| `PipeAccessRule` |  |
| `PipeAuditRule` |  |
| `PipeDirection` |  |
| `PipeOptions` |  |
| `PipeSecurity` | AccessRuleFactory, AddAccessRule, AddAuditRule, AuditRuleFactory, RemoveAccessRule, RemoveAccessRuleSpecific, RemoveAuditRule, RemoveAuditRuleAll, RemoveAuditRuleSpecific, ResetAccessRule, SetAccessRule, SetAuditRule |
| `PipeStreamImpersonationWorker` | BeginInvoke, EndInvoke |
| `PipeStream` | BeginRead, BeginWrite, EndRead, EndWrite, Flush, FlushAsync, Read, ReadAsync, ReadByte, Seek, SetLength, WaitForPipeDrain, Write, WriteAsync, WriteByte |
| `PipeTransmissionMode` |  |
| `PipesAclExtensions` | GetAccessControl, SetAccessControl |

## System.Linq

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.linq?view=net-10.0)

| Тип | Методы |
|---|---|
| `AsyncEnumerable` | AggregateAsync, AggregateBy, AllAsync, AnyAsync, Append, AverageAsync, Cast, Chunk, Concat, ContainsAsync, CountAsync, CountBy, DefaultIfEmpty, Distinct, DistinctBy, ElementAtAsync, ElementAtOrDefaultAsync, Empty, Except, ExceptBy, FirstAsync, FirstOrDefaultAsync, GroupBy, GroupJoin, Index, InfiniteSequence, Intersect, IntersectBy, Join, LastAsync, LastOrDefaultAsync, LeftJoin, LongCountAsync, MaxAsync, MaxByAsync, MinAsync, MinByAsync, OfType, Order, OrderBy, OrderByDescending, OrderDescending, Prepend, Range, Repeat, Reverse, RightJoin, Select, SelectMany, Sequence, SequenceEqualAsync, Shuffle, SingleAsync, SingleOrDefaultAsync, Skip, SkipLast, SkipWhile, SumAsync, Take, TakeLast, TakeWhile, ThenBy, ThenByDescending, ToArrayAsync, ToAsyncEnumerable, ToDictionaryAsync, ToHashSetAsync, ToListAsync, ToLookupAsync, Union, UnionBy, Where, Zip |
| `EnumerableExecutor<T>` |  |
| `EnumerableExecutor` |  |
| `EnumerableQuery<T>` | ToString |
| `EnumerableQuery` |  |
| `Enumerable` | Aggregate, AggregateBy, All, Any, Append, AsEnumerable, Average, Cast, Chunk, Concat, Contains, Count, CountBy, DefaultIfEmpty, Distinct, DistinctBy, ElementAt, ElementAtOrDefault, Empty, Except, ExceptBy, First, FirstOrDefault, GroupBy, GroupJoin, Index, InfiniteSequence, Intersect, IntersectBy, Join, Last, LastOrDefault, LeftJoin, LongCount, Max, MaxBy, Min, MinBy, OfType, Order, OrderBy, OrderByDescending, OrderDescending, Prepend, Range, Repeat, Reverse, RightJoin, Select, SelectMany, Sequence, SequenceEqual, Shuffle, Single, SingleOrDefault, Skip, SkipLast, SkipWhile, Sum, Take, TakeLast, TakeWhile, ThenBy, ThenByDescending, ToArray, ToDictionary, ToHashSet, ToList, ToLookup, TryGetNonEnumeratedCount, Union, UnionBy, Where, Zip |
| `IGrouping<TKey, TElement>` |  |
| `ILookup<TKey, TElement>` | Contains |
| `IOrderedAsyncEnumerable<TElement>` | CreateOrderedAsyncEnumerable |
| `IOrderedEnumerable<TElement>` | CreateOrderedEnumerable |
| `IOrderedQueryable<T>` |  |
| `IOrderedQueryable` |  |
| `IQueryProvider` | CreateQuery, Execute |
| `IQueryable<T>` |  |
| `IQueryable` |  |
| `ImmutableArrayExtensions` | Aggregate, All, Any, ElementAt, ElementAtOrDefault, First, FirstOrDefault, Last, LastOrDefault, Select, SelectMany, SequenceEqual, Single, SingleOrDefault, ToArray, ToDictionary, Where |
| `Lookup<TKey, TElement>` | ApplyResultSelector, Contains, GetEnumerator |
| `OrderedParallelQuery<TSource>` | GetEnumerator |
| `ParallelEnumerable` | Aggregate, All, Any, AsEnumerable, AsOrdered, AsParallel, AsSequential, AsUnordered, Average, Cast, Concat, Contains, Count, DefaultIfEmpty, Distinct, ElementAt, ElementAtOrDefault, Empty, Except, First, FirstOrDefault, ForAll, GroupBy, GroupJoin, Intersect, Join, Last, LastOrDefault, LongCount, Max, Min, OfType, OrderBy, OrderByDescending, Range, Repeat, Reverse, Select, SelectMany, SequenceEqual, Single, SingleOrDefault, Skip, SkipWhile, Sum, Take, TakeWhile, ThenBy, ThenByDescending, ToArray, ToDictionary, ToList, ToLookup, Union, Where, WithCancellation, WithDegreeOfParallelism, WithExecutionMode, WithMergeOptions, Zip |
| `ParallelExecutionMode` |  |
| `ParallelMergeOptions` |  |
| `ParallelQuery<TSource>` | GetEnumerator |
| `ParallelQuery` |  |
| `Queryable` | Aggregate, AggregateBy, All, Any, Append, AsQueryable, Average, Cast, Chunk, Concat, Contains, Count, CountBy, DefaultIfEmpty, Distinct, DistinctBy, ElementAt, ElementAtOrDefault, Except, ExceptBy, First, FirstOrDefault, GroupBy, GroupJoin, Index, Intersect, IntersectBy, Join, Last, LastOrDefault, LeftJoin, LongCount, Max, MaxBy, Min, MinBy, OfType, Order, OrderBy, OrderByDescending, OrderDescending, Prepend, Reverse, RightJoin, Select, SelectMany, SequenceEqual, Shuffle, Single, SingleOrDefault, Skip, SkipLast, SkipWhile, Sum, Take, TakeLast, TakeWhile, ThenBy, ThenByDescending, Union, UnionBy, Where, Zip |

## System.Linq.Expressions

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.linq.expressions?view=net-10.0)

| Тип | Методы |
|---|---|
| `BinaryExpression` | Reduce, Update |
| `BlockExpression` | Update |
| `CatchBlock` | ToString, Update |
| `ConditionalExpression` | Update |
| `ConstantExpression` |  |
| `DebugInfoExpression` |  |
| `DefaultExpression` |  |
| `DynamicExpressionVisitor` |  |
| `DynamicExpression` | Dynamic, MakeDynamic, Update |
| `ElementInit` | ToString, Update |
| `Expression<TDelegate>` | Compile, Update |
| `ExpressionType` |  |
| `ExpressionVisitor` | Visit, VisitAndConvert |
| `Expression` | Add, AddAssign, AddAssignChecked, AddChecked, And, AndAlso, AndAssign, ArrayAccess, ArrayIndex, ArrayLength, Assign, Bind, Block, Break, Call, Catch, ClearDebugInfo, Coalesce, Condition, Constant, Continue, Convert, ConvertChecked, DebugInfo, Decrement, Default, Divide, DivideAssign, Dynamic, ElementInit, Empty, Equal, ExclusiveOr, ExclusiveOrAssign, Field, GetActionType, GetDelegateType, GetFuncType, Goto, GreaterThan, GreaterThanOrEqual, IfThen, IfThenElse, Increment, Invoke, IsFalse, IsTrue, Label, Lambda, LeftShift, LeftShiftAssign, LessThan, LessThanOrEqual, ListBind, ListInit, Loop, MakeBinary, MakeCatchBlock, MakeDynamic, MakeGoto, MakeIndex, MakeMemberAccess, MakeTry, MakeUnary, MemberBind, MemberInit, Modulo, ModuloAssign, Multiply, MultiplyAssign, MultiplyAssignChecked, MultiplyChecked, Negate, NegateChecked, New, NewArrayBounds, NewArrayInit, Not, NotEqual, OnesComplement, Or, OrAssign, OrElse, Parameter, PostDecrementAssign, PostIncrementAssign, Power, PowerAssign, PreDecrementAssign, PreIncrementAssign, Property, PropertyOrField, Quote, Reduce, ReduceAndCheck, ReduceExtensions, ReferenceEqual, ReferenceNotEqual, Rethrow, Return, RightShift, RightShiftAssign, RuntimeVariables, Subtract, SubtractAssign, SubtractAssignChecked, SubtractChecked, Switch, SwitchCase, SymbolDocument, Throw, ToString, TryCatch, TryCatchFinally, TryFault, TryFinally, TryGetActionType, TryGetFuncType, TypeAs, TypeEqual, TypeIs, UnaryPlus, Unbox, Variable |
| `GotoExpressionKind` |  |
| `GotoExpression` | Update |
| `IArgumentProvider` | GetArgument |
| `IDynamicExpression` | CreateCallSite, Rewrite |
| `IndexExpression` | Update |
| `InvocationExpression` | Update |
| `LabelExpression` | Update |
| `LabelTarget` | ToString |
| `LambdaExpression` | Compile |
| `ListInitExpression` | Reduce, Update |
| `LoopExpression` | Update |
| `MemberAssignment` | Update |
| `MemberBindingType` |  |
| `MemberBinding` | ToString |
| `MemberExpression` | Update |
| `MemberInitExpression` | Reduce, Update |
| `MemberListBinding` | Update |
| `MemberMemberBinding` | Update |
| `MethodCallExpression` | Update |
| `NewArrayExpression` | Update |
| `NewExpression` | Update |
| `ParameterExpression` |  |
| `RuntimeVariablesExpression` | Update |
| `SwitchCase` | ToString, Update |
| `SwitchExpression` | Update |
| `SymbolDocumentInfo` |  |
| `TryExpression` | Update |
| `TypeBinaryExpression` | Update |
| `UnaryExpression` | Reduce, Update |

## System.Net

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.net?view=net-10.0)

| Тип | Методы |
|---|---|
| `AuthenticationManager` | Authenticate, PreAuthenticate, Register, Unregister |
| `AuthenticationSchemeSelector` | BeginInvoke, EndInvoke |
| `AuthenticationSchemes` |  |
| `Authorization` |  |
| `BindIPEndPoint` | BeginInvoke, EndInvoke |
| `CookieCollection` | Add, Clear, Contains, CopyTo, GetEnumerator, Remove |
| `CookieContainer` | Add, GetAllCookies, GetCookieHeader, GetCookies, SetCookies |
| `CookieException` | GetObjectData |
| `Cookie` | Equals, GetHashCode, ToString |
| `CredentialCache` | Add, GetCredential, GetEnumerator, Remove |
| `DecompressionMethods` |  |
| `DnsEndPoint` | Equals, GetHashCode, ToString |
| `Dns` | BeginGetHostAddresses, BeginGetHostByName, BeginGetHostEntry, BeginResolve, EndGetHostAddresses, EndGetHostByName, EndGetHostEntry, EndResolve, GetHostAddresses, GetHostAddressesAsync, GetHostByAddress, GetHostByName, GetHostEntry, GetHostEntryAsync, GetHostName, Resolve |
| `DownloadDataCompletedEventArgs` |  |
| `DownloadDataCompletedEventHandler` | BeginInvoke, EndInvoke |
| `DownloadProgressChangedEventArgs` |  |
| `DownloadProgressChangedEventHandler` | BeginInvoke, EndInvoke |
| `DownloadStringCompletedEventArgs` |  |
| `DownloadStringCompletedEventHandler` | BeginInvoke, EndInvoke |
| `EndPoint` | Create, Serialize |
| `FileWebRequest` | Abort, BeginGetRequestStream, BeginGetResponse, EndGetRequestStream, EndGetResponse, GetRequestStream, GetRequestStreamAsync, GetResponse, GetResponseAsync |
| `FileWebResponse` | Close, GetResponseStream |
| `FtpStatusCode` |  |
| `FtpWebRequest` | Abort, BeginGetRequestStream, BeginGetResponse, EndGetRequestStream, EndGetResponse, GetRequestStream, GetResponse |
| `FtpWebResponse` | Close, GetResponseStream |
| `GlobalProxySelection` | GetEmptyWebProxy |
| `HttpContinueDelegate` | BeginInvoke, EndInvoke |
| `HttpListener.ExtendedProtectionSelector` | BeginInvoke, EndInvoke |
| `HttpListenerBasicIdentity` |  |
| `HttpListenerContext` | AcceptWebSocketAsync |
| `HttpListenerException` |  |
| `HttpListenerPrefixCollection` | Add, Clear, Contains, CopyTo, GetEnumerator, Remove |
| `HttpListenerRequest` | BeginGetClientCertificate, EndGetClientCertificate, GetClientCertificate, GetClientCertificateAsync |
| `HttpListenerResponse` | Abort, AddHeader, AppendCookie, AppendHeader, Close, CopyFrom, Redirect, SetCookie |
| `HttpListenerTimeoutManager` |  |
| `HttpListener` | Abort, BeginGetContext, Close, EndGetContext, GetContext, GetContextAsync, Start, Stop |
| `HttpRequestHeader` |  |
| `HttpResponseHeader` |  |
| `HttpStatusCode` |  |
| `HttpVersion` |  |
| `HttpWebRequest` | Abort, AddRange, BeginGetRequestStream, BeginGetResponse, EndGetRequestStream, EndGetResponse, GetRequestStream, GetResponse |
| `HttpWebResponse` | Close, GetResponseHeader, GetResponseStream |
| `IAuthenticationModule` | Authenticate, PreAuthenticate |
| `ICredentialPolicy` | ShouldSendCredential |
| `ICredentialsByHost` | GetCredential |
| `ICredentials` | GetCredential |
| `IPAddress` | Equals, GetAddressBytes, GetHashCode, HostToNetworkOrder, IsLoopback, IsValid, IsValidUtf8, MapToIPv4, MapToIPv6, NetworkToHostOrder, Parse, ToString, TryFormat, TryParse, TryWriteBytes |
| `IPEndPoint` | Create, Equals, GetHashCode, Parse, Serialize, ToString, TryParse |
| `IPHostEntry` |  |
| `IPNetwork` | Contains, Equals, GetHashCode, Parse, ToString, TryFormat, TryParse |
| `IWebProxyScript` | Close, Load, Run |
| `IWebProxy` | GetProxy, IsBypassed |
| `IWebRequestCreate` | Create |
| `NetworkCredential` | GetCredential |
| `OpenReadCompletedEventArgs` |  |
| `OpenReadCompletedEventHandler` | BeginInvoke, EndInvoke |
| `OpenWriteCompletedEventArgs` |  |
| `OpenWriteCompletedEventHandler` | BeginInvoke, EndInvoke |
| `ProtocolViolationException` | GetObjectData |
| `SecurityProtocolType` |  |
| `ServicePointManager` | FindServicePoint, SetTcpKeepAlive |
| `ServicePoint` | CloseConnectionGroup, SetTcpKeepAlive |
| `SocketAddress` | Equals, GetHashCode, GetMaximumAddressSize, ToString |
| `TransportContext` | GetChannelBinding |
| `UploadDataCompletedEventArgs` |  |
| `UploadDataCompletedEventHandler` | BeginInvoke, EndInvoke |
| `UploadFileCompletedEventArgs` |  |
| `UploadFileCompletedEventHandler` | BeginInvoke, EndInvoke |
| `UploadProgressChangedEventArgs` |  |
| `UploadProgressChangedEventHandler` | BeginInvoke, EndInvoke |
| `UploadStringCompletedEventArgs` |  |
| `UploadStringCompletedEventHandler` | BeginInvoke, EndInvoke |
| `UploadValuesCompletedEventArgs` |  |
| `UploadValuesCompletedEventHandler` | BeginInvoke, EndInvoke |
| `WebClient` | CancelAsync, DownloadData, DownloadDataAsync, DownloadDataTaskAsync, DownloadFile, DownloadFileAsync, DownloadFileTaskAsync, DownloadString, DownloadStringAsync, DownloadStringTaskAsync, OpenRead, OpenReadAsync, OpenReadTaskAsync, OpenWrite, OpenWriteAsync, OpenWriteTaskAsync, UploadData, UploadDataAsync, UploadDataTaskAsync, UploadFile, UploadFileAsync, UploadFileTaskAsync, UploadString, UploadStringAsync, UploadStringTaskAsync, UploadValues, UploadValuesAsync, UploadValuesTaskAsync |
| `WebExceptionStatus` |  |
| `WebException` | GetObjectData |
| `WebHeaderCollection` | Add, Clear, Get, GetEnumerator, GetKey, GetObjectData, GetValues, IsRestricted, OnDeserialization, Remove, Set, ToByteArray, ToString |
| `WebProxy` | GetDefaultProxy, GetProxy, IsBypassed |
| `WebRequestMethods.File` |  |
| `WebRequestMethods.Ftp` |  |
| `WebRequestMethods.Http` |  |
| `WebRequestMethods` |  |
| `WebRequest` | Abort, BeginGetRequestStream, BeginGetResponse, Create, CreateDefault, CreateHttp, EndGetRequestStream, EndGetResponse, GetRequestStream, GetRequestStreamAsync, GetResponse, GetResponseAsync, GetSystemWebProxy, RegisterPrefix |
| `WebResponse` | Close, Dispose, GetResponseStream |
| `WebUtility` | HtmlDecode, HtmlEncode, UrlDecode, UrlDecodeToBytes, UrlEncode, UrlEncodeToBytes |
| `WriteStreamClosedEventArgs` |  |
| `WriteStreamClosedEventHandler` | BeginInvoke, EndInvoke |

## System.Net.Cache

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.net.cache?view=net-10.0)

| Тип | Методы |
|---|---|
| `HttpCacheAgeControl` |  |
| `HttpRequestCacheLevel` |  |
| `HttpRequestCachePolicy` | ToString |
| `RequestCacheLevel` |  |
| `RequestCachePolicy` | ToString |

## System.Net.Http

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.net.http?view=net-10.0)

| Тип | Методы |
|---|---|
| `ByteArrayContent` |  |
| `ClientCertificateOption` |  |
| `DelegatingHandler` |  |
| `FormUrlEncodedContent` |  |
| `HeaderEncodingSelector<TContext>` | BeginInvoke, EndInvoke |
| `HttpClientHandler` |  |
| `HttpClient` | CancelPendingRequests, DeleteAsync, GetAsync, GetByteArrayAsync, GetStreamAsync, GetStringAsync, PatchAsync, PostAsync, PutAsync, Send, SendAsync |
| `HttpCompletionOption` |  |
| `HttpContent` | CopyTo, CopyToAsync, Dispose, LoadIntoBufferAsync, ReadAsByteArrayAsync, ReadAsStream, ReadAsStreamAsync, ReadAsStringAsync |
| `HttpIOException` |  |
| `HttpKeepAlivePingPolicy` |  |
| `HttpMessageHandler` | Dispose |
| `HttpMessageInvoker` | Dispose, Send, SendAsync |
| `HttpMethod` | Equals, GetHashCode, Parse, ToString |
| `HttpProtocolException` |  |
| `HttpRequestError` |  |
| `HttpRequestException` |  |
| `HttpRequestMessage` | Dispose, ToString |
| `HttpRequestOptionsKey<TValue>` |  |
| `HttpRequestOptions` | Set, TryGetValue |
| `HttpResponseMessage` | Dispose, EnsureSuccessStatusCode, ToString |
| `HttpVersionPolicy` |  |
| `MessageProcessingHandler` |  |
| `MultipartContent` | Add, GetEnumerator |
| `MultipartFormDataContent` | Add |
| `ReadOnlyMemoryContent` |  |
| `SocketsHttpConnectionContext` |  |
| `SocketsHttpHandler` |  |
| `SocketsHttpPlaintextStreamFilterContext` |  |
| `StreamContent` |  |
| `StringContent` |  |

## System.Net.Http.Headers

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.net.http.headers?view=net-10.0)

| Тип | Методы |
|---|---|
| `AuthenticationHeaderValue` | Equals, GetHashCode, Parse, ToString, TryParse |
| `CacheControlHeaderValue` | Equals, GetHashCode, Parse, ToString, TryParse |
| `ContentDispositionHeaderValue` | Equals, GetHashCode, Parse, ToString, TryParse |
| `ContentRangeHeaderValue` | Equals, GetHashCode, Parse, ToString, TryParse |
| `EntityTagHeaderValue` | Equals, GetHashCode, Parse, ToString, TryParse |
| `HeaderStringValues.Enumerator` | Dispose, MoveNext |
| `HeaderStringValues` | GetEnumerator, ToString |
| `HttpContentHeaders` |  |
| `HttpHeaderValueCollection<T>` | Add, Clear, Contains, CopyTo, GetEnumerator, ParseAdd, Remove, ToString, TryParseAdd |
| `HttpHeadersNonValidated.Enumerator` | Dispose, MoveNext |
| `HttpHeadersNonValidated` | Contains, GetEnumerator, TryGetValues |
| `HttpHeaders` | Add, Clear, Contains, GetEnumerator, GetValues, Remove, ToString, TryAddWithoutValidation, TryGetValues |
| `HttpRequestHeaders` |  |
| `HttpResponseHeaders` |  |
| `MediaTypeHeaderValue` | Equals, GetHashCode, Parse, ToString, TryParse |
| `MediaTypeWithQualityHeaderValue` | Parse, TryParse |
| `NameValueHeaderValue` | Equals, GetHashCode, Parse, ToString, TryParse |
| `NameValueWithParametersHeaderValue` | Equals, GetHashCode, Parse, ToString, TryParse |
| `ProductHeaderValue` | Equals, GetHashCode, Parse, ToString, TryParse |
| `ProductInfoHeaderValue` | Equals, GetHashCode, Parse, ToString, TryParse |
| `RangeConditionHeaderValue` | Equals, GetHashCode, Parse, ToString, TryParse |
| `RangeHeaderValue` | Equals, GetHashCode, Parse, ToString, TryParse |
| `RangeItemHeaderValue` | Equals, GetHashCode, ToString |
| `RetryConditionHeaderValue` | Equals, GetHashCode, Parse, ToString, TryParse |
| `StringWithQualityHeaderValue` | Equals, GetHashCode, Parse, ToString, TryParse |
| `TransferCodingHeaderValue` | Equals, GetHashCode, Parse, ToString, TryParse |
| `TransferCodingWithQualityHeaderValue` | Parse, TryParse |
| `ViaHeaderValue` | Equals, GetHashCode, Parse, ToString, TryParse |
| `WarningHeaderValue` | Equals, GetHashCode, Parse, ToString, TryParse |

## System.Net.Http.Json

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.net.http.json?view=net-10.0)

| Тип | Методы |
|---|---|
| `HttpClientJsonExtensions` | DeleteFromJsonAsync, GetFromJsonAsAsyncEnumerable, GetFromJsonAsync, PatchAsJsonAsync, PostAsJsonAsync, PutAsJsonAsync |
| `HttpContentJsonExtensions` | ReadFromJsonAsAsyncEnumerable, ReadFromJsonAsync |
| `JsonContent` | Create |

## System.Net.Http.Metrics

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.net.http.metrics?view=net-10.0)

| Тип | Методы |
|---|---|
| `HttpMetricsEnrichmentContext` | AddCallback, AddCustomTag |

## System.Net.Mail

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.net.mail?view=net-10.0)

| Тип | Методы |
|---|---|
| `AlternateViewCollection` | Dispose |
| `AlternateView` | CreateAlternateViewFromString |
| `AttachmentBase` | Dispose |
| `AttachmentCollection` | Dispose |
| `Attachment` | CreateAttachmentFromString |
| `DeliveryNotificationOptions` |  |
| `LinkedResourceCollection` | Dispose |
| `LinkedResource` | CreateLinkedResourceFromString |
| `MailAddressCollection` | Add, ToString |
| `MailAddress` | Equals, GetHashCode, ToString, TryCreate |
| `MailMessage` | Dispose |
| `MailPriority` |  |
| `SendCompletedEventHandler` | BeginInvoke, EndInvoke |
| `SmtpClient` | Dispose, Send, SendAsync, SendAsyncCancel, SendMailAsync |
| `SmtpDeliveryFormat` |  |
| `SmtpDeliveryMethod` |  |
| `SmtpException` | GetObjectData |
| `SmtpFailedRecipientException` | GetObjectData |
| `SmtpFailedRecipientsException` | GetObjectData |
| `SmtpStatusCode` |  |

## System.Net.Mime

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.net.mime?view=net-10.0)

| Тип | Методы |
|---|---|
| `ContentDisposition` | Equals, GetHashCode, ToString |
| `ContentType` | Equals, GetHashCode, ToString |
| `DispositionTypeNames` |  |
| `MediaTypeNames.Application` |  |
| `MediaTypeNames.Font` |  |
| `MediaTypeNames.Image` |  |
| `MediaTypeNames.Multipart` |  |
| `MediaTypeNames.Text` |  |
| `MediaTypeNames` |  |
| `TransferEncoding` |  |

## System.Net.NetworkInformation

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.net.networkinformation?view=net-10.0)

| Тип | Методы |
|---|---|
| `DuplicateAddressDetectionState` |  |
| `GatewayIPAddressInformationCollection` | Add, Clear, Contains, CopyTo, GetEnumerator, Remove |
| `GatewayIPAddressInformation` |  |
| `IPAddressCollection` | Add, Clear, Contains, CopyTo, GetEnumerator, Remove |
| `IPAddressInformationCollection` | Add, Clear, Contains, CopyTo, GetEnumerator, Remove |
| `IPAddressInformation` |  |
| `IPGlobalProperties` | BeginGetUnicastAddresses, EndGetUnicastAddresses, GetActiveTcpConnections, GetActiveTcpListeners, GetActiveUdpListeners, GetIPGlobalProperties, GetIPv4GlobalStatistics, GetIPv6GlobalStatistics, GetIcmpV4Statistics, GetIcmpV6Statistics, GetTcpIPv4Statistics, GetTcpIPv6Statistics, GetUdpIPv4Statistics, GetUdpIPv6Statistics, GetUnicastAddresses, GetUnicastAddressesAsync |
| `IPGlobalStatistics` |  |
| `IPInterfaceProperties` | GetIPv4Properties, GetIPv6Properties |
| `IPInterfaceStatistics` |  |
| `IPStatus` |  |
| `IPv4InterfaceProperties` |  |
| `IPv4InterfaceStatistics` |  |
| `IPv6InterfaceProperties` | GetScopeId |
| `IcmpV4Statistics` |  |
| `IcmpV6Statistics` |  |
| `MulticastIPAddressInformationCollection` | Add, Clear, Contains, CopyTo, GetEnumerator, Remove |
| `MulticastIPAddressInformation` |  |
| `NetBiosNodeType` |  |
| `NetworkAddressChangedEventHandler` | BeginInvoke, EndInvoke |
| `NetworkAvailabilityChangedEventHandler` | BeginInvoke, EndInvoke |
| `NetworkAvailabilityEventArgs` |  |
| `NetworkChange` | RegisterNetworkChange |
| `NetworkInformationException` |  |
| `NetworkInterfaceComponent` |  |
| `NetworkInterfaceType` |  |
| `NetworkInterface` | GetAllNetworkInterfaces, GetIPProperties, GetIPStatistics, GetIPv4Statistics, GetIsNetworkAvailable, GetPhysicalAddress, Supports |
| `OperationalStatus` |  |
| `PhysicalAddress` | Equals, GetAddressBytes, GetHashCode, Parse, ToString, TryParse |
| `PingCompletedEventArgs` |  |
| `PingCompletedEventHandler` | BeginInvoke, EndInvoke |
| `PingException` |  |
| `PingOptions` |  |
| `PingReply` |  |
| `Ping` | Send, SendAsync, SendAsyncCancel, SendPingAsync |
| `PrefixOrigin` |  |
| `ScopeLevel` |  |
| `SuffixOrigin` |  |
| `TcpConnectionInformation` |  |
| `TcpState` |  |
| `TcpStatistics` |  |
| `UdpStatistics` |  |
| `UnicastIPAddressInformationCollection` | Add, Clear, Contains, CopyTo, GetEnumerator, Remove |
| `UnicastIPAddressInformation` |  |

## System.Net.Quic

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.net.quic?view=net-10.0)

| Тип | Методы |
|---|---|
| `QuicAbortDirection` |  |
| `QuicClientConnectionOptions` |  |
| `QuicConnectionOptions` |  |
| `QuicConnection` | AcceptInboundStreamAsync, CloseAsync, ConnectAsync, DisposeAsync, OpenOutboundStreamAsync, ToString |
| `QuicError` |  |
| `QuicException` |  |
| `QuicListenerOptions` |  |
| `QuicListener` | AcceptConnectionAsync, DisposeAsync, ListenAsync, ToString |
| `QuicReceiveWindowSizes` |  |
| `QuicServerConnectionOptions` |  |
| `QuicStreamCapacityChangedArgs` |  |
| `QuicStreamType` |  |
| `QuicStream` | Abort, BeginRead, BeginWrite, CompleteWrites, DisposeAsync, EndRead, EndWrite, Flush, FlushAsync, Read, ReadAsync, ReadByte, Seek, SetLength, ToString, Write, WriteAsync, WriteByte |

## System.Net.Security

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.net.security?view=net-10.0)

| Тип | Методы |
|---|---|
| `AuthenticatedStream` | DisposeAsync |
| `AuthenticationLevel` |  |
| `CipherSuitesPolicy` |  |
| `EncryptionPolicy` |  |
| `LocalCertificateSelectionCallback` | BeginInvoke, EndInvoke |
| `NegotiateAuthenticationClientOptions` |  |
| `NegotiateAuthenticationServerOptions` |  |
| `NegotiateAuthenticationStatusCode` |  |
| `NegotiateAuthentication` | ComputeIntegrityCheck, Dispose, GetOutgoingBlob, Unwrap, UnwrapInPlace, VerifyIntegrityCheck, Wrap |
| `NegotiateStream` | AuthenticateAsClient, AuthenticateAsClientAsync, AuthenticateAsServer, AuthenticateAsServerAsync, BeginAuthenticateAsClient, BeginAuthenticateAsServer, BeginRead, BeginWrite, DisposeAsync, EndAuthenticateAsClient, EndAuthenticateAsServer, EndRead, EndWrite, Flush, FlushAsync, Read, ReadAsync, Seek, SetLength, Write, WriteAsync |
| `ProtectionLevel` |  |
| `RemoteCertificateValidationCallback` | BeginInvoke, EndInvoke |
| `ServerCertificateSelectionCallback` | BeginInvoke, EndInvoke |
| `ServerOptionsSelectionCallback` | BeginInvoke, EndInvoke |
| `SslApplicationProtocol` | Equals, GetHashCode, ToString |
| `SslCertificateTrust` | CreateForX509Collection, CreateForX509Store |
| `SslClientAuthenticationOptions` |  |
| `SslClientHelloInfo` |  |
| `SslPolicyErrors` |  |
| `SslServerAuthenticationOptions` |  |
| `SslStreamCertificateContext` | Create |
| `SslStream` | AuthenticateAsClient, AuthenticateAsClientAsync, AuthenticateAsServer, AuthenticateAsServerAsync, BeginAuthenticateAsClient, BeginAuthenticateAsServer, BeginRead, BeginWrite, DisposeAsync, EndAuthenticateAsClient, EndAuthenticateAsServer, EndRead, EndWrite, Flush, FlushAsync, NegotiateClientCertificateAsync, Read, ReadAsync, ReadByte, Seek, SetLength, ShutdownAsync, Write, WriteAsync, WriteByte |
| `TlsCipherSuite` |  |

## System.Net.ServerSentEvents

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.net.serversentevents?view=net-10.0)

| Тип | Методы |
|---|---|
| `SseFormatter` | WriteAsync |
| `SseItem<T>` |  |
| `SseItemParser<T>` | BeginInvoke, EndInvoke |
| `SseParser<T>` | Enumerate, EnumerateAsync |
| `SseParser` | Create |

## System.Net.Sockets

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.net.sockets?view=net-10.0)

| Тип | Методы |
|---|---|
| `AddressFamily` |  |
| `IOControlCode` |  |
| `IPPacketInformation` | Equals, GetHashCode |
| `IPProtectionLevel` |  |
| `IPv6MulticastOption` |  |
| `LingerOption` | Equals, GetHashCode |
| `MulticastOption` |  |
| `NetworkStream` | BeginRead, BeginWrite, Close, EndRead, EndWrite, Flush, FlushAsync, Read, ReadAsync, ReadByte, Seek, SetLength, Write, WriteAsync, WriteByte |
| `ProtocolFamily` |  |
| `ProtocolType` |  |
| `SafeSocketHandle` |  |
| `SelectMode` |  |
| `SendPacketsElement` |  |
| `SocketAsyncEventArgs` | Dispose, SetBuffer |
| `SocketAsyncOperation` |  |
| `SocketError` |  |
| `SocketException` |  |
| `SocketFlags` |  |
| `SocketInformationOptions` |  |
| `SocketInformation` |  |
| `SocketOptionLevel` |  |
| `SocketOptionName` |  |
| `SocketReceiveFromResult` |  |
| `SocketReceiveMessageFromResult` |  |
| `SocketShutdown` |  |
| `SocketTaskExtensions` | AcceptAsync, ConnectAsync, ReceiveAsync, ReceiveFromAsync, ReceiveMessageFromAsync, SendAsync, SendToAsync |
| `SocketType` |  |
| `Socket` | Accept, AcceptAsync, BeginAccept, BeginConnect, BeginDisconnect, BeginReceive, BeginReceiveFrom, BeginReceiveMessageFrom, BeginSend, BeginSendFile, BeginSendTo, Bind, CancelConnectAsync, Close, Connect, ConnectAsync, Disconnect, DisconnectAsync, Dispose, DuplicateAndClose, EndAccept, EndConnect, EndDisconnect, EndReceive, EndReceiveFrom, EndReceiveMessageFrom, EndSend, EndSendFile, EndSendTo, GetRawSocketOption, GetSocketOption, IOControl, Listen, Poll, Receive, ReceiveAsync, ReceiveFrom, ReceiveFromAsync, ReceiveMessageFrom, ReceiveMessageFromAsync, Select, Send, SendAsync, SendFile, SendFileAsync, SendPacketsAsync, SendTo, SendToAsync, SetIPProtectionLevel, SetRawSocketOption, SetSocketOption, Shutdown |
| `TcpClient` | BeginConnect, Close, Connect, ConnectAsync, Dispose, EndConnect, GetStream |
| `TcpListener` | AcceptSocket, AcceptSocketAsync, AcceptTcpClient, AcceptTcpClientAsync, AllowNatTraversal, BeginAcceptSocket, BeginAcceptTcpClient, Create, Dispose, EndAcceptSocket, EndAcceptTcpClient, Pending, Start, Stop |
| `TransmitFileOptions` |  |
| `UdpClient` | AllowNatTraversal, BeginReceive, BeginSend, Close, Connect, Dispose, DropMulticastGroup, EndReceive, EndSend, JoinMulticastGroup, Receive, ReceiveAsync, Send, SendAsync |
| `UdpReceiveResult` | Equals, GetHashCode |
| `UnixDomainSocketEndPoint` | Create, Equals, GetHashCode, Serialize, ToString |

## System.Net.WebSockets

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.net.websockets?view=net-10.0)

| Тип | Методы |
|---|---|
| `ClientWebSocketOptions` | AddSubProtocol, SetBuffer, SetRequestHeader |
| `ClientWebSocket` | Abort, CloseAsync, CloseOutputAsync, ConnectAsync, Dispose, ReceiveAsync, SendAsync |
| `HttpListenerWebSocketContext` |  |
| `ValueWebSocketReceiveResult` |  |
| `WebSocketCloseStatus` |  |
| `WebSocketContext` |  |
| `WebSocketCreationOptions` |  |
| `WebSocketDeflateOptions` |  |
| `WebSocketError` |  |
| `WebSocketException` | GetObjectData |
| `WebSocketMessageFlags` |  |
| `WebSocketMessageType` |  |
| `WebSocketReceiveResult` |  |
| `WebSocketState` |  |
| `WebSocketStream` | BeginRead, BeginWrite, Create, CreateReadableMessageStream, CreateWritableMessageStream, DisposeAsync, EndRead, EndWrite, Flush, FlushAsync, Read, ReadAsync, Seek, SetLength, Write, WriteAsync |
| `WebSocket` | Abort, CloseAsync, CloseOutputAsync, CreateClientBuffer, CreateClientWebSocket, CreateFromStream, CreateServerBuffer, Dispose, IsApplicationTargeting45, ReceiveAsync, RegisterPrefixes, SendAsync |

## System.Numerics

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.numerics?view=net-10.0)

| Тип | Методы |
|---|---|
| `BigInteger` | Abs, Add, Clamp, Compare, CompareTo, CopySign, CreateChecked, CreateSaturating, CreateTruncating, DivRem, Divide, Equals, GetBitLength, GetByteCount, GetHashCode, GreatestCommonDivisor, IsEvenInteger, IsNegative, IsOddInteger, IsPositive, IsPow2, LeadingZeroCount, Log, Log10, Log2, Max, MaxMagnitude, Min, MinMagnitude, ModPow, Multiply, Negate, Parse, PopCount, Pow, Remainder, RotateLeft, RotateRight, Subtract, ToByteArray, ToString, TrailingZeroCount, TryFormat, TryParse, TryWriteBytes |
| `BitOperations` | Crc32C, IsPow2, LeadingZeroCount, Log2, PopCount, RotateLeft, RotateRight, RoundUpToPowerOf2, TrailingZeroCount |
| `Complex` | Abs, Acos, Add, Asin, Atan, Conjugate, Cos, Cosh, CreateChecked, CreateSaturating, CreateTruncating, Divide, Equals, Exp, FromPolarCoordinates, GetHashCode, IsComplexNumber, IsEvenInteger, IsFinite, IsImaginaryNumber, IsInfinity, IsInteger, IsNaN, IsNegative, IsNegativeInfinity, IsNormal, IsOddInteger, IsPositive, IsPositiveInfinity, IsRealNumber, IsSubnormal, Log, Log10, MaxMagnitude, MinMagnitude, Multiply, Negate, Parse, Pow, Reciprocal, Sin, Sinh, Sqrt, Subtract, Tan, Tanh, ToString, TryFormat, TryParse |
| `IAdditionOperators<TSelf, TOther, TResult>` |  |
| `IAdditiveIdentity<TSelf, TResult>` |  |
| `IBinaryFloatingPointIeee754<TSelf>` |  |
| `IBinaryInteger<TSelf>` | DivRem, GetByteCount, GetShortestBitLength, LeadingZeroCount, PopCount, ReadBigEndian, ReadLittleEndian, RotateLeft, RotateRight, TrailingZeroCount, TryReadBigEndian, TryReadLittleEndian, TryWriteBigEndian, TryWriteLittleEndian, WriteBigEndian, WriteLittleEndian |
| `IBinaryNumber<TSelf>` | IsPow2, Log2 |
| `IBitwiseOperators<TSelf, TOther, TResult>` |  |
| `IComparisonOperators<TSelf, TOther, TResult>` |  |
| `IDecrementOperators<TSelf>` |  |
| `IDivisionOperators<TSelf, TOther, TResult>` |  |
| `IEqualityOperators<TSelf, TOther, TResult>` |  |
| `IExponentialFunctions<TSelf>` | Exp, Exp10, Exp10M1, Exp2, Exp2M1, ExpM1 |
| `IFloatingPoint<TSelf>` | Ceiling, ConvertToInteger, ConvertToIntegerNative, Floor, GetExponentByteCount, GetExponentShortestBitLength, GetSignificandBitLength, GetSignificandByteCount, Round, Truncate, TryWriteExponentBigEndian, TryWriteExponentLittleEndian, TryWriteSignificandBigEndian, TryWriteSignificandLittleEndian, WriteExponentBigEndian, WriteExponentLittleEndian, WriteSignificandBigEndian, WriteSignificandLittleEndian |
| `IFloatingPointConstants<TSelf>` |  |
| `IFloatingPointIeee754<TSelf>` | Atan2, Atan2Pi, BitDecrement, BitIncrement, FusedMultiplyAdd, ILogB, Ieee754Remainder, Lerp, ReciprocalEstimate, ReciprocalSqrtEstimate, ScaleB |
| `IHyperbolicFunctions<TSelf>` | Acosh, Asinh, Atanh, Cosh, Sinh, Tanh |
| `IIncrementOperators<TSelf>` |  |
| `ILogarithmicFunctions<TSelf>` | Log, Log10, Log10P1, Log2, Log2P1, LogP1 |
| `IMinMaxValue<TSelf>` |  |
| `IModulusOperators<TSelf, TOther, TResult>` |  |
| `IMultiplicativeIdentity<TSelf, TResult>` |  |
| `IMultiplyOperators<TSelf, TOther, TResult>` |  |
| `INumber<TSelf>` | Clamp, ClampNative, CopySign, Max, MaxNative, MaxNumber, Min, MinNative, MinNumber, Sign |
| `INumberBase<TSelf>` | Abs, CreateChecked, CreateSaturating, CreateTruncating, IsCanonical, IsComplexNumber, IsEvenInteger, IsFinite, IsImaginaryNumber, IsInfinity, IsInteger, IsNaN, IsNegative, IsNegativeInfinity, IsNormal, IsOddInteger, IsPositive, IsPositiveInfinity, IsRealNumber, IsSubnormal, IsZero, MaxMagnitude, MaxMagnitudeNumber, MinMagnitude, MinMagnitudeNumber, MultiplyAddEstimate, Parse, TryParse |
| `IPowerFunctions<TSelf>` | Pow |
| `IRootFunctions<TSelf>` | Cbrt, Hypot, RootN, Sqrt |
| `IShiftOperators<TSelf, TOther, TResult>` |  |
| `ISignedNumber<TSelf>` |  |
| `ISubtractionOperators<TSelf, TOther, TResult>` |  |
| `ITrigonometricFunctions<TSelf>` | Acos, AcosPi, Asin, AsinPi, Atan, AtanPi, Cos, CosPi, DegreesToRadians, RadiansToDegrees, Sin, SinCos, SinCosPi, SinPi, Tan, TanPi |
| `IUnaryNegationOperators<TSelf, TResult>` |  |
| `IUnaryPlusOperators<TSelf, TResult>` |  |
| `IUnsignedNumber<TSelf>` |  |
| `Matrix3x2` | Add, Create, CreateRotation, CreateScale, CreateSkew, CreateTranslation, Equals, GetDeterminant, GetElement, GetHashCode, GetRow, Invert, Lerp, Multiply, Negate, Subtract, ToString, WithElement, WithRow |
| `Matrix4x4` | Add, Create, CreateBillboard, CreateBillboardLeftHanded, CreateConstrainedBillboard, CreateConstrainedBillboardLeftHanded, CreateFromAxisAngle, CreateFromQuaternion, CreateFromYawPitchRoll, CreateLookAt, CreateLookAtLeftHanded, CreateLookTo, CreateLookToLeftHanded, CreateOrthographic, CreateOrthographicLeftHanded, CreateOrthographicOffCenter, CreateOrthographicOffCenterLeftHanded, CreatePerspective, CreatePerspectiveFieldOfView, CreatePerspectiveFieldOfViewLeftHanded, CreatePerspectiveLeftHanded, CreatePerspectiveOffCenter, CreatePerspectiveOffCenterLeftHanded, CreateReflection, CreateRotationX, CreateRotationY, CreateRotationZ, CreateScale, CreateShadow, CreateTranslation, CreateViewport, CreateViewportLeftHanded, CreateWorld, Decompose, Equals, GetDeterminant, GetElement, GetHashCode, GetRow, Invert, Lerp, Multiply, Negate, Subtract, ToString, Transform, Transpose, WithElement, WithRow |
| `Plane` | Create, CreateFromVertices, Dot, DotCoordinate, DotNormal, Equals, GetHashCode, Normalize, ToString, Transform |
| `Quaternion` | Add, Concatenate, Conjugate, Create, CreateFromAxisAngle, CreateFromRotationMatrix, CreateFromYawPitchRoll, Divide, Dot, Equals, GetHashCode, Inverse, Length, LengthSquared, Lerp, Multiply, Negate, Normalize, Slerp, Subtract, ToString |
| `TotalOrderIeee754Comparer<T>` | Compare, Equals, GetHashCode |
| `Vector2` | Abs, Add, All, AllWhereAllBitsSet, AndNot, Any, AnyWhereAllBitsSet, BitwiseAnd, BitwiseOr, Clamp, ClampNative, ConditionalSelect, CopySign, CopyTo, Cos, Count, CountWhereAllBitsSet, Create, CreateScalar, CreateScalarUnsafe, Cross, DegreesToRadians, Distance, DistanceSquared, Divide, Dot, Equals, EqualsAll, EqualsAny, Exp, FusedMultiplyAdd, GetHashCode, GreaterThan, GreaterThanAll, GreaterThanAny, GreaterThanOrEqual, GreaterThanOrEqualAll, GreaterThanOrEqualAny, Hypot, IndexOf, IndexOfWhereAllBitsSet, IsEvenInteger, IsFinite, IsInfinity, IsInteger, IsNaN, IsNegative, IsNegativeInfinity, IsNormal, IsOddInteger, IsPositive, IsPositiveInfinity, IsSubnormal, IsZero, LastIndexOf, LastIndexOfWhereAllBitsSet, Length, LengthSquared, Lerp, LessThan, LessThanAll, LessThanAny, LessThanOrEqual, LessThanOrEqualAll, LessThanOrEqualAny, Load, LoadAligned, LoadAlignedNonTemporal, LoadUnsafe, Log, Log2, Max, MaxMagnitude, MaxMagnitudeNumber, MaxNative, MaxNumber, Min, MinMagnitude, MinMagnitudeNumber, MinNative, MinNumber, Multiply, MultiplyAddEstimate, Negate, None, NoneWhereAllBitsSet, Normalize, OnesComplement, RadiansToDegrees, Reflect, Round, Shuffle, Sin, SinCos, SquareRoot, Subtract, Sum, ToString, Transform, TransformNormal, Truncate, TryCopyTo, Xor |
| `Vector3` | Abs, Add, All, AllWhereAllBitsSet, AndNot, Any, AnyWhereAllBitsSet, BitwiseAnd, BitwiseOr, Clamp, ClampNative, ConditionalSelect, CopySign, CopyTo, Cos, Count, CountWhereAllBitsSet, Create, CreateScalar, CreateScalarUnsafe, Cross, DegreesToRadians, Distance, DistanceSquared, Divide, Dot, Equals, EqualsAll, EqualsAny, Exp, FusedMultiplyAdd, GetHashCode, GreaterThan, GreaterThanAll, GreaterThanAny, GreaterThanOrEqual, GreaterThanOrEqualAll, GreaterThanOrEqualAny, Hypot, IndexOf, IndexOfWhereAllBitsSet, IsEvenInteger, IsFinite, IsInfinity, IsInteger, IsNaN, IsNegative, IsNegativeInfinity, IsNormal, IsOddInteger, IsPositive, IsPositiveInfinity, IsSubnormal, IsZero, LastIndexOf, LastIndexOfWhereAllBitsSet, Length, LengthSquared, Lerp, LessThan, LessThanAll, LessThanAny, LessThanOrEqual, LessThanOrEqualAll, LessThanOrEqualAny, Load, LoadAligned, LoadAlignedNonTemporal, LoadUnsafe, Log, Log2, Max, MaxMagnitude, MaxMagnitudeNumber, MaxNative, MaxNumber, Min, MinMagnitude, MinMagnitudeNumber, MinNative, MinNumber, Multiply, MultiplyAddEstimate, Negate, None, NoneWhereAllBitsSet, Normalize, OnesComplement, RadiansToDegrees, Reflect, Round, Shuffle, Sin, SinCos, SquareRoot, Subtract, Sum, ToString, Transform, TransformNormal, Truncate, TryCopyTo, Xor |
| `Vector4` | Abs, Add, All, AllWhereAllBitsSet, AndNot, Any, AnyWhereAllBitsSet, BitwiseAnd, BitwiseOr, Clamp, ClampNative, ConditionalSelect, CopySign, CopyTo, Cos, Count, CountWhereAllBitsSet, Create, CreateScalar, CreateScalarUnsafe, Cross, DegreesToRadians, Distance, DistanceSquared, Divide, Dot, Equals, EqualsAll, EqualsAny, Exp, FusedMultiplyAdd, GetHashCode, GreaterThan, GreaterThanAll, GreaterThanAny, GreaterThanOrEqual, GreaterThanOrEqualAll, GreaterThanOrEqualAny, Hypot, IndexOf, IndexOfWhereAllBitsSet, IsEvenInteger, IsFinite, IsInfinity, IsInteger, IsNaN, IsNegative, IsNegativeInfinity, IsNormal, IsOddInteger, IsPositive, IsPositiveInfinity, IsSubnormal, IsZero, LastIndexOf, LastIndexOfWhereAllBitsSet, Length, LengthSquared, Lerp, LessThan, LessThanAll, LessThanAny, LessThanOrEqual, LessThanOrEqualAll, LessThanOrEqualAny, Load, LoadAligned, LoadAlignedNonTemporal, LoadUnsafe, Log, Log2, Max, MaxMagnitude, MaxMagnitudeNumber, MaxNative, MaxNumber, Min, MinMagnitude, MinMagnitudeNumber, MinNative, MinNumber, Multiply, MultiplyAddEstimate, Negate, None, NoneWhereAllBitsSet, Normalize, OnesComplement, RadiansToDegrees, Round, Shuffle, Sin, SinCos, SquareRoot, Subtract, Sum, ToString, Transform, Truncate, TryCopyTo, Xor |
| `Vector<T>` | CopyTo, Equals, GetHashCode, ToString, TryCopyTo |
| `Vector` | Abs, Add, AddSaturate, All, AllWhereAllBitsSet, AndNot, Any, AnyWhereAllBitsSet, As, AsPlane, AsQuaternion, AsVector2, AsVector3, AsVector3Unsafe, AsVector4, AsVector4Unsafe, AsVectorByte, AsVectorDouble, AsVectorInt16, AsVectorInt32, AsVectorInt64, AsVectorNInt, AsVectorNUInt, AsVectorSByte, AsVectorSingle, AsVectorUInt16, AsVectorUInt32, AsVectorUInt64, BitwiseAnd, BitwiseOr, Ceiling, Clamp, ClampNative, ConditionalSelect, ConvertToDouble, ConvertToInt32, ConvertToInt32Native, ConvertToInt64, ConvertToInt64Native, ConvertToSingle, ConvertToUInt32, ConvertToUInt32Native, ConvertToUInt64, ConvertToUInt64Native, CopySign, Cos, Count, CountWhereAllBitsSet, Create, CreateScalar, CreateScalarUnsafe, CreateSequence, DegreesToRadians, Divide, Dot, Equals, EqualsAll, EqualsAny, Exp, ExtractMostSignificantBits, Floor, FusedMultiplyAdd, GetElement, GreaterThan, GreaterThanAll, GreaterThanAny, GreaterThanOrEqual, GreaterThanOrEqualAll, GreaterThanOrEqualAny, Hypot, IndexOf, IndexOfWhereAllBitsSet, IsEvenInteger, IsFinite, IsInfinity, IsInteger, IsNaN, IsNegative, IsNegativeInfinity, IsNormal, IsOddInteger, IsPositive, IsPositiveInfinity, IsSubnormal, IsZero, LastIndexOf, LastIndexOfWhereAllBitsSet, Lerp, LessThan, LessThanAll, LessThanAny, LessThanOrEqual, LessThanOrEqualAll, LessThanOrEqualAny, Load, LoadAligned, LoadAlignedNonTemporal, LoadUnsafe, Log, Log2, Max, MaxMagnitude, MaxMagnitudeNumber, MaxNative, MaxNumber, Min, MinMagnitude, MinMagnitudeNumber, MinNative, MinNumber, Multiply, MultiplyAddEstimate, Narrow, NarrowWithSaturation, Negate, None, NoneWhereAllBitsSet, OnesComplement, RadiansToDegrees, Round, ShiftLeft, ShiftRightArithmetic, ShiftRightLogical, Sin, SinCos, SquareRoot, Store, StoreAligned, StoreAlignedNonTemporal, StoreUnsafe, Subtract, SubtractSaturate, Sum, ToScalar, Truncate, Widen, WidenLower, WidenUpper, WithElement, Xor |

## System.Reflection

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.reflection?view=net-10.0)

| Тип | Методы |
|---|---|
| `AmbiguousMatchException` |  |
| `AssemblyAlgorithmIdAttribute` |  |
| `AssemblyCompanyAttribute` |  |
| `AssemblyConfigurationAttribute` |  |
| `AssemblyContentType` |  |
| `AssemblyCopyrightAttribute` |  |
| `AssemblyCultureAttribute` |  |
| `AssemblyDefaultAliasAttribute` |  |
| `AssemblyDelaySignAttribute` |  |
| `AssemblyDescriptionAttribute` |  |
| `AssemblyExtensions` | GetExportedTypes, GetModules, GetTypes |
| `AssemblyFileVersionAttribute` |  |
| `AssemblyFlagsAttribute` |  |
| `AssemblyFlags` |  |
| `AssemblyHashAlgorithm` |  |
| `AssemblyInformationalVersionAttribute` |  |
| `AssemblyKeyFileAttribute` |  |
| `AssemblyKeyNameAttribute` |  |
| `AssemblyMetadataAttribute` |  |
| `AssemblyNameFlags` |  |
| `AssemblyNameProxy` | GetAssemblyName |
| `AssemblyName` | Clone, GetAssemblyName, GetObjectData, GetPublicKey, GetPublicKeyToken, OnDeserialization, ReferenceMatchesDefinition, SetPublicKey, SetPublicKeyToken, ToString |
| `AssemblyProductAttribute` |  |
| `AssemblySignatureKeyAttribute` |  |
| `AssemblyTitleAttribute` |  |
| `AssemblyTrademarkAttribute` |  |
| `AssemblyVersionAttribute` |  |
| `Assembly` | CreateInstance, CreateQualifiedName, Equals, GetAssembly, GetCallingAssembly, GetCustomAttributes, GetCustomAttributesData, GetEntryAssembly, GetExecutingAssembly, GetExportedTypes, GetFile, GetFiles, GetForwardedTypes, GetHashCode, GetLoadedModules, GetManifestResourceInfo, GetManifestResourceNames, GetManifestResourceStream, GetModule, GetModules, GetName, GetObjectData, GetReferencedAssemblies, GetSatelliteAssembly, GetType, GetTypes, IsDefined, Load, LoadFile, LoadFrom, LoadModule, LoadWithPartialName, ReflectionOnlyLoad, ReflectionOnlyLoadFrom, SetEntryAssembly, ToString, UnsafeLoadFrom |
| `Binder` | BindToField, BindToMethod, ChangeType, ReorderArgumentArray, SelectMethod, SelectProperty |
| `BindingFlags` |  |
| `CallingConventions` |  |
| `ConstructorInfo` | Equals, GetHashCode, Invoke |
| `ConstructorInvoker` | Create, Invoke |
| `CustomAttributeData` | Equals, GetCustomAttributes, GetHashCode, ToString |
| `CustomAttributeExtensions` | GetCustomAttribute, GetCustomAttributes, IsDefined |
| `CustomAttributeFormatException` |  |
| `CustomAttributeNamedArgument` | Equals, GetHashCode, ToString |
| `CustomAttributeTypedArgument` | Equals, GetHashCode, ToString |
| `DeclarativeSecurityAction` |  |
| `DefaultMemberAttribute` |  |
| `DispatchProxy` | Create |
| `EventAttributes` |  |
| `EventInfoExtensions` | GetAddMethod, GetRaiseMethod, GetRemoveMethod |
| `EventInfo` | AddEventHandler, Equals, GetAddMethod, GetHashCode, GetOtherMethods, GetRaiseMethod, GetRemoveMethod, RemoveEventHandler |
| `ExceptionHandlingClauseOptions` |  |
| `ExceptionHandlingClause` | ToString |
| `FieldAttributes` |  |
| `FieldInfo` | Equals, GetFieldFromHandle, GetHashCode, GetModifiedFieldType, GetOptionalCustomModifiers, GetRawConstantValue, GetRequiredCustomModifiers, GetValue, GetValueDirect, SetValue, SetValueDirect |
| `GenericParameterAttributes` |  |
| `ICustomAttributeProvider` | GetCustomAttributes, IsDefined |
| `ICustomTypeProvider` | GetCustomType |
| `IReflect` | GetField, GetFields, GetMember, GetMembers, GetMethod, GetMethods, GetProperties, GetProperty, InvokeMember |
| `IReflectableType` | GetTypeInfo |
| `ImageFileMachine` |  |
| `InterfaceMapping` |  |
| `IntrospectionExtensions` | GetTypeInfo |
| `InvalidFilterCriteriaException` |  |
| `LocalVariableInfo` | ToString |
| `ManifestResourceAttributes` |  |
| `ManifestResourceInfo` |  |
| `MemberFilter` | BeginInvoke, EndInvoke |
| `MemberInfoExtensions` | GetMetadataToken, HasMetadataToken |
| `MemberInfo` | Equals, GetCustomAttributes, GetCustomAttributesData, GetHashCode, HasSameMetadataDefinitionAs, IsDefined |
| `MemberTypes` |  |
| `MethodAttributes` |  |
| `MethodBase` | Equals, GetCurrentMethod, GetGenericArguments, GetHashCode, GetMethodBody, GetMethodFromHandle, GetMethodImplementationFlags, GetParameters, Invoke |
| `MethodBody` | GetILAsByteArray |
| `MethodImplAttributes` |  |
| `MethodImportAttributes` |  |
| `MethodInfoExtensions` | GetBaseDefinition |
| `MethodInfo` | CreateDelegate, Equals, GetBaseDefinition, GetGenericArguments, GetGenericMethodDefinition, GetHashCode, MakeGenericMethod |
| `MethodInvoker` | Create, Invoke |
| `MethodSemanticsAttributes` |  |
| `Missing` |  |
| `ModuleExtensions` | GetModuleVersionId, HasModuleVersionId |
| `ModuleResolveEventHandler` | BeginInvoke, EndInvoke |
| `Module` | Equals, FindTypes, GetCustomAttributes, GetCustomAttributesData, GetField, GetFields, GetHashCode, GetMethod, GetMethods, GetObjectData, GetPEKind, GetType, GetTypes, IsDefined, IsResource, ResolveField, ResolveMember, ResolveMethod, ResolveSignature, ResolveString, ResolveType, ToString |
| `NullabilityInfoContext` | Create |
| `NullabilityInfo` |  |
| `NullabilityState` |  |
| `ObfuscateAssemblyAttribute` |  |
| `ObfuscationAttribute` |  |
| `ParameterAttributes` |  |
| `ParameterInfo` | GetCustomAttributes, GetCustomAttributesData, GetModifiedParameterType, GetOptionalCustomModifiers, GetRealObject, GetRequiredCustomModifiers, IsDefined, ToString |
| `ParameterModifier` |  |
| `Pointer` | Box, Equals, GetHashCode, Unbox |
| `PortableExecutableKinds` |  |
| `ProcessorArchitecture` |  |
| `PropertyAttributes` |  |
| `PropertyInfoExtensions` | GetAccessors, GetGetMethod, GetSetMethod |
| `PropertyInfo` | Equals, GetAccessors, GetConstantValue, GetGetMethod, GetHashCode, GetIndexParameters, GetModifiedPropertyType, GetOptionalCustomModifiers, GetRawConstantValue, GetRequiredCustomModifiers, GetSetMethod, GetValue, SetValue |
| `ReflectionContext` | GetTypeForObject, MapAssembly, MapType |
| `ReflectionTypeLoadException` | GetObjectData, ToString |
| `ResourceAttributes` |  |
| `ResourceLocation` |  |
| `RuntimeReflectionExtensions` | GetMethodInfo, GetRuntimeBaseDefinition, GetRuntimeEvent, GetRuntimeEvents, GetRuntimeField, GetRuntimeFields, GetRuntimeInterfaceMap, GetRuntimeMethod, GetRuntimeMethods, GetRuntimeProperties, GetRuntimeProperty |
| `StrongNameKeyPair` |  |
| `TargetException` |  |
| `TargetInvocationException` |  |
| `TargetParameterCountException` |  |
| `TypeAttributes` |  |
| `TypeDelegator` | GetConstructors, GetCustomAttributes, GetElementType, GetEvent, GetEvents, GetField, GetFields, GetFunctionPointerCallingConventions, GetFunctionPointerParameterTypes, GetFunctionPointerReturnType, GetInterface, GetInterfaceMap, GetInterfaces, GetMember, GetMemberWithSameMetadataDefinitionAs, GetMembers, GetMethods, GetNestedType, GetNestedTypes, GetProperties, InvokeMember, IsAssignableFrom, IsDefined |
| `TypeExtensions` | GetConstructor, GetConstructors, GetDefaultMembers, GetEvent, GetEvents, GetField, GetFields, GetGenericArguments, GetInterfaces, GetMember, GetMembers, GetMethod, GetMethods, GetNestedType, GetNestedTypes, GetProperties, GetProperty, IsAssignableFrom, IsInstanceOfType |
| `TypeFilter` | BeginInvoke, EndInvoke |
| `TypeInfo` | AsType, GetDeclaredEvent, GetDeclaredField, GetDeclaredMethod, GetDeclaredMethods, GetDeclaredNestedType, GetDeclaredProperty, IsAssignableFrom |

## System.Reflection.Emit

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.reflection.emit?view=net-10.0)

| Тип | Методы |
|---|---|
| `AssemblyBuilderAccess` |  |
| `AssemblyBuilder` | DefineDynamicAssembly, DefineDynamicModule, Equals, GetCustomAttributes, GetCustomAttributesData, GetDynamicModule, GetExportedTypes, GetFile, GetFiles, GetHashCode, GetLoadedModules, GetManifestResourceInfo, GetManifestResourceNames, GetManifestResourceStream, GetModule, GetModules, GetName, GetReferencedAssemblies, GetSatelliteAssembly, GetType, IsDefined, SetCustomAttribute |
| `ConstructorBuilder` | DefineParameter, GetCustomAttributes, GetILGenerator, GetMethodImplementationFlags, GetParameters, Invoke, IsDefined, SetCustomAttribute, SetImplementationFlags, ToString |
| `CustomAttributeBuilder` |  |
| `DynamicILInfo` | GetTokenFor, SetCode, SetExceptions, SetLocalSignature |
| `DynamicMethod` | CreateDelegate, DefineParameter, GetBaseDefinition, GetCustomAttributes, GetDynamicILInfo, GetILGenerator, GetMethodImplementationFlags, GetParameters, Invoke, IsDefined, ToString |
| `EnumBuilder` | CreateType, CreateTypeInfo, DefineLiteral, GetConstructors, GetCustomAttributes, GetElementType, GetEnumUnderlyingType, GetEvent, GetEvents, GetField, GetFields, GetInterface, GetInterfaceMap, GetInterfaces, GetMember, GetMembers, GetMethods, GetNestedType, GetNestedTypes, GetProperties, InvokeMember, IsAssignableFrom, IsDefined, MakeArrayType, MakeByRefType, MakePointerType, SetCustomAttribute |
| `EventBuilder` | AddOtherMethod, SetAddOnMethod, SetCustomAttribute, SetRaiseMethod, SetRemoveOnMethod |
| `FieldBuilder` | GetCustomAttributes, GetValue, IsDefined, SetConstant, SetCustomAttribute, SetOffset, SetValue |
| `FlowControl` |  |
| `GenericTypeParameterBuilder` | Equals, GetConstructors, GetCustomAttributes, GetElementType, GetEvent, GetEvents, GetField, GetFields, GetGenericArguments, GetGenericTypeDefinition, GetHashCode, GetInterface, GetInterfaceMap, GetInterfaces, GetMember, GetMembers, GetMethods, GetNestedType, GetNestedTypes, GetProperties, InvokeMember, IsAssignableFrom, IsDefined, IsSubclassOf, MakeArrayType, MakeByRefType, MakeGenericType, MakePointerType, SetBaseTypeConstraint, SetCustomAttribute, SetGenericParameterAttributes, SetInterfaceConstraints, ToString |
| `ILGenerator` | BeginCatchBlock, BeginExceptFilterBlock, BeginExceptionBlock, BeginFaultBlock, BeginFinallyBlock, BeginScope, DeclareLocal, DefineLabel, Emit, EmitCall, EmitCalli, EmitWriteLine, EndExceptionBlock, EndScope, MarkLabel, MarkSequencePoint, ThrowException, UsingNamespace |
| `Label` | Equals, GetHashCode |
| `LocalBuilder` | SetLocalSymInfo |
| `MethodBuilder` | DefineGenericParameters, DefineParameter, Equals, GetBaseDefinition, GetCustomAttributes, GetGenericArguments, GetGenericMethodDefinition, GetHashCode, GetILGenerator, GetMethodImplementationFlags, GetParameters, Invoke, IsDefined, MakeGenericMethod, SetCustomAttribute, SetImplementationFlags, SetParameters, SetReturnType, SetSignature, ToString |
| `ModuleBuilder` | CreateGlobalFunctions, DefineDocument, DefineEnum, DefineGlobalMethod, DefineInitializedData, DefinePInvokeMethod, DefineType, DefineUninitializedData, Equals, GetArrayMethod, GetCustomAttributes, GetCustomAttributesData, GetField, GetFieldMetadataToken, GetFields, GetHashCode, GetMethodMetadataToken, GetMethods, GetPEKind, GetSignatureMetadataToken, GetStringMetadataToken, GetType, GetTypeMetadataToken, GetTypes, IsDefined, IsResource, ResolveField, ResolveMember, ResolveMethod, ResolveSignature, ResolveString, ResolveType, SetCustomAttribute |
| `OpCodeType` |  |
| `OpCode` | Equals, GetHashCode, ToString |
| `OpCodes` | TakesSingleByteArgument |
| `OperandType` |  |
| `PackingSize` |  |
| `ParameterBuilder` | SetConstant, SetCustomAttribute |
| `PersistedAssemblyBuilder` | GenerateMetadata, GetName, Save |
| `PropertyBuilder` | AddOtherMethod, GetAccessors, GetCustomAttributes, GetGetMethod, GetIndexParameters, GetSetMethod, GetValue, IsDefined, SetConstant, SetCustomAttribute, SetGetMethod, SetSetMethod, SetValue |
| `SignatureHelper` | AddArgument, AddArguments, AddSentinel, Equals, GetFieldSigHelper, GetHashCode, GetLocalVarSigHelper, GetMethodSigHelper, GetPropertySigHelper, GetSignature, ToString |
| `StackBehaviour` |  |
| `TypeBuilder` | AddInterfaceImplementation, CreateType, CreateTypeInfo, DefineConstructor, DefineDefaultConstructor, DefineEvent, DefineField, DefineGenericParameters, DefineInitializedData, DefineMethod, DefineMethodOverride, DefineNestedType, DefinePInvokeMethod, DefineProperty, DefineTypeInitializer, DefineUninitializedData, GetConstructor, GetConstructors, GetCustomAttributes, GetElementType, GetEvent, GetEvents, GetField, GetFields, GetGenericArguments, GetGenericTypeDefinition, GetInterface, GetInterfaceMap, GetInterfaces, GetMember, GetMembers, GetMethod, GetMethods, GetNestedType, GetNestedTypes, GetProperties, InvokeMember, IsAssignableFrom, IsCreated, IsDefined, IsSubclassOf, MakeArrayType, MakeByRefType, MakeGenericType, MakePointerType, SetCustomAttribute, SetParent, ToString |

## System.Reflection.Metadata

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.reflection.metadata?view=net-10.0)

| Тип | Методы |
|---|---|
| `ArrayShape` |  |
| `AssemblyDefinitionHandle` | Equals, GetHashCode |
| `AssemblyDefinition` | GetAssemblyName, GetAssemblyNameInfo, GetCustomAttributes, GetDeclarativeSecurityAttributes |
| `AssemblyExtensions` | TryGetRawMetadata |
| `AssemblyFileHandleCollection.Enumerator` | MoveNext |
| `AssemblyFileHandleCollection` | GetEnumerator |
| `AssemblyFileHandle` | Equals, GetHashCode |
| `AssemblyFile` | GetCustomAttributes |
| `AssemblyNameInfo` | Parse, ToAssemblyName, TryParse |
| `AssemblyReferenceHandleCollection.Enumerator` | MoveNext |
| `AssemblyReferenceHandleCollection` | GetEnumerator |
| `AssemblyReferenceHandle` | Equals, GetHashCode |
| `AssemblyReference` | GetAssemblyName, GetAssemblyNameInfo, GetCustomAttributes |
| `BlobBuilder.Blobs` | GetEnumerator, MoveNext, Reset |
| `BlobBuilder` | Align, Clear, ContentEquals, GetBlobs, LinkPrefix, LinkSuffix, PadTo, ReserveBytes, ToArray, ToImmutableArray, TryWriteBytes, WriteBoolean, WriteByte, WriteBytes, WriteCompressedInteger, WriteCompressedSignedInteger, WriteConstant, WriteContentTo, WriteDateTime, WriteDecimal, WriteDouble, WriteGuid, WriteInt16, WriteInt16BE, WriteInt32, WriteInt32BE, WriteInt64, WriteReference, WriteSByte, WriteSerializedString, WriteSingle, WriteUInt16, WriteUInt16BE, WriteUInt32, WriteUInt32BE, WriteUInt64, WriteUTF16, WriteUTF8, WriteUserString |
| `BlobContentId` | Equals, FromHash, GetHashCode, GetTimeBasedProvider |
| `BlobHandle` | Equals, GetHashCode |
| `BlobReader` | Align, IndexOf, ReadBlobHandle, ReadBoolean, ReadByte, ReadBytes, ReadChar, ReadCompressedInteger, ReadCompressedSignedInteger, ReadConstant, ReadDateTime, ReadDecimal, ReadDouble, ReadGuid, ReadInt16, ReadInt32, ReadInt64, ReadSByte, ReadSerializationTypeCode, ReadSerializedString, ReadSignatureHeader, ReadSignatureTypeCode, ReadSingle, ReadTypeHandle, ReadUInt16, ReadUInt32, ReadUInt64, ReadUTF16, ReadUTF8, Reset, TryReadCompressedInteger, TryReadCompressedSignedInteger |
| `BlobWriter` | Align, Clear, ContentEquals, PadTo, ToArray, ToImmutableArray, WriteBoolean, WriteByte, WriteBytes, WriteCompressedInteger, WriteCompressedSignedInteger, WriteConstant, WriteDateTime, WriteDecimal, WriteDouble, WriteGuid, WriteInt16, WriteInt16BE, WriteInt32, WriteInt32BE, WriteInt64, WriteReference, WriteSByte, WriteSerializedString, WriteSingle, WriteUInt16, WriteUInt16BE, WriteUInt32, WriteUInt32BE, WriteUInt64, WriteUTF16, WriteUTF8, WriteUserString |
| `Blob` | GetBytes |
| `ConstantHandle` | Equals, GetHashCode |
| `ConstantTypeCode` |  |
| `Constant` |  |
| `CustomAttributeHandleCollection.Enumerator` | MoveNext |
| `CustomAttributeHandleCollection` | GetEnumerator |
| `CustomAttributeHandle` | Equals, GetHashCode |
| `CustomAttributeNamedArgument<TType>` |  |
| `CustomAttributeNamedArgumentKind` |  |
| `CustomAttributeTypedArgument<TType>` |  |
| `CustomAttributeValue<TType>` |  |
| `CustomAttribute` | DecodeValue |
| `CustomDebugInformationHandleCollection.Enumerator` | MoveNext |
| `CustomDebugInformationHandleCollection` | GetEnumerator |
| `CustomDebugInformationHandle` | Equals, GetHashCode |
| `CustomDebugInformation` |  |
| `DebugMetadataHeader` |  |
| `DeclarativeSecurityAttributeHandleCollection.Enumerator` | MoveNext |
| `DeclarativeSecurityAttributeHandleCollection` | GetEnumerator |
| `DeclarativeSecurityAttributeHandle` | Equals, GetHashCode |
| `DeclarativeSecurityAttribute` |  |
| `DocumentHandleCollection.Enumerator` | MoveNext |
| `DocumentHandleCollection` | GetEnumerator |
| `DocumentHandle` | Equals, GetHashCode |
| `DocumentNameBlobHandle` | Equals, GetHashCode |
| `Document` |  |
| `EntityHandle` | Equals, GetHashCode |
| `EventAccessors` |  |
| `EventDefinitionHandleCollection.Enumerator` | MoveNext |
| `EventDefinitionHandleCollection` | GetEnumerator |
| `EventDefinitionHandle` | Equals, GetHashCode |
| `EventDefinition` | GetAccessors, GetCustomAttributes, GetDeclaringType |
| `ExceptionRegionKind` |  |
| `ExceptionRegion` |  |
| `ExportedTypeHandleCollection.Enumerator` | MoveNext |
| `ExportedTypeHandleCollection` | GetEnumerator |
| `ExportedTypeHandle` | Equals, GetHashCode |
| `ExportedType` | GetCustomAttributes |
| `FieldDefinitionHandleCollection.Enumerator` | MoveNext |
| `FieldDefinitionHandleCollection` | GetEnumerator |
| `FieldDefinitionHandle` | Equals, GetHashCode |
| `FieldDefinition` | DecodeSignature, GetCustomAttributes, GetDeclaringType, GetDefaultValue, GetMarshallingDescriptor, GetOffset, GetRelativeVirtualAddress |
| `GenericParameterConstraintHandleCollection.Enumerator` | MoveNext |
| `GenericParameterConstraintHandleCollection` | GetEnumerator |
| `GenericParameterConstraintHandle` | Equals, GetHashCode |
| `GenericParameterConstraint` | GetCustomAttributes |
| `GenericParameterHandleCollection.Enumerator` | MoveNext |
| `GenericParameterHandleCollection` | GetEnumerator |
| `GenericParameterHandle` | Equals, GetHashCode |
| `GenericParameter` | GetConstraints, GetCustomAttributes |
| `GuidHandle` | Equals, GetHashCode |
| `HandleComparer` | Compare, Equals, GetHashCode |
| `HandleKind` |  |
| `Handle` | Equals, GetHashCode |
| `IConstructedTypeProvider<TType>` | GetArrayType, GetByReferenceType, GetGenericInstantiation, GetPointerType |
| `ICustomAttributeTypeProvider<TType>` | GetSystemType, GetTypeFromSerializedName, GetUnderlyingEnumType, IsSystemType |
| `ILOpCodeExtensions` | GetBranchOperandSize, GetLongBranch, GetShortBranch, IsBranch |
| `ILOpCode` |  |
| `ISZArrayTypeProvider<TType>` | GetSZArrayType |
| `ISignatureTypeProvider<TType, TGenericContext>` | GetFunctionPointerType, GetGenericMethodParameter, GetGenericTypeParameter, GetModifiedType, GetPinnedType, GetTypeFromSpecification |
| `ISimpleTypeProvider<TType>` | GetPrimitiveType, GetTypeFromDefinition, GetTypeFromReference |
| `ImageFormatLimitationException` |  |
| `ImportDefinitionCollection.Enumerator` | MoveNext, Reset |
| `ImportDefinitionCollection` | GetEnumerator |
| `ImportDefinitionKind` |  |
| `ImportDefinition` |  |
| `ImportScopeCollection.Enumerator` | MoveNext |
| `ImportScopeCollection` | GetEnumerator |
| `ImportScopeHandle` | Equals, GetHashCode |
| `ImportScope` | GetImports |
| `InterfaceImplementationHandleCollection.Enumerator` | MoveNext |
| `InterfaceImplementationHandleCollection` | GetEnumerator |
| `InterfaceImplementationHandle` | Equals, GetHashCode |
| `InterfaceImplementation` | GetCustomAttributes |
| `LocalConstantHandleCollection.Enumerator` | MoveNext |
| `LocalConstantHandleCollection` | GetEnumerator |
| `LocalConstantHandle` | Equals, GetHashCode |
| `LocalConstant` |  |
| `LocalScopeHandleCollection.ChildrenEnumerator` | MoveNext |
| `LocalScopeHandleCollection.Enumerator` | MoveNext |
| `LocalScopeHandleCollection` | GetEnumerator |
| `LocalScopeHandle` | Equals, GetHashCode |
| `LocalScope` | GetChildren, GetLocalConstants, GetLocalVariables |
| `LocalVariableAttributes` |  |
| `LocalVariableHandleCollection.Enumerator` | MoveNext |
| `LocalVariableHandleCollection` | GetEnumerator |
| `LocalVariableHandle` | Equals, GetHashCode |
| `LocalVariable` |  |
| `ManifestResourceHandleCollection.Enumerator` | MoveNext |
| `ManifestResourceHandleCollection` | GetEnumerator |
| `ManifestResourceHandle` | Equals, GetHashCode |
| `ManifestResource` | GetCustomAttributes |
| `MemberReferenceHandleCollection.Enumerator` | MoveNext |
| `MemberReferenceHandleCollection` | GetEnumerator |
| `MemberReferenceHandle` | Equals, GetHashCode |
| `MemberReferenceKind` |  |
| `MemberReference` | DecodeFieldSignature, DecodeMethodSignature, GetCustomAttributes, GetKind |
| `MetadataKind` |  |
| `MetadataReaderOptions` |  |
| `MetadataReaderProvider` | Dispose, FromMetadataImage, FromMetadataStream, FromPortablePdbImage, FromPortablePdbStream, GetMetadataReader |
| `MetadataReader` | GetAssemblyDefinition, GetAssemblyFile, GetAssemblyName, GetAssemblyReference, GetBlobBytes, GetBlobContent, GetBlobReader, GetConstant, GetCustomAttribute, GetCustomAttributes, GetCustomDebugInformation, GetDeclarativeSecurityAttribute, GetDocument, GetEventDefinition, GetExportedType, GetFieldDefinition, GetGenericParameter, GetGenericParameterConstraint, GetGuid, GetImportScope, GetInterfaceImplementation, GetLocalConstant, GetLocalScope, GetLocalScopes, GetLocalVariable, GetManifestResource, GetMemberReference, GetMethodDebugInformation, GetMethodDefinition, GetMethodImplementation, GetMethodSpecification, GetModuleDefinition, GetModuleReference, GetNamespaceDefinition, GetNamespaceDefinitionRoot, GetParameter, GetPropertyDefinition, GetStandaloneSignature, GetString, GetTypeDefinition, GetTypeReference, GetTypeSpecification, GetUserString |
| `MetadataStreamOptions` |  |
| `MetadataStringComparer` | Equals, StartsWith |
| `MetadataStringDecoder` | GetString |
| `MetadataUpdateHandlerAttribute` |  |
| `MetadataUpdater` | ApplyUpdate |
| `MethodBodyBlock` | Create, GetILBytes, GetILContent, GetILReader |
| `MethodDebugInformationHandleCollection.Enumerator` | MoveNext |
| `MethodDebugInformationHandleCollection` | GetEnumerator |
| `MethodDebugInformationHandle` | Equals, GetHashCode, ToDefinitionHandle |
| `MethodDebugInformation` | GetSequencePoints, GetStateMachineKickoffMethod |
| `MethodDefinitionHandleCollection.Enumerator` | MoveNext |
| `MethodDefinitionHandleCollection` | GetEnumerator |
| `MethodDefinitionHandle` | Equals, GetHashCode, ToDebugInformationHandle |
| `MethodDefinition` | DecodeSignature, GetCustomAttributes, GetDeclarativeSecurityAttributes, GetDeclaringType, GetGenericParameters, GetImport, GetParameters |
| `MethodImplementationHandleCollection.Enumerator` | MoveNext |
| `MethodImplementationHandleCollection` | GetEnumerator |
| `MethodImplementationHandle` | Equals, GetHashCode |
| `MethodImplementation` | GetCustomAttributes |
| `MethodImport` |  |
| `MethodSignature<TType>` |  |
| `MethodSpecificationHandle` | Equals, GetHashCode |
| `MethodSpecification` | DecodeSignature, GetCustomAttributes |
| `ModuleDefinitionHandle` | Equals, GetHashCode |
| `ModuleDefinition` | GetCustomAttributes |
| `ModuleReferenceHandle` | Equals, GetHashCode |
| `ModuleReference` | GetCustomAttributes |
| `NamespaceDefinitionHandle` | Equals, GetHashCode |
| `NamespaceDefinition` |  |
| `PEReaderExtensions` | GetMetadataReader, GetMethodBody |
| `ParameterHandleCollection.Enumerator` | MoveNext |
| `ParameterHandleCollection` | GetEnumerator |
| `ParameterHandle` | Equals, GetHashCode |
| `Parameter` | GetCustomAttributes, GetDefaultValue, GetMarshallingDescriptor |
| `PrimitiveSerializationTypeCode` |  |
| `PrimitiveTypeCode` |  |
| `PropertyAccessors` |  |
| `PropertyDefinitionHandleCollection.Enumerator` | MoveNext |
| `PropertyDefinitionHandleCollection` | GetEnumerator |
| `PropertyDefinitionHandle` | Equals, GetHashCode |
| `PropertyDefinition` | DecodeSignature, GetAccessors, GetCustomAttributes, GetDeclaringType, GetDefaultValue |
| `ReservedBlob<THandle>` | CreateWriter |
| `SequencePointCollection.Enumerator` | MoveNext, Reset |
| `SequencePointCollection` | GetEnumerator |
| `SequencePoint` | Equals, GetHashCode |
| `SerializationTypeCode` |  |
| `SignatureAttributes` |  |
| `SignatureCallingConvention` |  |
| `SignatureHeader` | Equals, GetHashCode, ToString |
| `SignatureKind` |  |
| `SignatureTypeCode` |  |
| `SignatureTypeKind` |  |
| `StandaloneSignatureHandle` | Equals, GetHashCode |
| `StandaloneSignatureKind` |  |
| `StandaloneSignature` | DecodeLocalSignature, DecodeMethodSignature, GetCustomAttributes, GetKind |
| `StringHandle` | Equals, GetHashCode |
| `TypeDefinitionHandleCollection.Enumerator` | MoveNext |
| `TypeDefinitionHandleCollection` | GetEnumerator |
| `TypeDefinitionHandle` | Equals, GetHashCode |
| `TypeDefinition` | GetCustomAttributes, GetDeclarativeSecurityAttributes, GetDeclaringType, GetEvents, GetFields, GetGenericParameters, GetInterfaceImplementations, GetLayout, GetMethodImplementations, GetMethods, GetNestedTypes, GetProperties |
| `TypeLayout` |  |
| `TypeNameParseOptions` |  |
| `TypeName` | GetArrayRank, GetElementType, GetGenericArguments, GetGenericTypeDefinition, GetNodeCount, MakeArrayTypeName, MakeByRefTypeName, MakeGenericTypeName, MakePointerTypeName, MakeSZArrayTypeName, Parse, TryParse, Unescape, WithAssemblyName |
| `TypeReferenceHandleCollection.Enumerator` | MoveNext |
| `TypeReferenceHandleCollection` | GetEnumerator |
| `TypeReferenceHandle` | Equals, GetHashCode |
| `TypeReference` |  |
| `TypeSpecificationHandle` | Equals, GetHashCode |
| `TypeSpecification` | DecodeSignature, GetCustomAttributes |
| `UserStringHandle` | Equals, GetHashCode |

## System.Reflection.Metadata.Ecma335

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.reflection.metadata.ecma335?view=net-10.0)

| Тип | Методы |
|---|---|
| `ArrayShapeEncoder` | Shape |
| `BlobEncoder` | CustomAttributeSignature, Field, FieldSignature, LocalVariableSignature, MethodSignature, MethodSpecificationSignature, PermissionSetArguments, PermissionSetBlob, PropertySignature, TypeSpecificationSignature |
| `CodedIndex` | CustomAttributeType, HasConstant, HasCustomAttribute, HasCustomDebugInformation, HasDeclSecurity, HasFieldMarshal, HasSemantics, Implementation, MemberForwarded, MemberRefParent, MethodDefOrRef, ResolutionScope, TypeDefOrRef, TypeDefOrRefOrSpec, TypeOrMethodDef |
| `ControlFlowBuilder` | AddCatchRegion, AddFaultRegion, AddFilterRegion, AddFinallyRegion, Clear |
| `CustomAttributeArrayTypeEncoder` | ElementType, ObjectArray |
| `CustomAttributeElementTypeEncoder` | Boolean, Byte, Char, Double, Enum, Int16, Int32, Int64, PrimitiveType, SByte, Single, String, SystemType, UInt16, UInt32, UInt64 |
| `CustomAttributeNamedArgumentsEncoder` | Count |
| `CustomModifiersEncoder` | AddModifier |
| `EditAndContinueLogEntry` | Equals, GetHashCode |
| `EditAndContinueOperation` |  |
| `ExceptionRegionEncoder` | Add, AddCatch, AddFault, AddFilter, AddFinally, IsSmallExceptionRegion, IsSmallRegionCount |
| `ExportedTypeExtensions` | GetTypeDefinitionId |
| `FieldTypeEncoder` | CustomModifiers, Type, TypedReference |
| `FixedArgumentsEncoder` | AddArgument |
| `FunctionPointerAttributes` |  |
| `GenericTypeArgumentsEncoder` | AddArgument |
| `HeapIndex` |  |
| `InstructionEncoder` | Branch, Call, CallIndirect, DefineLabel, LoadArgument, LoadArgumentAddress, LoadConstantI4, LoadConstantI8, LoadConstantR4, LoadConstantR8, LoadLocal, LoadLocalAddress, LoadString, MarkLabel, OpCode, StoreArgument, StoreLocal, Switch, Token |
| `LabelHandle` | Equals, GetHashCode |
| `LiteralEncoder` | Scalar, TaggedScalar, TaggedVector, Vector |
| `LiteralsEncoder` | AddLiteral |
| `LocalVariableTypeEncoder` | CustomModifiers, Type, TypedReference |
| `LocalVariablesEncoder` | AddVariable |
| `MetadataAggregator` | GetGenerationHandle |
| `MetadataBuilder` | AddAssembly, AddAssemblyFile, AddAssemblyReference, AddConstant, AddCustomAttribute, AddCustomDebugInformation, AddDeclarativeSecurityAttribute, AddDocument, AddEncLogEntry, AddEncMapEntry, AddEvent, AddEventMap, AddExportedType, AddFieldDefinition, AddFieldLayout, AddFieldRelativeVirtualAddress, AddGenericParameter, AddGenericParameterConstraint, AddImportScope, AddInterfaceImplementation, AddLocalConstant, AddLocalScope, AddLocalVariable, AddManifestResource, AddMarshallingDescriptor, AddMemberReference, AddMethodDebugInformation, AddMethodDefinition, AddMethodImplementation, AddMethodImport, AddMethodSemantics, AddMethodSpecification, AddModule, AddModuleReference, AddNestedType, AddParameter, AddProperty, AddPropertyMap, AddStandaloneSignature, AddStateMachineMethod, AddTypeDefinition, AddTypeLayout, AddTypeReference, AddTypeSpecification, GetOrAddBlob, GetOrAddBlobUTF16, GetOrAddBlobUTF8, GetOrAddConstantBlob, GetOrAddDocumentName, GetOrAddGuid, GetOrAddString, GetOrAddUserString, GetRowCount, GetRowCounts, ReserveGuid, ReserveUserString, SetCapacity |
| `MetadataReaderExtensions` | GetEditAndContinueLogEntries, GetEditAndContinueMapEntries, GetHeapMetadataOffset, GetHeapSize, GetNextHandle, GetTableMetadataOffset, GetTableRowCount, GetTableRowSize, GetTypesWithEvents, GetTypesWithProperties, ResolveSignatureTypeKind |
| `MetadataRootBuilder` | Serialize |
| `MetadataSizes` | GetAlignedHeapSize |
| `MetadataTokens` | AssemblyFileHandle, AssemblyReferenceHandle, BlobHandle, ConstantHandle, CustomAttributeHandle, CustomDebugInformationHandle, DeclarativeSecurityAttributeHandle, DocumentHandle, DocumentNameBlobHandle, EntityHandle, EventDefinitionHandle, ExportedTypeHandle, FieldDefinitionHandle, GenericParameterConstraintHandle, GenericParameterHandle, GetHeapOffset, GetRowNumber, GetToken, GuidHandle, Handle, ImportScopeHandle, InterfaceImplementationHandle, LocalConstantHandle, LocalScopeHandle, LocalVariableHandle, ManifestResourceHandle, MemberReferenceHandle, MethodDebugInformationHandle, MethodDefinitionHandle, MethodImplementationHandle, MethodSpecificationHandle, ModuleReferenceHandle, ParameterHandle, PropertyDefinitionHandle, StandaloneSignatureHandle, StringHandle, TryGetHeapIndex, TryGetTableIndex, TypeDefinitionHandle, TypeReferenceHandle, TypeSpecificationHandle, UserStringHandle |
| `MethodBodyAttributes` |  |
| `MethodBodyStreamEncoder.MethodBody` |  |
| `MethodBodyStreamEncoder` | AddMethodBody |
| `MethodSignatureEncoder` | Parameters |
| `NameEncoder` | Name |
| `NamedArgumentTypeEncoder` | Object, SZArray, ScalarType |
| `NamedArgumentsEncoder` | AddArgument |
| `ParameterTypeEncoder` | CustomModifiers, Type, TypedReference |
| `ParametersEncoder` | AddParameter, StartVarArgs |
| `PermissionSetEncoder` | AddPermission |
| `PortablePdbBuilder` | Serialize |
| `ReturnTypeEncoder` | CustomModifiers, Type, TypedReference, Void |
| `ScalarEncoder` | Constant, NullArray, SystemType |
| `SignatureDecoder<TType, TGenericContext>` | DecodeFieldSignature, DecodeLocalSignature, DecodeMethodSignature, DecodeMethodSpecificationSignature, DecodeType |
| `SignatureTypeEncoder` | Array, Boolean, Byte, Char, CustomModifiers, Double, FunctionPointer, GenericInstantiation, GenericMethodTypeParameter, GenericTypeParameter, Int16, Int32, Int64, IntPtr, Object, Pointer, PrimitiveType, SByte, SZArray, Single, String, Type, TypedReference, UInt16, UInt32, UInt64, UIntPtr, VoidPointer |
| `SwitchInstructionEncoder` | Branch |
| `TableIndex` |  |
| `VectorEncoder` | Count |

## System.Reflection.PortableExecutable

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.reflection.portableexecutable?view=net-10.0)

| Тип | Методы |
|---|---|
| `Characteristics` |  |
| `CodeViewDebugDirectoryData` |  |
| `CoffHeader` |  |
| `CorFlags` |  |
| `CorHeader` |  |
| `DebugDirectoryBuilder` | AddCodeViewEntry, AddEmbeddedPortablePdbEntry, AddEntry, AddPdbChecksumEntry, AddReproducibleEntry |
| `DebugDirectoryEntryType` |  |
| `DebugDirectoryEntry` |  |
| `DirectoryEntry` |  |
| `DllCharacteristics` |  |
| `Machine` |  |
| `ManagedPEBuilder` | Sign |
| `PEBuilder` | Serialize |
| `PEDirectoriesBuilder` |  |
| `PEHeaderBuilder` | CreateExecutableHeader, CreateLibraryHeader |
| `PEHeader` |  |
| `PEHeaders` | GetContainingSectionIndex, TryGetDirectoryOffset |
| `PEMagic` |  |
| `PEMemoryBlock` | GetContent, GetReader |
| `PEReader` | Dispose, GetEntireImage, GetMetadata, GetSectionData, ReadCodeViewDebugDirectoryData, ReadDebugDirectory, ReadEmbeddedPortablePdbDebugDirectoryData, ReadPdbChecksumDebugDirectoryData, TryOpenAssociatedPortablePdb |
| `PEStreamOptions` |  |
| `PdbChecksumDebugDirectoryData` |  |
| `ResourceSectionBuilder` |  |
| `SectionCharacteristics` |  |
| `SectionHeader` |  |
| `SectionLocation` |  |
| `Subsystem` |  |

## System.Resources

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.resources?view=net-10.0)

| Тип | Методы |
|---|---|
| `IResourceReader` | Close, GetEnumerator |
| `IResourceWriter` | AddResource, Close, Generate |
| `MissingManifestResourceException` |  |
| `MissingSatelliteAssemblyException` |  |
| `NeutralResourcesLanguageAttribute` |  |
| `ResourceManager` | CreateFileBasedResourceManager, GetObject, GetResourceSet, GetStream, GetString, ReleaseAllResources |
| `ResourceReader` | Close, Dispose, GetEnumerator, GetResourceData |
| `ResourceSet` | Close, Dispose, GetDefaultReader, GetDefaultWriter, GetEnumerator, GetObject, GetString |
| `ResourceWriter` | AddResource, AddResourceData, Close, Dispose, Generate |
| `SatelliteContractVersionAttribute` |  |
| `UltimateResourceFallbackLocation` |  |

## System.Runtime

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.runtime?view=net-10.0)

| Тип | Методы |
|---|---|
| `AmbiguousImplementationException` |  |
| `AssemblyTargetedPatchBandAttribute` |  |
| `ControlledExecution` | Run |
| `DependentHandle` | Dispose |
| `GCLargeObjectHeapCompactionMode` |  |
| `GCLatencyMode` |  |
| `GCSettings` |  |
| `JitInfo` | GetCompilationTime, GetCompiledILBytes, GetCompiledMethodCount |
| `MemoryFailPoint` | Dispose |
| `ProfileOptimization` | SetProfileRoot, StartProfile |
| `TargetedPatchingOptOutAttribute` |  |

## System.Runtime.CompilerServices

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices?view=net-10.0)

| Тип | Методы |
|---|---|
| `AccessedThroughPropertyAttribute` |  |
| `AsyncHelpers` | Await, AwaitAwaiter, UnsafeAwaitAwaiter |
| `AsyncIteratorMethodBuilder` | AwaitOnCompleted, AwaitUnsafeOnCompleted, Complete, Create, MoveNext |
| `AsyncIteratorStateMachineAttribute` |  |
| `AsyncMethodBuilderAttribute` |  |
| `AsyncStateMachineAttribute` |  |
| `AsyncTaskMethodBuilder<TResult>` | AwaitOnCompleted, AwaitUnsafeOnCompleted, Create, SetException, SetResult, SetStateMachine, Start |
| `AsyncTaskMethodBuilder` | AwaitOnCompleted, AwaitUnsafeOnCompleted, Create, SetException, SetResult, SetStateMachine, Start |
| `AsyncValueTaskMethodBuilder<TResult>` | AwaitOnCompleted, AwaitUnsafeOnCompleted, Create, SetException, SetResult, SetStateMachine, Start |
| `AsyncValueTaskMethodBuilder` | AwaitOnCompleted, AwaitUnsafeOnCompleted, Create, SetException, SetResult, SetStateMachine, Start |
| `AsyncVoidMethodBuilder` | AwaitOnCompleted, AwaitUnsafeOnCompleted, Create, SetException, SetResult, SetStateMachine, Start |
| `CallConvCdecl` |  |
| `CallConvFastcall` |  |
| `CallConvMemberFunction` |  |
| `CallConvStdcall` |  |
| `CallConvSuppressGCTransition` |  |
| `CallConvSwift` |  |
| `CallConvThiscall` |  |
| `CallSite<T>` | Create |
| `CallSiteBinder` | Bind, BindDelegate |
| `CallSiteHelpers` | IsInternalFrame |
| `CallSite` | Create |
| `CallerArgumentExpressionAttribute` |  |
| `CallerFilePathAttribute` |  |
| `CallerLineNumberAttribute` |  |
| `CallerMemberNameAttribute` |  |
| `CollectionBuilderAttribute` |  |
| `CompilationRelaxationsAttribute` |  |
| `CompilationRelaxations` |  |
| `CompilerFeatureRequiredAttribute` |  |
| `CompilerGeneratedAttribute` |  |
| `CompilerGlobalScopeAttribute` |  |
| `CompilerLoweringPreserveAttribute` |  |
| `CompilerMarshalOverride` |  |
| `ConditionalWeakTable<TKey, TValue>.CreateValueCallback` | BeginInvoke, EndInvoke |
| `ConditionalWeakTable<TKey, TValue>` | Add, AddOrUpdate, Clear, GetOrAdd, GetOrCreateValue, GetValue, Remove, TryAdd, TryGetValue |
| `ConfiguredAsyncDisposable` | DisposeAsync |
| `ConfiguredCancelableAsyncEnumerable<T>.Enumerator` | DisposeAsync, MoveNextAsync |
| `ConfiguredCancelableAsyncEnumerable<T>` | ConfigureAwait, GetAsyncEnumerator, WithCancellation |
| `ConfiguredTaskAwaitable.ConfiguredTaskAwaiter` | GetResult, OnCompleted, UnsafeOnCompleted |
| `ConfiguredTaskAwaitable<TResult>.ConfiguredTaskAwaiter` | GetResult, OnCompleted, UnsafeOnCompleted |
| `ConfiguredTaskAwaitable<TResult>` | GetAwaiter |
| `ConfiguredTaskAwaitable` | GetAwaiter |
| `ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter` | GetResult, OnCompleted, UnsafeOnCompleted |
| `ConfiguredValueTaskAwaitable<TResult>.ConfiguredValueTaskAwaiter` | GetResult, OnCompleted, UnsafeOnCompleted |
| `ConfiguredValueTaskAwaitable<TResult>` | GetAwaiter |
| `ConfiguredValueTaskAwaitable` | GetAwaiter |
| `ContractHelper` | RaiseContractFailedEvent, TriggerFailure |
| `CppInlineNamespaceAttribute` |  |
| `CreateNewOnMetadataUpdateAttribute` |  |
| `CustomConstantAttribute` |  |
| `DateTimeConstantAttribute` |  |
| `DebugInfoGenerator` | CreatePdbGenerator, MarkSequencePoint |
| `DecimalConstantAttribute` |  |
| `DefaultDependencyAttribute` |  |
| `DefaultInterpolatedStringHandler` | AppendFormatted, AppendLiteral, Clear, ToString, ToStringAndClear |
| `DependencyAttribute` |  |
| `DisablePrivateReflectionAttribute` |  |
| `DisableRuntimeMarshallingAttribute` |  |
| `DiscardableAttribute` |  |
| `DynamicAttribute` |  |
| `EnumeratorCancellationAttribute` |  |
| `ExtensionAttribute` |  |
| `ExtensionMarkerAttribute` |  |
| `FixedAddressValueTypeAttribute` |  |
| `FixedBufferAttribute` |  |
| `FormattableStringFactory` | Create |
| `HasCopySemanticsAttribute` |  |
| `IAsyncStateMachine` | MoveNext, SetStateMachine |
| `ICriticalNotifyCompletion` | UnsafeOnCompleted |
| `IDispatchConstantAttribute` |  |
| `INotifyCompletion` | OnCompleted |
| `IRuntimeVariables` |  |
| `IStrongBox` |  |
| `ITuple` |  |
| `IUnknownConstantAttribute` |  |
| `IndexerNameAttribute` |  |
| `InlineArray10<T>` |  |
| `InlineArray11<T>` |  |
| `InlineArray12<T>` |  |
| `InlineArray13<T>` |  |
| `InlineArray14<T>` |  |
| `InlineArray15<T>` |  |
| `InlineArray16<T>` |  |
| `InlineArray2<T>` |  |
| `InlineArray3<T>` |  |
| `InlineArray4<T>` |  |
| `InlineArray5<T>` |  |
| `InlineArray6<T>` |  |
| `InlineArray7<T>` |  |
| `InlineArray8<T>` |  |
| `InlineArray9<T>` |  |
| `InlineArrayAttribute` |  |
| `InternalsVisibleToAttribute` |  |
| `InterpolatedStringHandlerArgumentAttribute` |  |
| `InterpolatedStringHandlerAttribute` |  |
| `IsBoxed` |  |
| `IsByRefLikeAttribute` |  |
| `IsByValue` |  |
| `IsConst` |  |
| `IsCopyConstructed` |  |
| `IsExplicitlyDereferenced` |  |
| `IsExternalInit` |  |
| `IsImplicitlyDereferenced` |  |
| `IsJitIntrinsic` |  |
| `IsLong` |  |
| `IsPinned` |  |
| `IsReadOnlyAttribute` |  |
| `IsSignUnspecifiedByte` |  |
| `IsUdtReturn` |  |
| `IsUnmanagedAttribute` |  |
| `IsVolatile` |  |
| `IteratorStateMachineAttribute` |  |
| `LoadHint` |  |
| `MetadataUpdateDeletedAttribute` |  |
| `MetadataUpdateOriginalTypeAttribute` |  |
| `MethodCodeType` |  |
| `MethodImplAttribute` |  |
| `MethodImplOptions` |  |
| `ModuleInitializerAttribute` |  |
| `NativeCppClassAttribute` |  |
| `NullableAttribute` |  |
| `NullableContextAttribute` |  |
| `NullablePublicOnlyAttribute` |  |
| `OverloadResolutionPriorityAttribute` |  |
| `ParamCollectionAttribute` |  |
| `PoolingAsyncValueTaskMethodBuilder<TResult>` | AwaitOnCompleted, AwaitUnsafeOnCompleted, Create, SetException, SetResult, SetStateMachine, Start |
| `PoolingAsyncValueTaskMethodBuilder` | AwaitOnCompleted, AwaitUnsafeOnCompleted, Create, SetException, SetResult, SetStateMachine, Start |
| `PreserveBaseOverridesAttribute` |  |
| `ReadOnlyCollectionBuilder<T>` | Add, Clear, Contains, CopyTo, GetEnumerator, IndexOf, Insert, Remove, RemoveAt, Reverse, ToArray, ToReadOnlyCollection |
| `RefSafetyRulesAttribute` |  |
| `ReferenceAssemblyAttribute` |  |
| `RequiredAttributeAttribute` |  |
| `RequiredMemberAttribute` |  |
| `RequiresLocationAttribute` |  |
| `RuleCache<T>` |  |
| `RuntimeCompatibilityAttribute` |  |
| `RuntimeFeature` | IsSupported |
| `RuntimeHelpers.CleanupCode` | BeginInvoke, EndInvoke |
| `RuntimeHelpers.TryCode` | BeginInvoke, EndInvoke |
| `RuntimeHelpers` | AllocateTypeAssociatedMemory, Box, CreateSpan, EnsureSufficientExecutionStack, Equals, ExecuteCodeWithGuaranteedCleanup, GetHashCode, GetObjectValue, GetSubArray, GetUninitializedObject, InitializeArray, IsReferenceOrContainsReferences, PrepareConstrainedRegions, PrepareConstrainedRegionsNoOP, PrepareContractedDelegate, PrepareDelegate, PrepareMethod, ProbeForSufficientStack, RunClassConstructor, RunModuleConstructor, SizeOf, TryEnsureSufficientExecutionStack |
| `RuntimeWrappedException` | GetObjectData |
| `ScopedRefAttribute` |  |
| `ScopelessEnumAttribute` |  |
| `SkipLocalsInitAttribute` |  |
| `SpecialNameAttribute` |  |
| `StateMachineAttribute` |  |
| `StringFreezingAttribute` |  |
| `StrongBox<T>` |  |
| `SuppressIldasmAttribute` |  |
| `SwitchExpressionException` | GetObjectData |
| `TaskAwaiter<TResult>` | GetResult, OnCompleted, UnsafeOnCompleted |
| `TaskAwaiter` | GetResult, OnCompleted, UnsafeOnCompleted |
| `TupleElementNamesAttribute` |  |
| `TypeForwardedFromAttribute` |  |
| `TypeForwardedToAttribute` |  |
| `UnsafeAccessorAttribute` |  |
| `UnsafeAccessorKind` |  |
| `UnsafeAccessorTypeAttribute` |  |
| `UnsafeValueTypeAttribute` |  |
| `Unsafe` | Add, AddByteOffset, AreSame, As, AsPointer, AsRef, BitCast, ByteOffset, Copy, CopyBlock, CopyBlockUnaligned, InitBlock, InitBlockUnaligned, IsAddressGreaterThan, IsAddressGreaterThanOrEqualTo, IsAddressLessThan, IsAddressLessThanOrEqualTo, IsNullRef, NullRef, Read, ReadUnaligned, SizeOf, SkipInit, Subtract, SubtractByteOffset, Unbox, Write, WriteUnaligned |
| `ValueTaskAwaiter<TResult>` | GetResult, OnCompleted, UnsafeOnCompleted |
| `ValueTaskAwaiter` | GetResult, OnCompleted, UnsafeOnCompleted |
| `YieldAwaitable.YieldAwaiter` | GetResult, OnCompleted, UnsafeOnCompleted |
| `YieldAwaitable` | GetAwaiter |

## System.Runtime.ConstrainedExecution

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.runtime.constrainedexecution?view=net-10.0)

| Тип | Методы |
|---|---|
| `Cer` |  |
| `Consistency` |  |
| `CriticalFinalizerObject` |  |
| `PrePrepareMethodAttribute` |  |
| `ReliabilityContractAttribute` |  |

## System.Runtime.ExceptionServices

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.runtime.exceptionservices?view=net-10.0)

| Тип | Методы |
|---|---|
| `ExceptionDispatchInfo` | Capture, SetCurrentStackTrace, SetRemoteStackTrace, Throw |
| `ExceptionHandling` | RaiseAppDomainUnhandledExceptionEvent, SetUnhandledExceptionHandler |
| `FirstChanceExceptionEventArgs` |  |
| `HandleProcessCorruptedStateExceptionsAttribute` |  |

## System.Runtime.InteropServices

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.runtime.interopservices?view=net-10.0)

| Тип | Методы |
|---|---|
| `AllowReversePInvokeCallsAttribute` |  |
| `Architecture` |  |
| `ArrayWithOffset` | Equals, GetArray, GetHashCode, GetOffset |
| `AutomationProxyAttribute` |  |
| `BStrWrapper` |  |
| `BestFitMappingAttribute` |  |
| `CLong` | Equals, GetHashCode, ToString |
| `COMException` | ToString |
| `CULong` | Equals, GetHashCode, ToString |
| `CallingConvention` |  |
| `CharSet` |  |
| `ClassInterfaceAttribute` |  |
| `ClassInterfaceType` |  |
| `CoClassAttribute` |  |
| `CollectionsMarshal` | AsBytes, AsSpan, GetValueRefOrAddDefault, GetValueRefOrNullRef, SetCount |
| `ComAliasNameAttribute` |  |
| `ComAwareEventInfo` | AddEventHandler, GetAddMethod, GetCustomAttributes, GetCustomAttributesData, GetOtherMethods, GetRaiseMethod, GetRemoveMethod, IsDefined, RemoveEventHandler |
| `ComCompatibleVersionAttribute` |  |
| `ComConversionLossAttribute` |  |
| `ComDefaultInterfaceAttribute` |  |
| `ComEventInterfaceAttribute` |  |
| `ComEventsHelper` | Combine, Remove |
| `ComImportAttribute` |  |
| `ComInterfaceType` |  |
| `ComMemberType` |  |
| `ComRegisterFunctionAttribute` |  |
| `ComSourceInterfacesAttribute` |  |
| `ComUnregisterFunctionAttribute` |  |
| `ComVisibleAttribute` |  |
| `ComWrappers.ComInterfaceDispatch` | GetInstance |
| `ComWrappers.ComInterfaceEntry` |  |
| `ComWrappers` | GetIUnknownImpl, GetOrCreateComInterfaceForObject, GetOrCreateObjectForComInstance, GetOrRegisterObjectForComInstance, RegisterForMarshalling, RegisterForTrackerSupport, TryGetComInstance, TryGetObject |
| `CreateComInterfaceFlags` |  |
| `CreateObjectFlags` |  |
| `CreatedWrapperFlags` |  |
| `CriticalHandle` | Close, Dispose, SetHandleAsInvalid |
| `CurrencyWrapper` |  |
| `CustomQueryInterfaceMode` |  |
| `CustomQueryInterfaceResult` |  |
| `DefaultCharSetAttribute` |  |
| `DefaultDllImportSearchPathsAttribute` |  |
| `DefaultParameterValueAttribute` |  |
| `DispIdAttribute` |  |
| `DispatchWrapper` |  |
| `DllImportAttribute` |  |
| `DllImportResolver` | BeginInvoke, EndInvoke |
| `DllImportSearchPath` |  |
| `DynamicInterfaceCastableImplementationAttribute` |  |
| `ErrorWrapper` |  |
| `ExternalException` | ToString |
| `FieldOffsetAttribute` |  |
| `GCHandle<T>` | Dispose, Equals, FromIntPtr, GetHashCode, ToIntPtr |
| `GCHandleExtensions` | GetAddressOfArrayData, GetAddressOfStringData |
| `GCHandleType` |  |
| `GCHandle` | AddrOfPinnedObject, Alloc, Equals, Free, FromIntPtr, GetHashCode, ToIntPtr |
| `GuidAttribute` |  |
| `HandleCollector` | Add, Remove |
| `HandleRef` | ToIntPtr |
| `ICustomAdapter` | GetUnderlyingObject |
| `ICustomFactory` | CreateInstance |
| `ICustomMarshaler` | CleanUpManagedData, CleanUpNativeData, GetNativeDataSize, MarshalManagedToNative, MarshalNativeToManaged |
| `ICustomQueryInterface` | GetInterface |
| `IDynamicInterfaceCastable` | GetInterfaceImplementation, IsInterfaceImplemented |
| `ImmutableCollectionsMarshal` | AsArray, AsImmutableArray, AsMemory |
| `ImportedFromTypeLibAttribute` |  |
| `InAttribute` |  |
| `InterfaceTypeAttribute` |  |
| `InvalidComObjectException` |  |
| `InvalidOleVariantTypeException` |  |
| `JsonMarshal` | GetRawUtf8PropertyName, GetRawUtf8Value |
| `LCIDConversionAttribute` |  |
| `LayoutKind` |  |
| `LibraryImportAttribute` |  |
| `ManagedToNativeComInteropStubAttribute` |  |
| `MarshalAsAttribute` |  |
| `MarshalDirectiveException` |  |
| `Marshal` | AddRef, AllocCoTaskMem, AllocHGlobal, AreComObjectsAvailableForCleanup, BindToMoniker, ChangeWrapperHandleStrength, CleanupUnusedObjectsInCurrentContext, Copy, CreateAggregatedObject, CreateWrapperOfType, DestroyStructure, FinalReleaseComObject, FreeBSTR, FreeCoTaskMem, FreeHGlobal, GenerateGuidForType, GenerateProgIdForType, GetComInterfaceForObject, GetComObjectData, GetDelegateForFunctionPointer, GetEndComSlot, GetExceptionCode, GetExceptionForHR, GetExceptionPointers, GetFunctionPointerForDelegate, GetHINSTANCE, GetHRForException, GetHRForLastWin32Error, GetIDispatchForObject, GetIUnknownForObject, GetLastPInvokeError, GetLastPInvokeErrorMessage, GetLastSystemError, GetLastWin32Error, GetNativeVariantForObject, GetObjectForIUnknown, GetObjectForNativeVariant, GetObjectsForNativeVariants, GetPInvokeErrorMessage, GetStartComSlot, GetTypeFromCLSID, GetTypeInfoName, GetTypedObjectForIUnknown, GetUniqueObjectForIUnknown, InitHandle, IsComObject, IsTypeVisibleFromCom, OffsetOf, Prelink, PrelinkAll, PtrToStringAnsi, PtrToStringAuto, PtrToStringBSTR, PtrToStringUTF8, PtrToStringUni, PtrToStructure, QueryInterface, ReAllocCoTaskMem, ReAllocHGlobal, ReadByte, ReadInt16, ReadInt32, ReadInt64, ReadIntPtr, Release, ReleaseComObject, SecureStringToBSTR, SecureStringToCoTaskMemAnsi, SecureStringToCoTaskMemUnicode, SecureStringToGlobalAllocAnsi, SecureStringToGlobalAllocUnicode, SetComObjectData, SetLastPInvokeError, SetLastSystemError, SizeOf, StringToBSTR, StringToCoTaskMemAnsi, StringToCoTaskMemAuto, StringToCoTaskMemUTF8, StringToCoTaskMemUni, StringToHGlobalAnsi, StringToHGlobalAuto, StringToHGlobalUni, StructureToPtr, ThrowExceptionForHR, UnsafeAddrOfPinnedArrayElement, WriteByte, WriteInt16, WriteInt32, WriteInt64, WriteIntPtr, ZeroFreeBSTR, ZeroFreeCoTaskMemAnsi, ZeroFreeCoTaskMemUTF8, ZeroFreeCoTaskMemUnicode, ZeroFreeGlobalAllocAnsi, ZeroFreeGlobalAllocUnicode |
| `MemoryMarshal` | AsBytes, AsMemory, AsRef, Cast, CreateFromPinnedArray, CreateReadOnlySpan, CreateReadOnlySpanFromNullTerminated, CreateSpan, GetArrayDataReference, GetReference, Read, ToEnumerable, TryGetArray, TryGetMemoryManager, TryGetString, TryRead, TryWrite, Write |
| `NFloat` | Abs, Acos, AcosPi, Acosh, Asin, AsinPi, Asinh, Atan, Atan2, Atan2Pi, AtanPi, Atanh, BitDecrement, BitIncrement, Cbrt, Ceiling, Clamp, ClampNative, CompareTo, ConvertToInteger, ConvertToIntegerNative, CopySign, Cos, CosPi, Cosh, CreateChecked, CreateSaturating, CreateTruncating, DegreesToRadians, Equals, Exp, Exp10, Exp10M1, Exp2, Exp2M1, ExpM1, Floor, FusedMultiplyAdd, GetHashCode, Hypot, ILogB, Ieee754Remainder, IsEvenInteger, IsFinite, IsInfinity, IsInteger, IsNaN, IsNegative, IsNegativeInfinity, IsNormal, IsOddInteger, IsPositive, IsPositiveInfinity, IsPow2, IsRealNumber, IsSubnormal, Lerp, Log, Log10, Log10P1, Log2, Log2P1, LogP1, Max, MaxMagnitude, MaxMagnitudeNumber, MaxNative, MaxNumber, Min, MinMagnitude, MinMagnitudeNumber, MinNative, MinNumber, MultiplyAddEstimate, Parse, Pow, RadiansToDegrees, ReciprocalEstimate, ReciprocalSqrtEstimate, RootN, Round, ScaleB, Sign, Sin, SinCos, SinCosPi, SinPi, Sinh, Sqrt, Tan, TanPi, Tanh, ToString, Truncate, TryFormat, TryParse |
| `NativeLibrary` | Free, GetExport, GetMainProgramHandle, Load, SetDllImportResolver, TryGetExport, TryLoad |
| `NativeMemory` | AlignedAlloc, AlignedFree, AlignedRealloc, Alloc, AllocZeroed, Clear, Copy, Fill, Free, Realloc |
| `OSPlatform` | Create, Equals, GetHashCode, ToString |
| `OptionalAttribute` |  |
| `OutAttribute` |  |
| `PinnedGCHandle<T>` | Dispose, Equals, FromIntPtr, GetAddressOfObjectData, GetHashCode, ToIntPtr |
| `PosixSignalContext` |  |
| `PosixSignalRegistration` | Create, Dispose |
| `PosixSignal` |  |
| `PreserveSigAttribute` |  |
| `PrimaryInteropAssemblyAttribute` |  |
| `ProgIdAttribute` |  |
| `RuntimeEnvironment` | FromGlobalAccessCache, GetRuntimeDirectory, GetRuntimeInterfaceAsIntPtr, GetRuntimeInterfaceAsObject, GetSystemVersion |
| `RuntimeInformation` | IsOSPlatform |
| `SEHException` | CanResume |
| `SafeArrayRankMismatchException` |  |
| `SafeArrayTypeMismatchException` |  |
| `SafeBuffer` | AcquirePointer, Initialize, Read, ReadArray, ReadSpan, ReleasePointer, Write, WriteArray, WriteSpan |
| `SafeHandle` | Close, DangerousAddRef, DangerousGetHandle, DangerousRelease, Dispose, SetHandleAsInvalid |
| `SequenceMarshal` | TryGetArray, TryGetReadOnlyMemory, TryGetReadOnlySequenceSegment, TryRead |
| `StandardOleMarshalObject` |  |
| `StringMarshalling` |  |
| `StructLayoutAttribute` |  |
| `SuppressGCTransitionAttribute` |  |
| `TypeIdentifierAttribute` |  |
| `TypeLibFuncAttribute` |  |
| `TypeLibFuncFlags` |  |
| `TypeLibImportClassAttribute` |  |
| `TypeLibTypeAttribute` |  |
| `TypeLibTypeFlags` |  |
| `TypeLibVarAttribute` |  |
| `TypeLibVarFlags` |  |
| `TypeLibVersionAttribute` |  |
| `TypeMapAssemblyTargetAttribute<TTypeMapGroup>` |  |
| `TypeMapAssociationAttribute<TTypeMapGroup>` |  |
| `TypeMapAttribute<TTypeMapGroup>` |  |
| `TypeMapping` | GetOrCreateExternalTypeMapping, GetOrCreateProxyTypeMapping |
| `UnknownWrapper` |  |
| `UnmanagedCallConvAttribute` |  |
| `UnmanagedCallersOnlyAttribute` |  |
| `UnmanagedFunctionPointerAttribute` |  |
| `UnmanagedType` |  |
| `VarEnum` |  |
| `VariantWrapper` |  |
| `WasmImportLinkageAttribute` |  |
| `WeakGCHandle<T>` | Dispose, Equals, FromIntPtr, GetHashCode, SetTarget, ToIntPtr, TryGetTarget |

## System.Runtime.InteropServices.ComTypes

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.runtime.interopservices.comtypes?view=net-10.0)

| Тип | Методы |
|---|---|
| `ADVF` |  |
| `BINDPTR` |  |
| `BIND_OPTS` |  |
| `CALLCONV` |  |
| `CONNECTDATA` |  |
| `DATADIR` |  |
| `DESCKIND` |  |
| `DISPPARAMS` |  |
| `DVASPECT` |  |
| `ELEMDESC.DESCUNION` |  |
| `ELEMDESC` |  |
| `EXCEPINFO` |  |
| `FILETIME` |  |
| `FORMATETC` |  |
| `FUNCDESC` |  |
| `FUNCFLAGS` |  |
| `FUNCKIND` |  |
| `IAdviseSink` | OnClose, OnDataChange, OnRename, OnSave, OnViewChange |
| `IBindCtx` | EnumObjectParam, GetBindOptions, GetObjectParam, GetRunningObjectTable, RegisterObjectBound, RegisterObjectParam, ReleaseBoundObjects, RevokeObjectBound, RevokeObjectParam, SetBindOptions |
| `IConnectionPointContainer` | EnumConnectionPoints, FindConnectionPoint |
| `IConnectionPoint` | Advise, EnumConnections, GetConnectionInterface, GetConnectionPointContainer, Unadvise |
| `IDLDESC` |  |
| `IDLFLAG` |  |
| `IDataObject` | DAdvise, DUnadvise, EnumDAdvise, EnumFormatEtc, GetCanonicalFormatEtc, GetData, GetDataHere, QueryGetData, SetData |
| `IEnumConnectionPoints` | Clone, Next, Reset, Skip |
| `IEnumConnections` | Clone, Next, Reset, Skip |
| `IEnumFORMATETC` | Clone, Next, Reset, Skip |
| `IEnumMoniker` | Clone, Next, Reset, Skip |
| `IEnumSTATDATA` | Clone, Next, Reset, Skip |
| `IEnumString` | Clone, Next, Reset, Skip |
| `IEnumVARIANT` | Clone, Next, Reset, Skip |
| `IMPLTYPEFLAGS` |  |
| `IMoniker` | BindToObject, BindToStorage, CommonPrefixWith, ComposeWith, Enum, GetClassID, GetDisplayName, GetSizeMax, GetTimeOfLastChange, Hash, Inverse, IsDirty, IsEqual, IsRunning, IsSystemMoniker, Load, ParseDisplayName, Reduce, RelativePathTo, Save |
| `INVOKEKIND` |  |
| `IPersistFile` | GetClassID, GetCurFile, IsDirty, Load, Save, SaveCompleted |
| `IRunningObjectTable` | EnumRunning, GetObject, GetTimeOfLastChange, IsRunning, NoteChangeTime, Register, Revoke |
| `IStream` | Clone, Commit, CopyTo, LockRegion, Read, Revert, Seek, SetSize, Stat, UnlockRegion, Write |
| `ITypeComp` | Bind, BindType |
| `ITypeInfo2` | AddressOfMember, CreateInstance, GetAllCustData, GetAllFuncCustData, GetAllImplTypeCustData, GetAllParamCustData, GetAllVarCustData, GetContainingTypeLib, GetCustData, GetDllEntry, GetDocumentation, GetDocumentation2, GetFuncCustData, GetFuncDesc, GetFuncIndexOfMemId, GetIDsOfNames, GetImplTypeCustData, GetImplTypeFlags, GetMops, GetNames, GetParamCustData, GetRefTypeInfo, GetRefTypeOfImplType, GetTypeAttr, GetTypeComp, GetTypeFlags, GetTypeKind, GetVarCustData, GetVarDesc, GetVarIndexOfMemId, Invoke, ReleaseFuncDesc, ReleaseTypeAttr, ReleaseVarDesc |
| `ITypeInfo` | AddressOfMember, CreateInstance, GetContainingTypeLib, GetDllEntry, GetDocumentation, GetFuncDesc, GetIDsOfNames, GetImplTypeFlags, GetMops, GetNames, GetRefTypeInfo, GetRefTypeOfImplType, GetTypeAttr, GetTypeComp, GetVarDesc, Invoke, ReleaseFuncDesc, ReleaseTypeAttr, ReleaseVarDesc |
| `ITypeLib2` | FindName, GetAllCustData, GetCustData, GetDocumentation, GetDocumentation2, GetLibAttr, GetLibStatistics, GetTypeComp, GetTypeInfo, GetTypeInfoCount, GetTypeInfoOfGuid, GetTypeInfoType, IsName, ReleaseTLibAttr |
| `ITypeLib` | FindName, GetDocumentation, GetLibAttr, GetTypeComp, GetTypeInfo, GetTypeInfoCount, GetTypeInfoOfGuid, GetTypeInfoType, IsName, ReleaseTLibAttr |
| `LIBFLAGS` |  |
| `PARAMDESC` |  |
| `PARAMFLAG` |  |
| `STATDATA` |  |
| `STATSTG` |  |
| `STGMEDIUM` |  |
| `SYSKIND` |  |
| `TYMED` |  |
| `TYPEATTR` |  |
| `TYPEDESC` |  |
| `TYPEFLAGS` |  |
| `TYPEKIND` |  |
| `TYPELIBATTR` |  |
| `VARDESC.DESCUNION` |  |
| `VARDESC` |  |
| `VARFLAGS` |  |
| `VARKIND` |  |

## System.Runtime.InteropServices.Java

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.runtime.interopservices.java?view=net-10.0)

| Тип | Методы |
|---|---|
| `ComponentCrossReference` |  |
| `JavaMarshal` | CreateReferenceTrackingHandle, FinishCrossReferenceProcessing, GetContext, Initialize |
| `MarkCrossReferencesArgs` |  |
| `StronglyConnectedComponent` |  |

## System.Runtime.InteropServices.JavaScript

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.runtime.interopservices.javascript?view=net-10.0)

| Тип | Методы |
|---|---|
| `JSException` |  |
| `JSExportAttribute` |  |
| `JSFunctionBinding` | BindJSFunction, BindManagedFunction, InvokeJS |
| `JSHost` | ImportAsync |
| `JSImportAttribute` |  |
| `JSMarshalAsAttribute<T>` |  |
| `JSMarshalerArgument.ArgumentToJSCallback<T>` | BeginInvoke, EndInvoke |
| `JSMarshalerArgument.ArgumentToManagedCallback<T>` | BeginInvoke, EndInvoke |
| `JSMarshalerArgument` | Initialize, ToJS, ToJSBig, ToManaged, ToManagedBig |
| `JSMarshalerType` | Action, Array, ArraySegment, Function, Nullable, Span, Task |
| `JSObject` | Dispose, GetPropertyAsBoolean, GetPropertyAsByteArray, GetPropertyAsDouble, GetPropertyAsInt32, GetPropertyAsJSObject, GetPropertyAsString, GetTypeOfProperty, HasProperty, SetProperty |
| `JSType.Any` |  |
| `JSType.Array<T>` |  |
| `JSType.BigInt` |  |
| `JSType.Boolean` |  |
| `JSType.Date` |  |
| `JSType.Discard` |  |
| `JSType.Error` |  |
| `JSType.Function<T1, T2, T3, T4>` |  |
| `JSType.Function<T1, T2, T3>` |  |
| `JSType.Function<T1, T2>` |  |
| `JSType.Function<T>` |  |
| `JSType.Function` |  |
| `JSType.MemoryView` |  |
| `JSType.Number` |  |
| `JSType.Object` |  |
| `JSType.Promise<T>` |  |
| `JSType.String` |  |
| `JSType.Void` |  |
| `JSType` |  |

## System.Runtime.InteropServices.Marshalling

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.runtime.interopservices.marshalling?view=net-10.0)

| Тип | Методы |
|---|---|
| `AnsiStringMarshaller.ManagedToUnmanagedIn` | Free, FromManaged, ToUnmanaged |
| `AnsiStringMarshaller` | ConvertToManaged, ConvertToUnmanaged, Free |
| `ArrayMarshaller<T, TUnmanagedElement>.ManagedToUnmanagedIn` | Free, FromManaged, GetManagedValuesSource, GetPinnableReference, GetUnmanagedValuesDestination, ToUnmanaged |
| `ArrayMarshaller<T, TUnmanagedElement>` | AllocateContainerForManagedElements, AllocateContainerForUnmanagedElements, Free, GetManagedValuesDestination, GetManagedValuesSource, GetUnmanagedValuesDestination, GetUnmanagedValuesSource |
| `BStrStringMarshaller.ManagedToUnmanagedIn` | Free, FromManaged, ToUnmanaged |
| `BStrStringMarshaller` | ConvertToManaged, ConvertToUnmanaged, Free |
| `ComExposedClassAttribute<T>` | GetComInterfaceEntries |
| `ComInterfaceMarshaller<T>` | ConvertToManaged, ConvertToUnmanaged, Free |
| `ComInterfaceOptions` |  |
| `ComObject` | FinalRelease |
| `ComVariantMarshaller.RefPropagate` | Free, FromManaged, FromUnmanaged, ToManaged, ToUnmanaged |
| `ComVariantMarshaller` | ConvertToManaged, ConvertToUnmanaged, Free |
| `ComVariant` | As, Create, CreateRaw, Dispose, GetRawDataRef |
| `ContiguousCollectionMarshallerAttribute` |  |
| `CustomMarshallerAttribute.GenericPlaceholder` |  |
| `CustomMarshallerAttribute` |  |
| `ExceptionAsDefaultMarshaller<T>` | ConvertToUnmanaged |
| `ExceptionAsHResultMarshaller<T>` | ConvertToUnmanaged |
| `ExceptionAsNaNMarshaller<T>` | ConvertToUnmanaged |
| `ExceptionAsVoidMarshaller` | ConvertToUnmanaged |
| `GeneratedComClassAttribute` |  |
| `GeneratedComInterfaceAttribute` |  |
| `IComExposedClass` | GetComInterfaceEntries |
| `IComExposedDetails` | GetComInterfaceEntries |
| `IIUnknownCacheStrategy.TableInfo` |  |
| `IIUnknownCacheStrategy` | Clear, ConstructTableInfo, TryGetTableInfo, TrySetTableInfo |
| `IIUnknownDerivedDetails` |  |
| `IIUnknownInterfaceDetailsStrategy` | GetComExposedTypeDetails, GetIUnknownDerivedDetails |
| `IIUnknownInterfaceType` |  |
| `IIUnknownStrategy` | CreateInstancePointer, QueryInterface, Release |
| `IUnknownDerivedAttribute<T, TImpl>` |  |
| `IUnmanagedVirtualMethodTableProvider` | GetVirtualMethodTableInfoForKey |
| `MarshalMode` |  |
| `MarshalUsingAttribute` |  |
| `NativeMarshallingAttribute` |  |
| `PointerArrayMarshaller<T, TUnmanagedElement>.ManagedToUnmanagedIn` | Free, FromManaged, GetManagedValuesSource, GetPinnableReference, GetUnmanagedValuesDestination, ToUnmanaged |
| `PointerArrayMarshaller<T, TUnmanagedElement>` | AllocateContainerForManagedElements, AllocateContainerForUnmanagedElements, Free, GetManagedValuesDestination, GetManagedValuesSource, GetUnmanagedValuesDestination, GetUnmanagedValuesSource |
| `ReadOnlySpanMarshaller<T, TUnmanagedElement>.ManagedToUnmanagedIn` | Free, FromManaged, GetManagedValuesSource, GetPinnableReference, GetUnmanagedValuesDestination, ToUnmanaged |
| `ReadOnlySpanMarshaller<T, TUnmanagedElement>.ManagedToUnmanagedOut` | Free, FromUnmanaged, GetManagedValuesDestination, GetUnmanagedValuesSource, ToManaged |
| `ReadOnlySpanMarshaller<T, TUnmanagedElement>.UnmanagedToManagedOut` | AllocateContainerForUnmanagedElements, GetManagedValuesSource, GetUnmanagedValuesDestination |
| `ReadOnlySpanMarshaller<T, TUnmanagedElement>` |  |
| `SafeHandleMarshaller<T>.ManagedToUnmanagedIn` | Free, FromManaged, ToUnmanaged |
| `SafeHandleMarshaller<T>.ManagedToUnmanagedOut` | Free, FromUnmanaged, ToManaged |
| `SafeHandleMarshaller<T>.ManagedToUnmanagedRef` | Free, FromManaged, FromUnmanaged, OnInvoked, ToManagedFinally, ToUnmanaged |
| `SafeHandleMarshaller<T>` |  |
| `SpanMarshaller<T, TUnmanagedElement>.ManagedToUnmanagedIn` | Free, FromManaged, GetManagedValuesSource, GetPinnableReference, GetUnmanagedValuesDestination, ToUnmanaged |
| `SpanMarshaller<T, TUnmanagedElement>` | AllocateContainerForManagedElements, AllocateContainerForUnmanagedElements, Free, GetManagedValuesDestination, GetManagedValuesSource, GetUnmanagedValuesDestination, GetUnmanagedValuesSource |
| `StrategyBasedComWrappers` |  |
| `UniqueComInterfaceMarshaller<T>` | ConvertToManaged, ConvertToUnmanaged, Free |
| `Utf16StringMarshaller` | ConvertToManaged, ConvertToUnmanaged, Free, GetPinnableReference |
| `Utf8StringMarshaller.ManagedToUnmanagedIn` | Free, FromManaged, ToUnmanaged |
| `Utf8StringMarshaller` | ConvertToManaged, ConvertToUnmanaged, Free |
| `VirtualMethodTableInfo` | Deconstruct |

## System.Runtime.InteropServices.ObjectiveC

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.runtime.interopservices.objectivec?view=net-10.0)

| Тип | Методы |
|---|---|
| `ObjectiveCMarshal.MessageSendFunction` |  |
| `ObjectiveCMarshal.UnhandledExceptionPropagationHandler` | BeginInvoke, EndInvoke |
| `ObjectiveCMarshal` | CreateReferenceTrackingHandle, Initialize, SetMessageSendCallback, SetMessageSendPendingException |
| `ObjectiveCTrackedTypeAttribute` |  |

## System.Runtime.InteropServices.Swift

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.runtime.interopservices.swift?view=net-10.0)

| Тип | Методы |
|---|---|
| `SwiftError` |  |
| `SwiftIndirectResult` |  |
| `SwiftSelf<T>` |  |
| `SwiftSelf` |  |

## System.Runtime.Intrinsics

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics?view=net-10.0)

| Тип | Методы |
|---|---|
| `Vector128<T>` | Equals, GetHashCode, ToString |
| `Vector128` | Abs, Add, AddSaturate, All, AllWhereAllBitsSet, AndNot, Any, AnyWhereAllBitsSet, As, AsByte, AsDouble, AsInt16, AsInt32, AsInt64, AsNInt, AsNUInt, AsPlane, AsQuaternion, AsSByte, AsSingle, AsUInt16, AsUInt32, AsUInt64, AsVector, AsVector128, AsVector128Unsafe, AsVector2, AsVector3, AsVector4, BitwiseAnd, BitwiseOr, Ceiling, Clamp, ClampNative, ConditionalSelect, ConvertToDouble, ConvertToInt32, ConvertToInt32Native, ConvertToInt64, ConvertToInt64Native, ConvertToSingle, ConvertToUInt32, ConvertToUInt32Native, ConvertToUInt64, ConvertToUInt64Native, CopySign, CopyTo, Cos, Count, CountWhereAllBitsSet, Create, CreateScalar, CreateScalarUnsafe, CreateSequence, DegreesToRadians, Divide, Dot, Equals, EqualsAll, EqualsAny, Exp, ExtractMostSignificantBits, Floor, FusedMultiplyAdd, GetElement, GetLower, GetUpper, GreaterThan, GreaterThanAll, GreaterThanAny, GreaterThanOrEqual, GreaterThanOrEqualAll, GreaterThanOrEqualAny, Hypot, IndexOf, IndexOfWhereAllBitsSet, IsEvenInteger, IsFinite, IsInfinity, IsInteger, IsNaN, IsNegative, IsNegativeInfinity, IsNormal, IsOddInteger, IsPositive, IsPositiveInfinity, IsSubnormal, IsZero, LastIndexOf, LastIndexOfWhereAllBitsSet, Lerp, LessThan, LessThanAll, LessThanAny, LessThanOrEqual, LessThanOrEqualAll, LessThanOrEqualAny, Load, LoadAligned, LoadAlignedNonTemporal, LoadUnsafe, Log, Log2, Max, MaxMagnitude, MaxMagnitudeNumber, MaxNative, MaxNumber, Min, MinMagnitude, MinMagnitudeNumber, MinNative, MinNumber, Multiply, MultiplyAddEstimate, Narrow, NarrowWithSaturation, Negate, None, NoneWhereAllBitsSet, OnesComplement, RadiansToDegrees, Round, ShiftLeft, ShiftRightArithmetic, ShiftRightLogical, Shuffle, ShuffleNative, Sin, SinCos, Sqrt, Store, StoreAligned, StoreAlignedNonTemporal, StoreUnsafe, Subtract, SubtractSaturate, Sum, ToScalar, ToVector256, ToVector256Unsafe, Truncate, TryCopyTo, Widen, WidenLower, WidenUpper, WithElement, WithLower, WithUpper, Xor |
| `Vector256<T>` | Equals, GetHashCode, ToString |
| `Vector256` | Abs, Add, AddSaturate, All, AllWhereAllBitsSet, AndNot, Any, AnyWhereAllBitsSet, As, AsByte, AsDouble, AsInt16, AsInt32, AsInt64, AsNInt, AsNUInt, AsSByte, AsSingle, AsUInt16, AsUInt32, AsUInt64, AsVector, AsVector256, BitwiseAnd, BitwiseOr, Ceiling, Clamp, ClampNative, ConditionalSelect, ConvertToDouble, ConvertToInt32, ConvertToInt32Native, ConvertToInt64, ConvertToInt64Native, ConvertToSingle, ConvertToUInt32, ConvertToUInt32Native, ConvertToUInt64, ConvertToUInt64Native, CopySign, CopyTo, Cos, Count, CountWhereAllBitsSet, Create, CreateScalar, CreateScalarUnsafe, CreateSequence, DegreesToRadians, Divide, Dot, Equals, EqualsAll, EqualsAny, Exp, ExtractMostSignificantBits, Floor, FusedMultiplyAdd, GetElement, GetLower, GetUpper, GreaterThan, GreaterThanAll, GreaterThanAny, GreaterThanOrEqual, GreaterThanOrEqualAll, GreaterThanOrEqualAny, Hypot, IndexOf, IndexOfWhereAllBitsSet, IsEvenInteger, IsFinite, IsInfinity, IsInteger, IsNaN, IsNegative, IsNegativeInfinity, IsNormal, IsOddInteger, IsPositive, IsPositiveInfinity, IsSubnormal, IsZero, LastIndexOf, LastIndexOfWhereAllBitsSet, Lerp, LessThan, LessThanAll, LessThanAny, LessThanOrEqual, LessThanOrEqualAll, LessThanOrEqualAny, Load, LoadAligned, LoadAlignedNonTemporal, LoadUnsafe, Log, Log2, Max, MaxMagnitude, MaxMagnitudeNumber, MaxNative, MaxNumber, Min, MinMagnitude, MinMagnitudeNumber, MinNative, MinNumber, Multiply, MultiplyAddEstimate, Narrow, NarrowWithSaturation, Negate, None, NoneWhereAllBitsSet, OnesComplement, RadiansToDegrees, Round, ShiftLeft, ShiftRightArithmetic, ShiftRightLogical, Shuffle, ShuffleNative, Sin, SinCos, Sqrt, Store, StoreAligned, StoreAlignedNonTemporal, StoreUnsafe, Subtract, SubtractSaturate, Sum, ToScalar, ToVector512, ToVector512Unsafe, Truncate, TryCopyTo, Widen, WidenLower, WidenUpper, WithElement, WithLower, WithUpper, Xor |
| `Vector512<T>` | Equals, GetHashCode, ToString |
| `Vector512` | Abs, Add, AddSaturate, All, AllWhereAllBitsSet, AndNot, Any, AnyWhereAllBitsSet, As, AsByte, AsDouble, AsInt16, AsInt32, AsInt64, AsNInt, AsNUInt, AsSByte, AsSingle, AsUInt16, AsUInt32, AsUInt64, AsVector, AsVector512, BitwiseAnd, BitwiseOr, Ceiling, Clamp, ClampNative, ConditionalSelect, ConvertToDouble, ConvertToInt32, ConvertToInt32Native, ConvertToInt64, ConvertToInt64Native, ConvertToSingle, ConvertToUInt32, ConvertToUInt32Native, ConvertToUInt64, ConvertToUInt64Native, CopySign, CopyTo, Cos, Count, CountWhereAllBitsSet, Create, CreateScalar, CreateScalarUnsafe, CreateSequence, DegreesToRadians, Divide, Dot, Equals, EqualsAll, EqualsAny, Exp, ExtractMostSignificantBits, Floor, FusedMultiplyAdd, GetElement, GetLower, GetUpper, GreaterThan, GreaterThanAll, GreaterThanAny, GreaterThanOrEqual, GreaterThanOrEqualAll, GreaterThanOrEqualAny, Hypot, IndexOf, IndexOfWhereAllBitsSet, IsEvenInteger, IsFinite, IsInfinity, IsInteger, IsNaN, IsNegative, IsNegativeInfinity, IsNormal, IsOddInteger, IsPositive, IsPositiveInfinity, IsSubnormal, IsZero, LastIndexOf, LastIndexOfWhereAllBitsSet, Lerp, LessThan, LessThanAll, LessThanAny, LessThanOrEqual, LessThanOrEqualAll, LessThanOrEqualAny, Load, LoadAligned, LoadAlignedNonTemporal, LoadUnsafe, Log, Log2, Max, MaxMagnitude, MaxMagnitudeNumber, MaxNative, MaxNumber, Min, MinMagnitude, MinMagnitudeNumber, MinNative, MinNumber, Multiply, MultiplyAddEstimate, Narrow, NarrowWithSaturation, Negate, None, NoneWhereAllBitsSet, OnesComplement, RadiansToDegrees, Round, ShiftLeft, ShiftRightArithmetic, ShiftRightLogical, Shuffle, ShuffleNative, Sin, SinCos, Sqrt, Store, StoreAligned, StoreAlignedNonTemporal, StoreUnsafe, Subtract, SubtractSaturate, Sum, ToScalar, Truncate, TryCopyTo, Widen, WidenLower, WidenUpper, WithElement, WithLower, WithUpper, Xor |
| `Vector64<T>` | Equals, GetHashCode, ToString |
| `Vector64` | Abs, Add, AddSaturate, All, AllWhereAllBitsSet, AndNot, Any, AnyWhereAllBitsSet, As, AsByte, AsDouble, AsInt16, AsInt32, AsInt64, AsNInt, AsNUInt, AsSByte, AsSingle, AsUInt16, AsUInt32, AsUInt64, BitwiseAnd, BitwiseOr, Ceiling, Clamp, ClampNative, ConditionalSelect, ConvertToDouble, ConvertToInt32, ConvertToInt32Native, ConvertToInt64, ConvertToInt64Native, ConvertToSingle, ConvertToUInt32, ConvertToUInt32Native, ConvertToUInt64, ConvertToUInt64Native, CopySign, CopyTo, Cos, Count, CountWhereAllBitsSet, Create, CreateScalar, CreateScalarUnsafe, CreateSequence, DegreesToRadians, Divide, Dot, Equals, EqualsAll, EqualsAny, Exp, ExtractMostSignificantBits, Floor, FusedMultiplyAdd, GetElement, GreaterThan, GreaterThanAll, GreaterThanAny, GreaterThanOrEqual, GreaterThanOrEqualAll, GreaterThanOrEqualAny, Hypot, IndexOf, IndexOfWhereAllBitsSet, IsEvenInteger, IsFinite, IsInfinity, IsInteger, IsNaN, IsNegative, IsNegativeInfinity, IsNormal, IsOddInteger, IsPositive, IsPositiveInfinity, IsSubnormal, IsZero, LastIndexOf, LastIndexOfWhereAllBitsSet, Lerp, LessThan, LessThanAll, LessThanAny, LessThanOrEqual, LessThanOrEqualAll, LessThanOrEqualAny, Load, LoadAligned, LoadAlignedNonTemporal, LoadUnsafe, Log, Log2, Max, MaxMagnitude, MaxMagnitudeNumber, MaxNative, MaxNumber, Min, MinMagnitude, MinMagnitudeNumber, MinNative, MinNumber, Multiply, MultiplyAddEstimate, Narrow, NarrowWithSaturation, Negate, None, NoneWhereAllBitsSet, OnesComplement, RadiansToDegrees, Round, ShiftLeft, ShiftRightArithmetic, ShiftRightLogical, Shuffle, ShuffleNative, Sin, SinCos, Sqrt, Store, StoreAligned, StoreAlignedNonTemporal, StoreUnsafe, Subtract, SubtractSaturate, Sum, ToScalar, ToVector128, ToVector128Unsafe, Truncate, TryCopyTo, Widen, WidenLower, WidenUpper, WithElement, Xor |

## System.Runtime.Intrinsics.Arm

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.arm?view=net-10.0)

| Тип | Методы |
|---|---|
| `AdvSimd.Arm64` | Abs, AbsSaturate, AbsSaturateScalar, AbsScalar, AbsoluteCompareGreaterThan, AbsoluteCompareGreaterThanOrEqual, AbsoluteCompareGreaterThanOrEqualScalar, AbsoluteCompareGreaterThanScalar, AbsoluteCompareLessThan, AbsoluteCompareLessThanOrEqual, AbsoluteCompareLessThanOrEqualScalar, AbsoluteCompareLessThanScalar, AbsoluteDifference, AbsoluteDifferenceScalar, Add, AddAcross, AddAcrossWidening, AddPairwise, AddPairwiseScalar, AddSaturate, AddSaturateScalar, Ceiling, CompareEqual, CompareEqualScalar, CompareGreaterThan, CompareGreaterThanOrEqual, CompareGreaterThanOrEqualScalar, CompareGreaterThanScalar, CompareLessThan, CompareLessThanOrEqual, CompareLessThanOrEqualScalar, CompareLessThanScalar, CompareTest, CompareTestScalar, ConvertToDouble, ConvertToDoubleScalar, ConvertToDoubleUpper, ConvertToInt64RoundAwayFromZero, ConvertToInt64RoundAwayFromZeroScalar, ConvertToInt64RoundToEven, ConvertToInt64RoundToEvenScalar, ConvertToInt64RoundToNegativeInfinity, ConvertToInt64RoundToNegativeInfinityScalar, ConvertToInt64RoundToPositiveInfinity, ConvertToInt64RoundToPositiveInfinityScalar, ConvertToInt64RoundToZero, ConvertToInt64RoundToZeroScalar, ConvertToSingleLower, ConvertToSingleRoundToOddLower, ConvertToSingleRoundToOddUpper, ConvertToSingleUpper, ConvertToUInt64RoundAwayFromZero, ConvertToUInt64RoundAwayFromZeroScalar, ConvertToUInt64RoundToEven, ConvertToUInt64RoundToEvenScalar, ConvertToUInt64RoundToNegativeInfinity, ConvertToUInt64RoundToNegativeInfinityScalar, ConvertToUInt64RoundToPositiveInfinity, ConvertToUInt64RoundToPositiveInfinityScalar, ConvertToUInt64RoundToZero, ConvertToUInt64RoundToZeroScalar, Divide, DuplicateSelectedScalarToVector128, DuplicateToVector128, ExtractNarrowingSaturateScalar, ExtractNarrowingSaturateUnsignedScalar, Floor, FusedMultiplyAdd, FusedMultiplyAddByScalar, FusedMultiplyAddBySelectedScalar, FusedMultiplyAddScalarBySelectedScalar, FusedMultiplySubtract, FusedMultiplySubtractByScalar, FusedMultiplySubtractBySelectedScalar, FusedMultiplySubtractScalarBySelectedScalar, InsertSelectedScalar, Load2xVector128, Load2xVector128AndUnzip, Load3xVector128, Load3xVector128AndUnzip, Load4xVector128, Load4xVector128AndUnzip, LoadAndInsertScalar, LoadAndReplicateToVector128, LoadAndReplicateToVector128x2, LoadAndReplicateToVector128x3, LoadAndReplicateToVector128x4, LoadPairScalarVector64, LoadPairScalarVector64NonTemporal, LoadPairVector128, LoadPairVector128NonTemporal, LoadPairVector64, LoadPairVector64NonTemporal, Max, MaxAcross, MaxNumber, MaxNumberAcross, MaxNumberPairwise, MaxNumberPairwiseScalar, MaxPairwise, MaxPairwiseScalar, MaxScalar, Min, MinAcross, MinNumber, MinNumberAcross, MinNumberPairwise, MinNumberPairwiseScalar, MinPairwise, MinPairwiseScalar, MinScalar, Multiply, MultiplyByScalar, MultiplyBySelectedScalar, MultiplyDoublingSaturateHighScalar, MultiplyDoublingScalarBySelectedScalarSaturateHigh, MultiplyDoublingWideningAndAddSaturateScalar, MultiplyDoublingWideningAndSubtractSaturateScalar, MultiplyDoublingWideningSaturateScalar, MultiplyDoublingWideningSaturateScalarBySelectedScalar, MultiplyDoublingWideningScalarBySelectedScalarAndAddSaturate, MultiplyDoublingWideningScalarBySelectedScalarAndSubtractSaturate, MultiplyExtended, MultiplyExtendedByScalar, MultiplyExtendedBySelectedScalar, MultiplyExtendedScalar, MultiplyExtendedScalarBySelectedScalar, MultiplyRoundedDoublingSaturateHighScalar, MultiplyRoundedDoublingScalarBySelectedScalarSaturateHigh, MultiplyScalarBySelectedScalar, Negate, NegateSaturate, NegateSaturateScalar, NegateScalar, ReciprocalEstimate, ReciprocalEstimateScalar, ReciprocalExponentScalar, ReciprocalSquareRootEstimate, ReciprocalSquareRootEstimateScalar, ReciprocalSquareRootStep, ReciprocalSquareRootStepScalar, ReciprocalStep, ReciprocalStepScalar, ReverseElementBits, RoundAwayFromZero, RoundToNearest, RoundToNegativeInfinity, RoundToPositiveInfinity, RoundToZero, ShiftArithmeticRoundedSaturateScalar, ShiftArithmeticSaturateScalar, ShiftLeftLogicalSaturateScalar, ShiftLeftLogicalSaturateUnsignedScalar, ShiftLogicalRoundedSaturateScalar, ShiftLogicalSaturateScalar, ShiftRightArithmeticNarrowingSaturateScalar, ShiftRightArithmeticNarrowingSaturateUnsignedScalar, ShiftRightArithmeticRoundedNarrowingSaturateScalar, ShiftRightArithmeticRoundedNarrowingSaturateUnsignedScalar, ShiftRightLogicalNarrowingSaturateScalar, ShiftRightLogicalRoundedNarrowingSaturateScalar, Sqrt, Store, StorePair, StorePairNonTemporal, StorePairScalar, StorePairScalarNonTemporal, StoreSelectedScalar, StoreVectorAndZip, Subtract, SubtractSaturateScalar, TransposeEven, TransposeOdd, UnzipEven, UnzipOdd, VectorTableLookup, VectorTableLookupExtension, ZipHigh, ZipLow |
| `AdvSimd` | Abs, AbsSaturate, AbsScalar, AbsoluteCompareGreaterThan, AbsoluteCompareGreaterThanOrEqual, AbsoluteCompareLessThan, AbsoluteCompareLessThanOrEqual, AbsoluteDifference, AbsoluteDifferenceAdd, AbsoluteDifferenceWideningLower, AbsoluteDifferenceWideningLowerAndAdd, AbsoluteDifferenceWideningUpper, AbsoluteDifferenceWideningUpperAndAdd, Add, AddHighNarrowingLower, AddHighNarrowingUpper, AddPairwise, AddPairwiseWidening, AddPairwiseWideningAndAdd, AddPairwiseWideningAndAddScalar, AddPairwiseWideningScalar, AddRoundedHighNarrowingLower, AddRoundedHighNarrowingUpper, AddSaturate, AddSaturateScalar, AddScalar, AddWideningLower, AddWideningUpper, And, BitwiseClear, BitwiseSelect, Ceiling, CeilingScalar, CompareEqual, CompareGreaterThan, CompareGreaterThanOrEqual, CompareLessThan, CompareLessThanOrEqual, CompareTest, ConvertToInt32RoundAwayFromZero, ConvertToInt32RoundAwayFromZeroScalar, ConvertToInt32RoundToEven, ConvertToInt32RoundToEvenScalar, ConvertToInt32RoundToNegativeInfinity, ConvertToInt32RoundToNegativeInfinityScalar, ConvertToInt32RoundToPositiveInfinity, ConvertToInt32RoundToPositiveInfinityScalar, ConvertToInt32RoundToZero, ConvertToInt32RoundToZeroScalar, ConvertToSingle, ConvertToSingleScalar, ConvertToUInt32RoundAwayFromZero, ConvertToUInt32RoundAwayFromZeroScalar, ConvertToUInt32RoundToEven, ConvertToUInt32RoundToEvenScalar, ConvertToUInt32RoundToNegativeInfinity, ConvertToUInt32RoundToNegativeInfinityScalar, ConvertToUInt32RoundToPositiveInfinity, ConvertToUInt32RoundToPositiveInfinityScalar, ConvertToUInt32RoundToZero, ConvertToUInt32RoundToZeroScalar, DivideScalar, DuplicateSelectedScalarToVector128, DuplicateSelectedScalarToVector64, DuplicateToVector128, DuplicateToVector64, Extract, ExtractNarrowingLower, ExtractNarrowingSaturateLower, ExtractNarrowingSaturateUnsignedLower, ExtractNarrowingSaturateUnsignedUpper, ExtractNarrowingSaturateUpper, ExtractNarrowingUpper, ExtractVector128, ExtractVector64, Floor, FloorScalar, FusedAddHalving, FusedAddRoundedHalving, FusedMultiplyAdd, FusedMultiplyAddNegatedScalar, FusedMultiplyAddScalar, FusedMultiplySubtract, FusedMultiplySubtractNegatedScalar, FusedMultiplySubtractScalar, FusedSubtractHalving, Insert, InsertScalar, LeadingSignCount, LeadingZeroCount, Load2xVector64, Load2xVector64AndUnzip, Load3xVector64, Load3xVector64AndUnzip, Load4xVector64, Load4xVector64AndUnzip, LoadAndInsertScalar, LoadAndReplicateToVector128, LoadAndReplicateToVector64, LoadAndReplicateToVector64x2, LoadAndReplicateToVector64x3, LoadAndReplicateToVector64x4, LoadVector128, LoadVector64, Max, MaxNumber, MaxNumberScalar, MaxPairwise, Min, MinNumber, MinNumberScalar, MinPairwise, Multiply, MultiplyAdd, MultiplyAddByScalar, MultiplyAddBySelectedScalar, MultiplyByScalar, MultiplyBySelectedScalar, MultiplyBySelectedScalarWideningLower, MultiplyBySelectedScalarWideningLowerAndAdd, MultiplyBySelectedScalarWideningLowerAndSubtract, MultiplyBySelectedScalarWideningUpper, MultiplyBySelectedScalarWideningUpperAndAdd, MultiplyBySelectedScalarWideningUpperAndSubtract, MultiplyDoublingByScalarSaturateHigh, MultiplyDoublingBySelectedScalarSaturateHigh, MultiplyDoublingSaturateHigh, MultiplyDoublingWideningLowerAndAddSaturate, MultiplyDoublingWideningLowerAndSubtractSaturate, MultiplyDoublingWideningLowerByScalarAndAddSaturate, MultiplyDoublingWideningLowerByScalarAndSubtractSaturate, MultiplyDoublingWideningLowerBySelectedScalarAndAddSaturate, MultiplyDoublingWideningLowerBySelectedScalarAndSubtractSaturate, MultiplyDoublingWideningSaturateLower, MultiplyDoublingWideningSaturateLowerByScalar, MultiplyDoublingWideningSaturateLowerBySelectedScalar, MultiplyDoublingWideningSaturateUpper, MultiplyDoublingWideningSaturateUpperByScalar, MultiplyDoublingWideningSaturateUpperBySelectedScalar, MultiplyDoublingWideningUpperAndAddSaturate, MultiplyDoublingWideningUpperAndSubtractSaturate, MultiplyDoublingWideningUpperByScalarAndAddSaturate, MultiplyDoublingWideningUpperByScalarAndSubtractSaturate, MultiplyDoublingWideningUpperBySelectedScalarAndAddSaturate, MultiplyDoublingWideningUpperBySelectedScalarAndSubtractSaturate, MultiplyRoundedDoublingByScalarSaturateHigh, MultiplyRoundedDoublingBySelectedScalarSaturateHigh, MultiplyRoundedDoublingSaturateHigh, MultiplyScalar, MultiplyScalarBySelectedScalar, MultiplySubtract, MultiplySubtractByScalar, MultiplySubtractBySelectedScalar, MultiplyWideningLower, MultiplyWideningLowerAndAdd, MultiplyWideningLowerAndSubtract, MultiplyWideningUpper, MultiplyWideningUpperAndAdd, MultiplyWideningUpperAndSubtract, Negate, NegateSaturate, NegateScalar, Not, Or, OrNot, PolynomialMultiply, PolynomialMultiplyWideningLower, PolynomialMultiplyWideningUpper, PopCount, ReciprocalEstimate, ReciprocalSquareRootEstimate, ReciprocalSquareRootStep, ReciprocalStep, ReverseElement16, ReverseElement32, ReverseElement8, RoundAwayFromZero, RoundAwayFromZeroScalar, RoundToNearest, RoundToNearestScalar, RoundToNegativeInfinity, RoundToNegativeInfinityScalar, RoundToPositiveInfinity, RoundToPositiveInfinityScalar, RoundToZero, RoundToZeroScalar, ShiftArithmetic, ShiftArithmeticRounded, ShiftArithmeticRoundedSaturate, ShiftArithmeticRoundedSaturateScalar, ShiftArithmeticRoundedScalar, ShiftArithmeticSaturate, ShiftArithmeticSaturateScalar, ShiftArithmeticScalar, ShiftLeftAndInsert, ShiftLeftAndInsertScalar, ShiftLeftLogical, ShiftLeftLogicalSaturate, ShiftLeftLogicalSaturateScalar, ShiftLeftLogicalSaturateUnsigned, ShiftLeftLogicalSaturateUnsignedScalar, ShiftLeftLogicalScalar, ShiftLeftLogicalWideningLower, ShiftLeftLogicalWideningUpper, ShiftLogical, ShiftLogicalRounded, ShiftLogicalRoundedSaturate, ShiftLogicalRoundedSaturateScalar, ShiftLogicalRoundedScalar, ShiftLogicalSaturate, ShiftLogicalSaturateScalar, ShiftLogicalScalar, ShiftRightAndInsert, ShiftRightAndInsertScalar, ShiftRightArithmetic, ShiftRightArithmeticAdd, ShiftRightArithmeticAddScalar, ShiftRightArithmeticNarrowingSaturateLower, ShiftRightArithmeticNarrowingSaturateUnsignedLower, ShiftRightArithmeticNarrowingSaturateUnsignedUpper, ShiftRightArithmeticNarrowingSaturateUpper, ShiftRightArithmeticRounded, ShiftRightArithmeticRoundedAdd, ShiftRightArithmeticRoundedAddScalar, ShiftRightArithmeticRoundedNarrowingSaturateLower, ShiftRightArithmeticRoundedNarrowingSaturateUnsignedLower, ShiftRightArithmeticRoundedNarrowingSaturateUnsignedUpper, ShiftRightArithmeticRoundedNarrowingSaturateUpper, ShiftRightArithmeticRoundedScalar, ShiftRightArithmeticScalar, ShiftRightLogical, ShiftRightLogicalAdd, ShiftRightLogicalAddScalar, ShiftRightLogicalNarrowingLower, ShiftRightLogicalNarrowingSaturateLower, ShiftRightLogicalNarrowingSaturateUpper, ShiftRightLogicalNarrowingUpper, ShiftRightLogicalRounded, ShiftRightLogicalRoundedAdd, ShiftRightLogicalRoundedAddScalar, ShiftRightLogicalRoundedNarrowingLower, ShiftRightLogicalRoundedNarrowingSaturateLower, ShiftRightLogicalRoundedNarrowingSaturateUpper, ShiftRightLogicalRoundedNarrowingUpper, ShiftRightLogicalRoundedScalar, ShiftRightLogicalScalar, SignExtendWideningLower, SignExtendWideningUpper, SqrtScalar, Store, StoreSelectedScalar, StoreVectorAndZip, Subtract, SubtractHighNarrowingLower, SubtractHighNarrowingUpper, SubtractRoundedHighNarrowingLower, SubtractRoundedHighNarrowingUpper, SubtractSaturate, SubtractSaturateScalar, SubtractScalar, SubtractWideningLower, SubtractWideningUpper, VectorTableLookup, VectorTableLookupExtension, Xor, ZeroExtendWideningLower, ZeroExtendWideningUpper |
| `Aes.Arm64` |  |
| `Aes` | Decrypt, Encrypt, InverseMixColumns, MixColumns, PolynomialMultiplyWideningLower, PolynomialMultiplyWideningUpper |
| `ArmBase.Arm64` | LeadingSignCount, LeadingZeroCount, MultiplyHigh, ReverseElementBits |
| `ArmBase` | LeadingZeroCount, ReverseElementBits, Yield |
| `Crc32.Arm64` | ComputeCrc32, ComputeCrc32C |
| `Crc32` | ComputeCrc32, ComputeCrc32C |
| `Dp.Arm64` |  |
| `Dp` | DotProduct, DotProductBySelectedQuadruplet |
| `Rdm.Arm64` | MultiplyRoundedDoublingAndAddSaturateHighScalar, MultiplyRoundedDoublingAndSubtractSaturateHighScalar, MultiplyRoundedDoublingScalarBySelectedScalarAndAddSaturateHigh, MultiplyRoundedDoublingScalarBySelectedScalarAndSubtractSaturateHigh |
| `Rdm` | MultiplyRoundedDoublingAndAddSaturateHigh, MultiplyRoundedDoublingAndSubtractSaturateHigh, MultiplyRoundedDoublingBySelectedScalarAndAddSaturateHigh, MultiplyRoundedDoublingBySelectedScalarAndSubtractSaturateHigh |
| `Sha1.Arm64` |  |
| `Sha1` | FixedRotate, HashUpdateChoose, HashUpdateMajority, HashUpdateParity, ScheduleUpdate0, ScheduleUpdate1 |
| `Sha256.Arm64` |  |
| `Sha256` | HashUpdate1, HashUpdate2, ScheduleUpdate0, ScheduleUpdate1 |
| `Sve.Arm64` |  |
| `Sve2.Arm64` |  |
| `Sve2` | AbsSaturate, AbsoluteDifferenceAdd, AbsoluteDifferenceWideningEven, AbsoluteDifferenceWideningLowerAndAddEven, AbsoluteDifferenceWideningLowerAndAddOdd, AbsoluteDifferenceWideningOdd, AddCarryWideningEven, AddCarryWideningOdd, AddHighNarrowingEven, AddHighNarrowingOdd, AddPairwise, AddPairwiseWideningAndAdd, AddRotateComplex, AddRoundedHighNarrowingEven, AddRoundedHighNarrowingOdd, AddSaturate, AddSaturateRotateComplex, AddSaturateWithSignedAddend, AddSaturateWithUnsignedAddend, AddWideningEven, AddWideningEvenOdd, AddWideningOdd, BitwiseClearXor, BitwiseSelect, BitwiseSelectLeftInverted, BitwiseSelectRightInverted, ConvertToDoubleOdd, ConvertToSingleEvenRoundToOdd, DotProductRotateComplex, DotProductRotateComplexBySelectedIndex, FusedAddHalving, FusedAddRoundedHalving, FusedSubtractHalving, InterleavingXorEvenOdd, InterleavingXorOddEven, Log2, MaxNumberPairwise, MaxPairwise, MinNumberPairwise, MinPairwise, MultiplyAddBySelectedScalar, MultiplyAddRotateComplex, MultiplyAddRotateComplexBySelectedScalar, MultiplyAddRoundedDoublingSaturateHighRotateComplex, MultiplyAddRoundedDoublingSaturateHighRotateComplexBySelectedScalar, MultiplyBySelectedScalar, MultiplyBySelectedScalarWideningEven, MultiplyBySelectedScalarWideningEvenAndAdd, MultiplyBySelectedScalarWideningEvenAndSubtract, MultiplyBySelectedScalarWideningOdd, MultiplyBySelectedScalarWideningOddAndAdd, MultiplyBySelectedScalarWideningOddAndSubtract, MultiplyDoublingBySelectedScalarSaturateHigh, MultiplyDoublingSaturateHigh, MultiplyDoublingWideningAndAddSaturateEven, MultiplyDoublingWideningAndAddSaturateEvenOdd, MultiplyDoublingWideningAndAddSaturateOdd, MultiplyDoublingWideningAndSubtractSaturateEven, MultiplyDoublingWideningAndSubtractSaturateEvenOdd, MultiplyDoublingWideningAndSubtractSaturateOdd, MultiplyDoublingWideningBySelectedScalarAndAddSaturateEven, MultiplyDoublingWideningBySelectedScalarAndAddSaturateOdd, MultiplyDoublingWideningBySelectedScalarAndSubtractSaturateEven, MultiplyDoublingWideningBySelectedScalarAndSubtractSaturateOdd, MultiplyDoublingWideningSaturateEven, MultiplyDoublingWideningSaturateEvenBySelectedScalar, MultiplyDoublingWideningSaturateOdd, MultiplyDoublingWideningSaturateOddBySelectedScalar, MultiplyRoundedDoublingBySelectedScalarSaturateHigh, MultiplyRoundedDoublingSaturateAndAddHigh, MultiplyRoundedDoublingSaturateAndSubtractHigh, MultiplyRoundedDoublingSaturateBySelectedScalarAndAddHigh, MultiplyRoundedDoublingSaturateBySelectedScalarAndSubtractHigh, MultiplyRoundedDoublingSaturateHigh, MultiplySubtractBySelectedScalar, MultiplyWideningEven, MultiplyWideningEvenAndAdd, MultiplyWideningEvenAndSubtract, MultiplyWideningOdd, MultiplyWideningOddAndAdd, MultiplyWideningOddAndSubtract, NegateSaturate, PolynomialMultiply, PolynomialMultiplyWideningEven, PolynomialMultiplyWideningOdd, ReciprocalEstimate, ReciprocalSqrtEstimate, ShiftArithmeticRounded, ShiftArithmeticRoundedSaturate, ShiftArithmeticSaturate, ShiftLeftAndInsert, ShiftLeftLogicalSaturate, ShiftLeftLogicalSaturateUnsigned, ShiftLeftLogicalWideningEven, ShiftLeftLogicalWideningOdd, ShiftLogicalRounded, ShiftLogicalRoundedSaturate, ShiftRightAndInsert, ShiftRightArithmeticAdd, ShiftRightArithmeticNarrowingSaturateEven, ShiftRightArithmeticNarrowingSaturateOdd, ShiftRightArithmeticNarrowingSaturateUnsignedEven, ShiftRightArithmeticNarrowingSaturateUnsignedOdd, ShiftRightArithmeticRounded, ShiftRightArithmeticRoundedAdd, ShiftRightArithmeticRoundedNarrowingSaturateEven, ShiftRightArithmeticRoundedNarrowingSaturateOdd, ShiftRightArithmeticRoundedNarrowingSaturateUnsignedEven, ShiftRightArithmeticRoundedNarrowingSaturateUnsignedOdd, ShiftRightLogicalAdd, ShiftRightLogicalNarrowingEven, ShiftRightLogicalNarrowingOdd, ShiftRightLogicalRounded, ShiftRightLogicalRoundedAdd, ShiftRightLogicalRoundedNarrowingEven, ShiftRightLogicalRoundedNarrowingOdd, ShiftRightLogicalRoundedNarrowingSaturateEven, ShiftRightLogicalRoundedNarrowingSaturateOdd, SubtractBorrowWideningEven, SubtractBorrowWideningOdd, SubtractHighNarrowingEven, SubtractHighNarrowingOdd, SubtractRoundedHighNarrowingEven, SubtractRoundedHighNarrowingOdd, SubtractSaturate, SubtractWideningEven, SubtractWideningEvenOdd, SubtractWideningOdd, SubtractWideningOddEven, VectorTableLookup, VectorTableLookupExtension, Xor, XorRotateRight |
| `SveMaskPattern` |  |
| `SvePrefetchType` |  |
| `Sve` | Abs, AbsoluteCompareGreaterThan, AbsoluteCompareGreaterThanOrEqual, AbsoluteCompareLessThan, AbsoluteCompareLessThanOrEqual, AbsoluteDifference, Add, AddAcross, AddRotateComplex, AddSaturate, AddSequentialAcross, And, AndAcross, BitwiseClear, BooleanNot, Compact, CompareEqual, CompareGreaterThan, CompareGreaterThanOrEqual, CompareLessThan, CompareLessThanOrEqual, CompareNotEqualTo, CompareUnordered, Compute16BitAddresses, Compute32BitAddresses, Compute64BitAddresses, Compute8BitAddresses, ConditionalExtractAfterLastActiveElement, ConditionalExtractAfterLastActiveElementAndReplicate, ConditionalExtractLastActiveElement, ConditionalExtractLastActiveElementAndReplicate, ConditionalSelect, ConvertToDouble, ConvertToInt32, ConvertToInt64, ConvertToSingle, ConvertToUInt32, ConvertToUInt64, Count16BitElements, Count32BitElements, Count64BitElements, Count8BitElements, CreateBreakAfterMask, CreateBreakAfterPropagateMask, CreateBreakBeforeMask, CreateBreakBeforePropagateMask, CreateBreakPropagateMask, CreateFalseMaskByte, CreateFalseMaskDouble, CreateFalseMaskInt16, CreateFalseMaskInt32, CreateFalseMaskInt64, CreateFalseMaskSByte, CreateFalseMaskSingle, CreateFalseMaskUInt16, CreateFalseMaskUInt32, CreateFalseMaskUInt64, CreateMaskForFirstActiveElement, CreateMaskForNextActiveElement, CreateTrueMaskByte, CreateTrueMaskDouble, CreateTrueMaskInt16, CreateTrueMaskInt32, CreateTrueMaskInt64, CreateTrueMaskSByte, CreateTrueMaskSingle, CreateTrueMaskUInt16, CreateTrueMaskUInt32, CreateTrueMaskUInt64, CreateWhileLessThanMask16Bit, CreateWhileLessThanMask32Bit, CreateWhileLessThanMask64Bit, CreateWhileLessThanMask8Bit, CreateWhileLessThanOrEqualMask16Bit, CreateWhileLessThanOrEqualMask32Bit, CreateWhileLessThanOrEqualMask64Bit, CreateWhileLessThanOrEqualMask8Bit, Divide, DotProduct, DotProductBySelectedScalar, DuplicateSelectedScalarToVector, ExtractAfterLastActiveElement, ExtractAfterLastActiveElementScalar, ExtractLastActiveElement, ExtractLastActiveElementScalar, ExtractVector, FloatingPointExponentialAccelerator, FusedMultiplyAdd, FusedMultiplyAddBySelectedScalar, FusedMultiplyAddNegated, FusedMultiplySubtract, FusedMultiplySubtractBySelectedScalar, FusedMultiplySubtractNegated, GatherPrefetch16Bit, GatherPrefetch32Bit, GatherPrefetch64Bit, GatherPrefetch8Bit, GatherVector, GatherVectorByteZeroExtend, GatherVectorByteZeroExtendFirstFaulting, GatherVectorFirstFaulting, GatherVectorInt16SignExtend, GatherVectorInt16SignExtendFirstFaulting, GatherVectorInt16WithByteOffsetsSignExtend, GatherVectorInt16WithByteOffsetsSignExtendFirstFaulting, GatherVectorInt32SignExtend, GatherVectorInt32SignExtendFirstFaulting, GatherVectorInt32WithByteOffsetsSignExtend, GatherVectorInt32WithByteOffsetsSignExtendFirstFaulting, GatherVectorSByteSignExtend, GatherVectorSByteSignExtendFirstFaulting, GatherVectorUInt16WithByteOffsetsZeroExtend, GatherVectorUInt16WithByteOffsetsZeroExtendFirstFaulting, GatherVectorUInt16ZeroExtend, GatherVectorUInt16ZeroExtendFirstFaulting, GatherVectorUInt32WithByteOffsetsZeroExtend, GatherVectorUInt32WithByteOffsetsZeroExtendFirstFaulting, GatherVectorUInt32ZeroExtend, GatherVectorUInt32ZeroExtendFirstFaulting, GatherVectorWithByteOffsetFirstFaulting, GatherVectorWithByteOffsets, GetActiveElementCount, GetFfrByte, GetFfrInt16, GetFfrInt32, GetFfrInt64, GetFfrSByte, GetFfrUInt16, GetFfrUInt32, GetFfrUInt64, InsertIntoShiftedVector, LeadingSignCount, LeadingZeroCount, Load2xVectorAndUnzip, Load3xVectorAndUnzip, Load4xVectorAndUnzip, LoadVector, LoadVector128AndReplicateToVector, LoadVectorByteNonFaultingZeroExtendToInt16, LoadVectorByteNonFaultingZeroExtendToInt32, LoadVectorByteNonFaultingZeroExtendToInt64, LoadVectorByteNonFaultingZeroExtendToUInt16, LoadVectorByteNonFaultingZeroExtendToUInt32, LoadVectorByteNonFaultingZeroExtendToUInt64, LoadVectorByteZeroExtendFirstFaulting, LoadVectorByteZeroExtendToInt16, LoadVectorByteZeroExtendToInt32, LoadVectorByteZeroExtendToInt64, LoadVectorByteZeroExtendToUInt16, LoadVectorByteZeroExtendToUInt32, LoadVectorByteZeroExtendToUInt64, LoadVectorFirstFaulting, LoadVectorInt16NonFaultingSignExtendToInt32, LoadVectorInt16NonFaultingSignExtendToInt64, LoadVectorInt16NonFaultingSignExtendToUInt32, LoadVectorInt16NonFaultingSignExtendToUInt64, LoadVectorInt16SignExtendFirstFaulting, LoadVectorInt16SignExtendToInt32, LoadVectorInt16SignExtendToInt64, LoadVectorInt16SignExtendToUInt32, LoadVectorInt16SignExtendToUInt64, LoadVectorInt32NonFaultingSignExtendToInt64, LoadVectorInt32NonFaultingSignExtendToUInt64, LoadVectorInt32SignExtendFirstFaulting, LoadVectorInt32SignExtendToInt64, LoadVectorInt32SignExtendToUInt64, LoadVectorNonFaulting, LoadVectorNonTemporal, LoadVectorSByteNonFaultingSignExtendToInt16, LoadVectorSByteNonFaultingSignExtendToInt32, LoadVectorSByteNonFaultingSignExtendToInt64, LoadVectorSByteNonFaultingSignExtendToUInt16, LoadVectorSByteNonFaultingSignExtendToUInt32, LoadVectorSByteNonFaultingSignExtendToUInt64, LoadVectorSByteSignExtendFirstFaulting, LoadVectorSByteSignExtendToInt16, LoadVectorSByteSignExtendToInt32, LoadVectorSByteSignExtendToInt64, LoadVectorSByteSignExtendToUInt16, LoadVectorSByteSignExtendToUInt32, LoadVectorSByteSignExtendToUInt64, LoadVectorUInt16NonFaultingZeroExtendToInt32, LoadVectorUInt16NonFaultingZeroExtendToInt64, LoadVectorUInt16NonFaultingZeroExtendToUInt32, LoadVectorUInt16NonFaultingZeroExtendToUInt64, LoadVectorUInt16ZeroExtendFirstFaulting, LoadVectorUInt16ZeroExtendToInt32, LoadVectorUInt16ZeroExtendToInt64, LoadVectorUInt16ZeroExtendToUInt32, LoadVectorUInt16ZeroExtendToUInt64, LoadVectorUInt32NonFaultingZeroExtendToInt64, LoadVectorUInt32NonFaultingZeroExtendToUInt64, LoadVectorUInt32ZeroExtendFirstFaulting, LoadVectorUInt32ZeroExtendToInt64, LoadVectorUInt32ZeroExtendToUInt64, Max, MaxAcross, MaxNumber, MaxNumberAcross, Min, MinAcross, MinNumber, MinNumberAcross, Multiply, MultiplyAdd, MultiplyAddRotateComplex, MultiplyAddRotateComplexBySelectedScalar, MultiplyBySelectedScalar, MultiplyExtended, MultiplySubtract, Negate, Not, Or, OrAcross, PopCount, Prefetch16Bit, Prefetch32Bit, Prefetch64Bit, Prefetch8Bit, ReciprocalEstimate, ReciprocalExponent, ReciprocalSqrtEstimate, ReciprocalSqrtStep, ReciprocalStep, ReverseBits, ReverseElement, ReverseElement16, ReverseElement32, ReverseElement8, RoundAwayFromZero, RoundToNearest, RoundToNegativeInfinity, RoundToPositiveInfinity, RoundToZero, SaturatingDecrementBy16BitElementCount, SaturatingDecrementBy32BitElementCount, SaturatingDecrementBy64BitElementCount, SaturatingDecrementBy8BitElementCount, SaturatingDecrementByActiveElementCount, SaturatingIncrementBy16BitElementCount, SaturatingIncrementBy32BitElementCount, SaturatingIncrementBy64BitElementCount, SaturatingIncrementBy8BitElementCount, SaturatingIncrementByActiveElementCount, Scale, Scatter, Scatter16BitNarrowing, Scatter16BitWithByteOffsetsNarrowing, Scatter32BitNarrowing, Scatter32BitWithByteOffsetsNarrowing, Scatter8BitNarrowing, Scatter8BitWithByteOffsetsNarrowing, ScatterWithByteOffsets, SetFfr, ShiftLeftLogical, ShiftRightArithmetic, ShiftRightArithmeticForDivide, ShiftRightLogical, SignExtend16, SignExtend32, SignExtend8, SignExtendWideningLower, SignExtendWideningUpper, Splice, Sqrt, StoreAndZip, StoreNarrowing, StoreNonTemporal, Subtract, SubtractSaturate, TestAnyTrue, TestFirstTrue, TestLastTrue, TransposeEven, TransposeOdd, TrigonometricMultiplyAddCoefficient, TrigonometricSelectCoefficient, TrigonometricStartingValue, UnzipEven, UnzipOdd, VectorTableLookup, Xor, XorAcross, ZeroExtend16, ZeroExtend32, ZeroExtend8, ZeroExtendWideningLower, ZeroExtendWideningUpper, ZipHigh, ZipLow |

## System.Runtime.Intrinsics.Wasm

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.wasm?view=net-10.0)

| Тип | Методы |
|---|---|
| `PackedSimd` | Abs, Add, AddPairwiseWidening, AddSaturate, AllTrue, And, AndNot, AnyTrue, AverageRounded, Bitmask, BitwiseSelect, Ceiling, CompareEqual, CompareGreaterThan, CompareGreaterThanOrEqual, CompareLessThan, CompareLessThanOrEqual, CompareNotEqual, ConvertNarrowingSaturateSigned, ConvertNarrowingSaturateUnsigned, ConvertToDoubleLower, ConvertToInt32Saturate, ConvertToSingle, ConvertToUInt32Saturate, Divide, Dot, ExtractScalar, Floor, LoadScalarAndInsert, LoadScalarAndSplatVector128, LoadScalarVector128, LoadVector128, LoadWideningVector128, Max, Min, Multiply, MultiplyRoundedSaturateQ15, MultiplyWideningLower, MultiplyWideningUpper, Negate, Not, Or, PopCount, PseudoMax, PseudoMin, ReplaceScalar, RoundToNearest, ShiftLeft, ShiftRightArithmetic, ShiftRightLogical, SignExtendWideningLower, SignExtendWideningUpper, Splat, Sqrt, Store, StoreSelectedScalar, Subtract, SubtractSaturate, Swizzle, Truncate, Xor, ZeroExtendWideningLower, ZeroExtendWideningUpper |

## System.Runtime.Intrinsics.X86

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.x86?view=net-10.0)

| Тип | Методы |
|---|---|
| `Aes.X64` |  |
| `Aes` | Decrypt, DecryptLast, Encrypt, EncryptLast, InverseMixColumns, KeygenAssist |
| `Avx.X64` |  |
| `Avx10v1.V512.X64` |  |
| `Avx10v1.V512` | And, AndNot, BroadcastPairScalarToVector512, BroadcastVector128ToVector512, BroadcastVector256ToVector512, Classify, Compress, CompressStore, ConvertToVector256Single, ConvertToVector512Double, ConvertToVector512Int64, ConvertToVector512Int64WithTruncation, ConvertToVector512UInt64, ConvertToVector512UInt64WithTruncation, DetectConflicts, Expand, ExpandLoad, ExtractVector128, ExtractVector256, InsertVector128, InsertVector256, LeadingZeroCount, MoveMask, MultiShift, MultiplyLow, Or, PermuteVar64x8, PermuteVar64x8x2, Range, Reduce, Xor |
| `Avx10v1.X64` | ConvertScalarToVector128Double, ConvertScalarToVector128Single, ConvertToInt64, ConvertToUInt64, ConvertToUInt64WithTruncation |
| `Avx10v1` | Abs, AddScalar, AlignRight32, AlignRight64, BlendVariable, BroadcastPairScalarToVector128, BroadcastPairScalarToVector256, Classify, ClassifyScalar, Compare, CompareEqual, CompareGreaterThan, CompareGreaterThanOrEqual, CompareLessThan, CompareLessThanOrEqual, CompareNotEqual, CompareNotGreaterThan, CompareNotGreaterThanOrEqual, CompareNotLessThan, CompareNotLessThanOrEqual, CompareOrdered, CompareUnordered, Compress, CompressStore, ConvertScalarToVector128Double, ConvertScalarToVector128Single, ConvertToInt32, ConvertToUInt32, ConvertToUInt32WithTruncation, ConvertToVector128Byte, ConvertToVector128ByteWithSaturation, ConvertToVector128Double, ConvertToVector128Int16, ConvertToVector128Int16WithSaturation, ConvertToVector128Int32, ConvertToVector128Int32WithSaturation, ConvertToVector128Int64, ConvertToVector128Int64WithTruncation, ConvertToVector128SByte, ConvertToVector128SByteWithSaturation, ConvertToVector128Single, ConvertToVector128UInt16, ConvertToVector128UInt16WithSaturation, ConvertToVector128UInt32, ConvertToVector128UInt32WithSaturation, ConvertToVector128UInt32WithTruncation, ConvertToVector128UInt64, ConvertToVector128UInt64WithTruncation, ConvertToVector256Double, ConvertToVector256Int64, ConvertToVector256Int64WithTruncation, ConvertToVector256Single, ConvertToVector256UInt32, ConvertToVector256UInt32WithTruncation, ConvertToVector256UInt64, ConvertToVector256UInt64WithTruncation, DetectConflicts, DivideScalar, Expand, ExpandLoad, Fixup, FixupScalar, FusedMultiplyAddNegatedScalar, FusedMultiplyAddScalar, FusedMultiplySubtractNegatedScalar, FusedMultiplySubtractScalar, GetExponent, GetExponentScalar, GetMantissa, GetMantissaScalar, LeadingZeroCount, MaskLoad, MaskLoadAligned, MaskStore, MaskStoreAligned, Max, Min, MoveMask, MultiShift, MultiplyLow, MultiplyScalar, PermuteVar16x16, PermuteVar16x16x2, PermuteVar16x8, PermuteVar16x8x2, PermuteVar2x64x2, PermuteVar32x8, PermuteVar32x8x2, PermuteVar4x32x2, PermuteVar4x64, PermuteVar4x64x2, PermuteVar8x16, PermuteVar8x16x2, PermuteVar8x32x2, Range, RangeScalar, Reciprocal14, Reciprocal14Scalar, ReciprocalSqrt14, ReciprocalSqrt14Scalar, Reduce, ReduceScalar, RotateLeft, RotateLeftVariable, RotateRight, RotateRightVariable, RoundScale, RoundScaleScalar, Scale, ScaleScalar, ShiftLeftLogicalVariable, ShiftRightArithmetic, ShiftRightArithmeticVariable, ShiftRightLogicalVariable, Shuffle2x128, SqrtScalar, SubtractScalar, SumAbsoluteDifferencesInBlock32, TernaryLogic |
| `Avx10v2.V512.X64` |  |
| `Avx10v2.V512` | ConvertToByteWithSaturationAndZeroExtendToInt32, ConvertToByteWithTruncatedSaturationAndZeroExtendToInt32, ConvertToSByteWithSaturationAndZeroExtendToInt32, ConvertToSByteWithTruncatedSaturationAndZeroExtendToInt32, MinMax, MultipleSumAbsoluteDifferences |
| `Avx10v2.X64` |  |
| `Avx10v2` | ConvertToByteWithSaturationAndZeroExtendToInt32, ConvertToByteWithTruncatedSaturationAndZeroExtendToInt32, ConvertToSByteWithSaturationAndZeroExtendToInt32, ConvertToSByteWithTruncatedSaturationAndZeroExtendToInt32, MinMax, MinMaxScalar, MoveScalar, StoreScalar |
| `Avx2.X64` |  |
| `Avx2` | Abs, Add, AddSaturate, AlignRight, And, AndNot, Average, Blend, BlendVariable, BroadcastScalarToVector128, BroadcastScalarToVector256, BroadcastVector128ToVector256, CompareEqual, CompareGreaterThan, ConvertToInt32, ConvertToUInt32, ConvertToVector256Int16, ConvertToVector256Int32, ConvertToVector256Int64, ExtractVector128, GatherMaskVector128, GatherMaskVector256, GatherVector128, GatherVector256, HorizontalAdd, HorizontalAddSaturate, HorizontalSubtract, HorizontalSubtractSaturate, InsertVector128, LoadAlignedVector256NonTemporal, MaskLoad, MaskStore, Max, Min, MoveMask, MultipleSumAbsoluteDifferences, Multiply, MultiplyAddAdjacent, MultiplyHigh, MultiplyHighRoundScale, MultiplyLow, Or, PackSignedSaturate, PackUnsignedSaturate, Permute2x128, Permute4x64, PermuteVar8x32, ShiftLeftLogical, ShiftLeftLogical128BitLane, ShiftLeftLogicalVariable, ShiftRightArithmetic, ShiftRightArithmeticVariable, ShiftRightLogical, ShiftRightLogical128BitLane, ShiftRightLogicalVariable, Shuffle, ShuffleHigh, ShuffleLow, Sign, Subtract, SubtractSaturate, SumAbsoluteDifferences, UnpackHigh, UnpackLow, Xor |
| `Avx512BW.VL` | BlendVariable, CompareEqual, CompareGreaterThan, CompareGreaterThanOrEqual, CompareLessThan, CompareLessThanOrEqual, CompareNotEqual, ConvertToVector128Byte, ConvertToVector128ByteWithSaturation, ConvertToVector128SByte, ConvertToVector128SByteWithSaturation, MaskLoad, MaskStore, PermuteVar16x16, PermuteVar16x16x2, PermuteVar8x16, PermuteVar8x16x2, ShiftLeftLogicalVariable, ShiftRightArithmeticVariable, ShiftRightLogicalVariable, SumAbsoluteDifferencesInBlock32 |
| `Avx512BW.X64` |  |
| `Avx512BW` | Abs, Add, AddSaturate, AlignRight, Average, BlendVariable, BroadcastScalarToVector512, CompareEqual, CompareGreaterThan, CompareGreaterThanOrEqual, CompareLessThan, CompareLessThanOrEqual, CompareNotEqual, ConvertToVector256Byte, ConvertToVector256ByteWithSaturation, ConvertToVector256SByte, ConvertToVector256SByteWithSaturation, ConvertToVector512Int16, ConvertToVector512UInt16, LoadVector512, MaskLoad, MaskStore, Max, Min, MoveMask, MultiplyAddAdjacent, MultiplyHigh, MultiplyHighRoundScale, MultiplyLow, PackSignedSaturate, PackUnsignedSaturate, PermuteVar32x16, PermuteVar32x16x2, ShiftLeftLogical, ShiftLeftLogical128BitLane, ShiftLeftLogicalVariable, ShiftRightArithmetic, ShiftRightArithmeticVariable, ShiftRightLogical, ShiftRightLogical128BitLane, ShiftRightLogicalVariable, Shuffle, ShuffleHigh, ShuffleLow, Store, Subtract, SubtractSaturate, SumAbsoluteDifferences, SumAbsoluteDifferencesInBlock32, UnpackHigh, UnpackLow |
| `Avx512CD.VL` | DetectConflicts, LeadingZeroCount |
| `Avx512CD.X64` |  |
| `Avx512CD` | DetectConflicts, LeadingZeroCount |
| `Avx512DQ.VL` | BroadcastPairScalarToVector128, BroadcastPairScalarToVector256, Classify, ConvertToVector128Double, ConvertToVector128Int64, ConvertToVector128Int64WithTruncation, ConvertToVector128Single, ConvertToVector128UInt64, ConvertToVector128UInt64WithTruncation, ConvertToVector256Double, ConvertToVector256Int64, ConvertToVector256Int64WithTruncation, ConvertToVector256UInt64, ConvertToVector256UInt64WithTruncation, MultiplyLow, Range, Reduce |
| `Avx512DQ.X64` |  |
| `Avx512DQ` | And, AndNot, BroadcastPairScalarToVector512, BroadcastVector128ToVector512, BroadcastVector256ToVector512, Classify, ClassifyScalar, ConvertToVector256Single, ConvertToVector512Double, ConvertToVector512Int64, ConvertToVector512Int64WithTruncation, ConvertToVector512UInt64, ConvertToVector512UInt64WithTruncation, ExtractVector128, ExtractVector256, InsertVector128, InsertVector256, MoveMask, MultiplyLow, Or, Range, RangeScalar, Reduce, ReduceScalar, Xor |
| `Avx512F.VL` | Abs, AlignRight32, AlignRight64, BlendVariable, Compare, CompareEqual, CompareGreaterThan, CompareGreaterThanOrEqual, CompareLessThan, CompareLessThanOrEqual, CompareNotEqual, CompareNotGreaterThan, CompareNotGreaterThanOrEqual, CompareNotLessThan, CompareNotLessThanOrEqual, CompareOrdered, CompareUnordered, Compress, CompressStore, ConvertToVector128Byte, ConvertToVector128ByteWithSaturation, ConvertToVector128Double, ConvertToVector128Int16, ConvertToVector128Int16WithSaturation, ConvertToVector128Int32, ConvertToVector128Int32WithSaturation, ConvertToVector128SByte, ConvertToVector128SByteWithSaturation, ConvertToVector128Single, ConvertToVector128UInt16, ConvertToVector128UInt16WithSaturation, ConvertToVector128UInt32, ConvertToVector128UInt32WithSaturation, ConvertToVector128UInt32WithTruncation, ConvertToVector256Double, ConvertToVector256Single, ConvertToVector256UInt32, ConvertToVector256UInt32WithTruncation, Expand, ExpandLoad, Fixup, GetExponent, GetMantissa, MaskLoad, MaskLoadAligned, MaskStore, MaskStoreAligned, Max, Min, PermuteVar2x64x2, PermuteVar4x32x2, PermuteVar4x64, PermuteVar4x64x2, PermuteVar8x32x2, Reciprocal14, ReciprocalSqrt14, RotateLeft, RotateLeftVariable, RotateRight, RotateRightVariable, RoundScale, Scale, ShiftRightArithmetic, ShiftRightArithmeticVariable, Shuffle2x128, TernaryLogic |
| `Avx512F.X64` | ConvertScalarToVector128Double, ConvertScalarToVector128Single, ConvertToInt64, ConvertToUInt64, ConvertToUInt64WithTruncation |
| `Avx512F` | Abs, Add, AddScalar, AlignRight32, AlignRight64, And, AndNot, BlendVariable, BroadcastScalarToVector512, BroadcastVector128ToVector512, BroadcastVector256ToVector512, Compare, CompareEqual, CompareGreaterThan, CompareGreaterThanOrEqual, CompareLessThan, CompareLessThanOrEqual, CompareNotEqual, CompareNotGreaterThan, CompareNotGreaterThanOrEqual, CompareNotLessThan, CompareNotLessThanOrEqual, CompareOrdered, CompareUnordered, Compress, CompressStore, ConvertScalarToVector128Double, ConvertScalarToVector128Single, ConvertToInt32, ConvertToUInt32, ConvertToUInt32WithTruncation, ConvertToVector128Byte, ConvertToVector128ByteWithSaturation, ConvertToVector128Int16, ConvertToVector128Int16WithSaturation, ConvertToVector128SByte, ConvertToVector128SByteWithSaturation, ConvertToVector128UInt16, ConvertToVector128UInt16WithSaturation, ConvertToVector256Int16, ConvertToVector256Int16WithSaturation, ConvertToVector256Int32, ConvertToVector256Int32WithSaturation, ConvertToVector256Int32WithTruncation, ConvertToVector256Single, ConvertToVector256UInt16, ConvertToVector256UInt16WithSaturation, ConvertToVector256UInt32, ConvertToVector256UInt32WithSaturation, ConvertToVector256UInt32WithTruncation, ConvertToVector512Double, ConvertToVector512Int32, ConvertToVector512Int32WithTruncation, ConvertToVector512Int64, ConvertToVector512Single, ConvertToVector512UInt32, ConvertToVector512UInt32WithTruncation, ConvertToVector512UInt64, Divide, DivideScalar, DuplicateEvenIndexed, DuplicateOddIndexed, Expand, ExpandLoad, ExtractVector128, ExtractVector256, Fixup, FixupScalar, FusedMultiplyAdd, FusedMultiplyAddNegated, FusedMultiplyAddNegatedScalar, FusedMultiplyAddScalar, FusedMultiplyAddSubtract, FusedMultiplySubtract, FusedMultiplySubtractAdd, FusedMultiplySubtractNegated, FusedMultiplySubtractNegatedScalar, FusedMultiplySubtractScalar, GetExponent, GetExponentScalar, GetMantissa, GetMantissaScalar, InsertVector128, InsertVector256, LoadAlignedVector512, LoadAlignedVector512NonTemporal, LoadVector512, MaskLoad, MaskLoadAligned, MaskStore, MaskStoreAligned, Max, Min, MoveMask, Multiply, MultiplyLow, MultiplyScalar, Or, Permute2x64, Permute4x32, Permute4x64, PermuteVar16x32, PermuteVar16x32x2, PermuteVar2x64, PermuteVar4x32, PermuteVar8x64, PermuteVar8x64x2, Reciprocal14, Reciprocal14Scalar, ReciprocalSqrt14, ReciprocalSqrt14Scalar, RotateLeft, RotateLeftVariable, RotateRight, RotateRightVariable, RoundScale, RoundScaleScalar, Scale, ScaleScalar, ShiftLeftLogical, ShiftLeftLogicalVariable, ShiftRightArithmetic, ShiftRightArithmeticVariable, ShiftRightLogical, ShiftRightLogicalVariable, Shuffle, Shuffle4x128, Sqrt, SqrtScalar, Store, StoreAligned, StoreAlignedNonTemporal, Subtract, SubtractScalar, TernaryLogic, UnpackHigh, UnpackLow, Xor |
| `Avx512Vbmi.VL` | MultiShift, PermuteVar16x8, PermuteVar16x8x2, PermuteVar32x8, PermuteVar32x8x2 |
| `Avx512Vbmi.X64` |  |
| `Avx512Vbmi2.VL` | Compress, CompressStore, Expand, ExpandLoad |
| `Avx512Vbmi2.X64` |  |
| `Avx512Vbmi2` | Compress, CompressStore, Expand, ExpandLoad |
| `Avx512Vbmi` | MultiShift, PermuteVar64x8, PermuteVar64x8x2 |
| `AvxVnni.X64` |  |
| `AvxVnniInt16.V512` | MultiplyWideningAndAdd, MultiplyWideningAndAddSaturate |
| `AvxVnniInt16.X64` |  |
| `AvxVnniInt16` | MultiplyWideningAndAdd, MultiplyWideningAndAddSaturate |
| `AvxVnniInt8.V512` | MultiplyWideningAndAdd, MultiplyWideningAndAddSaturate |
| `AvxVnniInt8.X64` |  |
| `AvxVnniInt8` | MultiplyWideningAndAdd, MultiplyWideningAndAddSaturate |
| `AvxVnni` | MultiplyWideningAndAdd, MultiplyWideningAndAddSaturate |
| `Avx` | Add, AddSubtract, And, AndNot, Blend, BlendVariable, BroadcastScalarToVector128, BroadcastScalarToVector256, BroadcastVector128ToVector256, Ceiling, Compare, CompareEqual, CompareGreaterThan, CompareGreaterThanOrEqual, CompareLessThan, CompareLessThanOrEqual, CompareNotEqual, CompareNotGreaterThan, CompareNotGreaterThanOrEqual, CompareNotLessThan, CompareNotLessThanOrEqual, CompareOrdered, CompareScalar, CompareUnordered, ConvertToVector128Int32, ConvertToVector128Int32WithTruncation, ConvertToVector128Single, ConvertToVector256Double, ConvertToVector256Int32, ConvertToVector256Int32WithTruncation, ConvertToVector256Single, Divide, DotProduct, DuplicateEvenIndexed, DuplicateOddIndexed, ExtractVector128, Floor, HorizontalAdd, HorizontalSubtract, InsertVector128, LoadAlignedVector256, LoadDquVector256, LoadVector256, MaskLoad, MaskStore, Max, Min, MoveMask, Multiply, Or, Permute, Permute2x128, PermuteVar, Reciprocal, ReciprocalSqrt, RoundCurrentDirection, RoundToNearestInteger, RoundToNegativeInfinity, RoundToPositiveInfinity, RoundToZero, Shuffle, Sqrt, Store, StoreAligned, StoreAlignedNonTemporal, Subtract, TestC, TestNotZAndNotC, TestZ, UnpackHigh, UnpackLow, Xor |
| `Bmi1.X64` | AndNot, BitFieldExtract, ExtractLowestSetBit, GetMaskUpToLowestSetBit, ResetLowestSetBit, TrailingZeroCount |
| `Bmi1` | AndNot, BitFieldExtract, ExtractLowestSetBit, GetMaskUpToLowestSetBit, ResetLowestSetBit, TrailingZeroCount |
| `Bmi2.X64` | MultiplyNoFlags, ParallelBitDeposit, ParallelBitExtract, ZeroHighBits |
| `Bmi2` | MultiplyNoFlags, ParallelBitDeposit, ParallelBitExtract, ZeroHighBits |
| `FloatComparisonMode` |  |
| `FloatRoundingMode` |  |
| `Fma.X64` |  |
| `Fma` | MultiplyAdd, MultiplyAddNegated, MultiplyAddNegatedScalar, MultiplyAddScalar, MultiplyAddSubtract, MultiplySubtract, MultiplySubtractAdd, MultiplySubtractNegated, MultiplySubtractNegatedScalar, MultiplySubtractScalar |
| `Gfni.V256` | GaloisFieldAffineTransform, GaloisFieldAffineTransformInverse, GaloisFieldMultiply |
| `Gfni.V512` | GaloisFieldAffineTransform, GaloisFieldAffineTransformInverse, GaloisFieldMultiply |
| `Gfni.X64` |  |
| `Gfni` | GaloisFieldAffineTransform, GaloisFieldAffineTransformInverse, GaloisFieldMultiply |
| `Lzcnt.X64` | LeadingZeroCount |
| `Lzcnt` | LeadingZeroCount |
| `Pclmulqdq.V256` | CarrylessMultiply |
| `Pclmulqdq.V512` | CarrylessMultiply |
| `Pclmulqdq.X64` |  |
| `Pclmulqdq` | CarrylessMultiply |
| `Popcnt.X64` | PopCount |
| `Popcnt` | PopCount |
| `Sse.X64` | ConvertScalarToVector128Single, ConvertToInt64, ConvertToInt64WithTruncation |
| `Sse2.X64` | ConvertScalarToVector128Double, ConvertScalarToVector128Int64, ConvertScalarToVector128UInt64, ConvertToInt64, ConvertToInt64WithTruncation, ConvertToUInt64, StoreNonTemporal |
| `Sse2` | Add, AddSaturate, AddScalar, And, AndNot, Average, CompareEqual, CompareGreaterThan, CompareGreaterThanOrEqual, CompareLessThan, CompareLessThanOrEqual, CompareNotEqual, CompareNotGreaterThan, CompareNotGreaterThanOrEqual, CompareNotLessThan, CompareNotLessThanOrEqual, CompareOrdered, CompareScalarEqual, CompareScalarGreaterThan, CompareScalarGreaterThanOrEqual, CompareScalarLessThan, CompareScalarLessThanOrEqual, CompareScalarNotEqual, CompareScalarNotGreaterThan, CompareScalarNotGreaterThanOrEqual, CompareScalarNotLessThan, CompareScalarNotLessThanOrEqual, CompareScalarOrdered, CompareScalarOrderedEqual, CompareScalarOrderedGreaterThan, CompareScalarOrderedGreaterThanOrEqual, CompareScalarOrderedLessThan, CompareScalarOrderedLessThanOrEqual, CompareScalarOrderedNotEqual, CompareScalarUnordered, CompareScalarUnorderedEqual, CompareScalarUnorderedGreaterThan, CompareScalarUnorderedGreaterThanOrEqual, CompareScalarUnorderedLessThan, CompareScalarUnorderedLessThanOrEqual, CompareScalarUnorderedNotEqual, CompareUnordered, ConvertScalarToVector128Double, ConvertScalarToVector128Int32, ConvertScalarToVector128Single, ConvertScalarToVector128UInt32, ConvertToInt32, ConvertToInt32WithTruncation, ConvertToUInt32, ConvertToVector128Double, ConvertToVector128Int32, ConvertToVector128Int32WithTruncation, ConvertToVector128Single, Divide, DivideScalar, Extract, Insert, LoadAlignedVector128, LoadFence, LoadHigh, LoadLow, LoadScalarVector128, LoadVector128, MaskMove, Max, MaxScalar, MemoryFence, Min, MinScalar, MoveMask, MoveScalar, Multiply, MultiplyAddAdjacent, MultiplyHigh, MultiplyLow, MultiplyScalar, Or, PackSignedSaturate, PackUnsignedSaturate, ShiftLeftLogical, ShiftLeftLogical128BitLane, ShiftRightArithmetic, ShiftRightLogical, ShiftRightLogical128BitLane, Shuffle, ShuffleHigh, ShuffleLow, Sqrt, SqrtScalar, Store, StoreAligned, StoreAlignedNonTemporal, StoreHigh, StoreLow, StoreNonTemporal, StoreScalar, Subtract, SubtractSaturate, SubtractScalar, SumAbsoluteDifferences, UnpackHigh, UnpackLow, Xor |
| `Sse3.X64` |  |
| `Sse3` | AddSubtract, HorizontalAdd, HorizontalSubtract, LoadAndDuplicateToVector128, LoadDquVector128, MoveAndDuplicate, MoveHighAndDuplicate, MoveLowAndDuplicate |
| `Sse41.X64` | Extract, Insert |
| `Sse41` | Blend, BlendVariable, Ceiling, CeilingScalar, CompareEqual, ConvertToVector128Int16, ConvertToVector128Int32, ConvertToVector128Int64, DotProduct, Extract, Floor, FloorScalar, Insert, LoadAlignedVector128NonTemporal, Max, Min, MinHorizontal, MultipleSumAbsoluteDifferences, Multiply, MultiplyLow, PackUnsignedSaturate, RoundCurrentDirection, RoundCurrentDirectionScalar, RoundToNearestInteger, RoundToNearestIntegerScalar, RoundToNegativeInfinity, RoundToNegativeInfinityScalar, RoundToPositiveInfinity, RoundToPositiveInfinityScalar, RoundToZero, RoundToZeroScalar, TestC, TestNotZAndNotC, TestZ |
| `Sse42.X64` | Crc32 |
| `Sse42` | CompareGreaterThan, Crc32 |
| `Sse` | Add, AddScalar, And, AndNot, CompareEqual, CompareGreaterThan, CompareGreaterThanOrEqual, CompareLessThan, CompareLessThanOrEqual, CompareNotEqual, CompareNotGreaterThan, CompareNotGreaterThanOrEqual, CompareNotLessThan, CompareNotLessThanOrEqual, CompareOrdered, CompareScalarEqual, CompareScalarGreaterThan, CompareScalarGreaterThanOrEqual, CompareScalarLessThan, CompareScalarLessThanOrEqual, CompareScalarNotEqual, CompareScalarNotGreaterThan, CompareScalarNotGreaterThanOrEqual, CompareScalarNotLessThan, CompareScalarNotLessThanOrEqual, CompareScalarOrdered, CompareScalarOrderedEqual, CompareScalarOrderedGreaterThan, CompareScalarOrderedGreaterThanOrEqual, CompareScalarOrderedLessThan, CompareScalarOrderedLessThanOrEqual, CompareScalarOrderedNotEqual, CompareScalarUnordered, CompareScalarUnorderedEqual, CompareScalarUnorderedGreaterThan, CompareScalarUnorderedGreaterThanOrEqual, CompareScalarUnorderedLessThan, CompareScalarUnorderedLessThanOrEqual, CompareScalarUnorderedNotEqual, CompareUnordered, ConvertScalarToVector128Single, ConvertToInt32, ConvertToInt32WithTruncation, Divide, DivideScalar, LoadAlignedVector128, LoadHigh, LoadLow, LoadScalarVector128, LoadVector128, Max, MaxScalar, Min, MinScalar, MoveHighToLow, MoveLowToHigh, MoveMask, MoveScalar, Multiply, MultiplyScalar, Or, Prefetch0, Prefetch1, Prefetch2, PrefetchNonTemporal, Reciprocal, ReciprocalScalar, ReciprocalSqrt, ReciprocalSqrtScalar, Shuffle, Sqrt, SqrtScalar, Store, StoreAligned, StoreAlignedNonTemporal, StoreFence, StoreHigh, StoreLow, StoreScalar, Subtract, SubtractScalar, UnpackHigh, UnpackLow, Xor |
| `Ssse3.X64` |  |
| `Ssse3` | Abs, AlignRight, HorizontalAdd, HorizontalAddSaturate, HorizontalSubtract, HorizontalSubtractSaturate, MultiplyAddAdjacent, MultiplyHighRoundScale, Shuffle, Sign |
| `X86Base.X64` | DivRem |
| `X86Base` | CpuId, DivRem, Pause |
| `X86Serialize.X64` |  |
| `X86Serialize` | Serialize |

## System.Runtime.Loader

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.runtime.loader?view=net-10.0)

| Тип | Методы |
|---|---|
| `AssemblyDependencyResolver` | ResolveAssemblyToPath, ResolveUnmanagedDllToPath |
| `AssemblyLoadContext.ContextualReflectionScope` | Dispose |
| `AssemblyLoadContext` | EnterContextualReflection, GetAssemblyName, GetLoadContext, LoadFromAssemblyName, LoadFromAssemblyPath, LoadFromNativeImagePath, LoadFromStream, SetProfileOptimizationRoot, StartProfileOptimization, ToString, Unload |

## System.Runtime.Remoting

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.runtime.remoting?view=net-10.0)

| Тип | Методы |
|---|---|
| `ObjectHandle` | Unwrap |

## System.Runtime.Serialization

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.runtime.serialization?view=net-10.0)

| Тип | Методы |
|---|---|
| `CollectionDataContractAttribute` |  |
| `ContractNamespaceAttribute` |  |
| `DataContractAttribute` |  |
| `DataContractResolver` | ResolveName, TryResolveType |
| `DataContractSerializerExtensions` | GetSerializationSurrogateProvider, SetSerializationSurrogateProvider |
| `DataContractSerializerSettings` |  |
| `DataContractSerializer` | IsStartObject, ReadObject, WriteEndObject, WriteObject, WriteObjectContent, WriteStartObject |
| `DataMemberAttribute` |  |
| `DateTimeFormat` |  |
| `EmitTypeInformation` |  |
| `EnumMemberAttribute` |  |
| `ExportOptions` |  |
| `ExtensionDataObject` |  |
| `FormatterConverter` | Convert, ToBoolean, ToByte, ToChar, ToDateTime, ToDecimal, ToDouble, ToInt16, ToInt32, ToInt64, ToSByte, ToSingle, ToString, ToUInt16, ToUInt32, ToUInt64 |
| `FormatterServices` | CheckTypeSecurity, GetObjectData, GetSafeUninitializedObject, GetSerializableMembers, GetSurrogateForCyclicalReference, GetTypeFromAssembly, GetUninitializedObject, PopulateObjectMembers |
| `Formatter` | Deserialize, Serialize |
| `IDeserializationCallback` | OnDeserialization |
| `IExtensibleDataObject` |  |
| `IFormatterConverter` | Convert, ToBoolean, ToByte, ToChar, ToDateTime, ToDecimal, ToDouble, ToInt16, ToInt32, ToInt64, ToSByte, ToSingle, ToString, ToUInt16, ToUInt32, ToUInt64 |
| `IFormatter` | Deserialize, Serialize |
| `IObjectReference` | GetRealObject |
| `ISafeSerializationData` | CompleteDeserialization |
| `ISerializable` | GetObjectData |
| `ISerializationSurrogateProvider2` | GetCustomDataToExport, GetKnownCustomDataTypes, GetReferencedTypeOnImport |
| `ISerializationSurrogateProvider` | GetDeserializedObject, GetObjectToSerialize, GetSurrogateType |
| `ISerializationSurrogate` | GetObjectData, SetObjectData |
| `ISurrogateSelector` | ChainSelector, GetNextSelector, GetSurrogate |
| `IgnoreDataMemberAttribute` |  |
| `InvalidDataContractException` |  |
| `KnownTypeAttribute` |  |
| `ObjectIDGenerator` | GetId, HasId |
| `ObjectManager` | DoFixups, GetObject, RaiseDeserializationEvent, RaiseOnDeserializingEvent, RecordArrayElementFixup, RecordDelayedFixup, RecordFixup, RegisterObject |
| `OnDeserializedAttribute` |  |
| `OnDeserializingAttribute` |  |
| `OnSerializedAttribute` |  |
| `OnSerializingAttribute` |  |
| `OptionalFieldAttribute` |  |
| `SafeSerializationEventArgs` | AddSerializedState |
| `SerializationBinder` | BindToName, BindToType |
| `SerializationEntry` |  |
| `SerializationException` |  |
| `SerializationInfoEnumerator` | MoveNext, Reset |
| `SerializationInfo` | AddValue, GetBoolean, GetByte, GetChar, GetDateTime, GetDecimal, GetDouble, GetEnumerator, GetInt16, GetInt32, GetInt64, GetSByte, GetSingle, GetString, GetUInt16, GetUInt32, GetUInt64, GetValue, SetType |
| `SerializationObjectManager` | RaiseOnSerializedEvent, RegisterObject |
| `StreamingContextStates` |  |
| `StreamingContext` | Equals, GetHashCode |
| `SurrogateSelector` | AddSurrogate, ChainSelector, GetNextSelector, GetSurrogate, RemoveSurrogate |
| `XPathQueryGenerator` | CreateFromDataContractSerializer |
| `XmlObjectSerializer` | IsStartObject, ReadObject, WriteEndObject, WriteObject, WriteObjectContent, WriteStartObject |
| `XmlSerializableServices` | AddDefaultSchema, ReadNodes, WriteNodes |
| `XsdDataContractExporter` | CanExport, Export, GetRootElementName, GetSchemaType, GetSchemaTypeName |

## System.Runtime.Serialization.DataContracts

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.runtime.serialization.datacontracts?view=net-10.0)

| Тип | Методы |
|---|---|
| `DataContractSet` | GetDataContract, GetReferencedType, ImportSchemaSet |
| `DataContract` | Equals, GetArrayTypeName, GetBuiltInDataContract, GetHashCode, GetXmlName, IsDictionaryLike |
| `DataMember` |  |
| `XmlDataContract` |  |

## System.Runtime.Serialization.Formatters

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.runtime.serialization.formatters?view=net-10.0)

| Тип | Методы |
|---|---|
| `FormatterAssemblyStyle` |  |
| `FormatterTypeStyle` |  |
| `IFieldInfo` |  |
| `TypeFilterLevel` |  |

## System.Runtime.Serialization.Formatters.Binary

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.runtime.serialization.formatters.binary?view=net-10.0)

| Тип | Методы |
|---|---|
| `BinaryFormatter` | Deserialize, Serialize |

## System.Runtime.Serialization.Json

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.runtime.serialization.json?view=net-10.0)

| Тип | Методы |
|---|---|
| `DataContractJsonSerializerSettings` |  |
| `DataContractJsonSerializer` | GetSerializationSurrogateProvider, IsStartObject, ReadObject, SetSerializationSurrogateProvider, WriteEndObject, WriteObject, WriteObjectContent, WriteStartObject |
| `IXmlJsonReaderInitializer` | SetInput |
| `IXmlJsonWriterInitializer` | SetOutput |
| `JsonReaderWriterFactory` | CreateJsonReader, CreateJsonWriter |

## System.Runtime.Versioning

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.runtime.versioning?view=net-10.0)

| Тип | Методы |
|---|---|
| `ComponentGuaranteesAttribute` |  |
| `ComponentGuaranteesOptions` |  |
| `FrameworkName` | Equals, GetHashCode, ToString |
| `OSPlatformAttribute` |  |
| `ObsoletedOSPlatformAttribute` |  |
| `RequiresPreviewFeaturesAttribute` |  |
| `ResourceConsumptionAttribute` |  |
| `ResourceExposureAttribute` |  |
| `ResourceScope` |  |
| `SupportedOSPlatformAttribute` |  |
| `SupportedOSPlatformGuardAttribute` |  |
| `TargetFrameworkAttribute` |  |
| `TargetPlatformAttribute` |  |
| `UnsupportedOSPlatformAttribute` |  |
| `UnsupportedOSPlatformGuardAttribute` |  |
| `VersioningHelper` | MakeVersionSafeName |

## System.Security

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.security?view=net-10.0)

| Тип | Методы |
|---|---|
| `AllowPartiallyTrustedCallersAttribute` |  |
| `IPermission` | Copy, Demand, Intersect, IsSubsetOf, Union |
| `ISecurityEncodable` | FromXml, ToXml |
| `IStackWalk` | Assert, Demand, Deny, PermitOnly |
| `PartialTrustVisibilityLevel` |  |
| `PermissionSet` | AddPermission, Assert, ContainsNonCodeAccessPermissions, ConvertPermissionSet, Copy, CopyTo, Demand, Deny, Equals, FromXml, GetEnumerator, GetHashCode, GetPermission, Intersect, IsEmpty, IsSubsetOf, IsUnrestricted, PermitOnly, RemovePermission, RevertAssert, SetPermission, ToString, ToXml, Union |
| `SecureStringMarshal` | SecureStringToCoTaskMemAnsi, SecureStringToCoTaskMemUnicode, SecureStringToGlobalAllocAnsi, SecureStringToGlobalAllocUnicode |
| `SecureString` | AppendChar, Clear, Copy, Dispose, InsertAt, IsReadOnly, MakeReadOnly, RemoveAt, SetAt |
| `SecurityCriticalAttribute` |  |
| `SecurityCriticalScope` |  |
| `SecurityElement` | AddAttribute, AddChild, Attribute, Copy, Equal, Escape, FromString, IsValidAttributeName, IsValidAttributeValue, IsValidTag, IsValidText, SearchForChildByTag, SearchForTextOfTag, ToString |
| `SecurityException` | GetObjectData, ToString |
| `SecurityRuleSet` |  |
| `SecurityRulesAttribute` |  |
| `SecuritySafeCriticalAttribute` |  |
| `SecurityTransparentAttribute` |  |
| `SecurityTreatAsSafeAttribute` |  |
| `SuppressUnmanagedCodeSecurityAttribute` |  |
| `UnverifiableCodeAttribute` |  |
| `VerificationException` |  |

## System.Security.AccessControl

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.security.accesscontrol?view=net-10.0)

| Тип | Методы |
|---|---|
| `AccessControlActions` |  |
| `AccessControlModification` |  |
| `AccessControlSections` |  |
| `AccessControlType` |  |
| `AccessRule<T>` |  |
| `AccessRule` |  |
| `AceEnumerator` | MoveNext, Reset |
| `AceFlags` |  |
| `AceQualifier` |  |
| `AceType` |  |
| `AuditFlags` |  |
| `AuditRule<T>` |  |
| `AuditRule` |  |
| `AuthorizationRuleCollection` | AddRule, CopyTo |
| `AuthorizationRule` |  |
| `CommonAce` | GetBinaryForm, MaxOpaqueLength |
| `CommonAcl` | GetBinaryForm, Purge, RemoveInheritedAces |
| `CommonObjectSecurity` | GetAccessRules, GetAuditRules |
| `CommonSecurityDescriptor` | AddDiscretionaryAcl, AddSystemAcl, PurgeAccessControl, PurgeAudit, SetDiscretionaryAclProtection, SetSystemAclProtection |
| `CompoundAceType` |  |
| `CompoundAce` | GetBinaryForm |
| `ControlFlags` |  |
| `CustomAce` | GetBinaryForm, GetOpaque, SetOpaque |
| `DirectoryObjectSecurity` | AccessRuleFactory, AuditRuleFactory, GetAccessRules, GetAuditRules |
| `DirectorySecurity` |  |
| `DiscretionaryAcl` | AddAccess, RemoveAccess, RemoveAccessSpecific, SetAccess |
| `EventWaitHandleAccessRule` |  |
| `EventWaitHandleAuditRule` |  |
| `EventWaitHandleRights` |  |
| `EventWaitHandleSecurity` | AccessRuleFactory, AddAccessRule, AddAuditRule, AuditRuleFactory, RemoveAccessRule, RemoveAccessRuleAll, RemoveAccessRuleSpecific, RemoveAuditRule, RemoveAuditRuleAll, RemoveAuditRuleSpecific, ResetAccessRule, SetAccessRule, SetAuditRule |
| `FileSecurity` |  |
| `FileSystemAccessRule` |  |
| `FileSystemAuditRule` |  |
| `FileSystemRights` |  |
| `FileSystemSecurity` | AccessRuleFactory, AddAccessRule, AddAuditRule, AuditRuleFactory, RemoveAccessRule, RemoveAccessRuleAll, RemoveAccessRuleSpecific, RemoveAuditRule, RemoveAuditRuleAll, RemoveAuditRuleSpecific, ResetAccessRule, SetAccessRule, SetAuditRule |
| `GenericAce` | Copy, CreateFromBinaryForm, Equals, GetBinaryForm, GetHashCode |
| `GenericAcl` | CopyTo, GetBinaryForm, GetEnumerator |
| `GenericSecurityDescriptor` | GetBinaryForm, GetSddlForm, IsSddlConversionSupported |
| `InheritanceFlags` |  |
| `KnownAce` |  |
| `MutexAccessRule` |  |
| `MutexAuditRule` |  |
| `MutexRights` |  |
| `MutexSecurity` | AccessRuleFactory, AddAccessRule, AddAuditRule, AuditRuleFactory, RemoveAccessRule, RemoveAccessRuleAll, RemoveAccessRuleSpecific, RemoveAuditRule, RemoveAuditRuleAll, RemoveAuditRuleSpecific, ResetAccessRule, SetAccessRule, SetAuditRule |
| `NativeObjectSecurity` |  |
| `ObjectAccessRule` |  |
| `ObjectAceFlags` |  |
| `ObjectAce` | GetBinaryForm, MaxOpaqueLength |
| `ObjectAuditRule` |  |
| `ObjectSecurity<T>` | AccessRuleFactory, AddAccessRule, AddAuditRule, AuditRuleFactory, RemoveAccessRule, RemoveAccessRuleAll, RemoveAccessRuleSpecific, RemoveAuditRule, RemoveAuditRuleAll, RemoveAuditRuleSpecific, ResetAccessRule, SetAccessRule, SetAuditRule |
| `ObjectSecurity` | AccessRuleFactory, AuditRuleFactory, GetGroup, GetOwner, GetSecurityDescriptorBinaryForm, GetSecurityDescriptorSddlForm, IsSddlConversionSupported, ModifyAccessRule, ModifyAuditRule, PurgeAccessRules, PurgeAuditRules, SetAccessRuleProtection, SetAuditRuleProtection, SetGroup, SetOwner, SetSecurityDescriptorBinaryForm, SetSecurityDescriptorSddlForm |
| `PrivilegeNotHeldException` | GetObjectData |
| `PropagationFlags` |  |
| `QualifiedAce` | GetOpaque, SetOpaque |
| `RawAcl` | GetBinaryForm, InsertAce, RemoveAce |
| `RawSecurityDescriptor` | SetFlags |
| `RegistryAccessRule` |  |
| `RegistryAuditRule` |  |
| `RegistryRights` |  |
| `RegistrySecurity` | AccessRuleFactory, AddAccessRule, AddAuditRule, AuditRuleFactory, RemoveAccessRule, RemoveAccessRuleAll, RemoveAccessRuleSpecific, RemoveAuditRule, RemoveAuditRuleAll, RemoveAuditRuleSpecific, ResetAccessRule, SetAccessRule, SetAuditRule |
| `ResourceType` |  |
| `SecurityInfos` |  |
| `SemaphoreAccessRule` |  |
| `SemaphoreAuditRule` |  |
| `SemaphoreRights` |  |
| `SemaphoreSecurity` | AccessRuleFactory, AddAccessRule, AddAuditRule, AuditRuleFactory, RemoveAccessRule, RemoveAccessRuleAll, RemoveAccessRuleSpecific, RemoveAuditRule, RemoveAuditRuleAll, RemoveAuditRuleSpecific, ResetAccessRule, SetAccessRule, SetAuditRule |
| `SystemAcl` | AddAudit, RemoveAudit, RemoveAuditSpecific, SetAudit |

## System.Security.Authentication

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.security.authentication?view=net-10.0)

| Тип | Методы |
|---|---|
| `AuthenticationException` |  |
| `CipherAlgorithmType` |  |
| `ExchangeAlgorithmType` |  |
| `HashAlgorithmType` |  |
| `InvalidCredentialException` |  |
| `SslProtocols` |  |

## System.Security.Authentication.ExtendedProtection

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.security.authentication.extendedprotection?view=net-10.0)

| Тип | Методы |
|---|---|
| `ChannelBindingKind` |  |
| `ChannelBinding` |  |
| `ExtendedProtectionPolicyTypeConverter` | CanConvertTo, ConvertTo |
| `ExtendedProtectionPolicy` | ToString |
| `PolicyEnforcement` |  |
| `ProtectionScenario` |  |
| `ServiceNameCollection` | Contains, Merge |

## System.Security.Claims

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.security.claims?view=net-10.0)

| Тип | Методы |
|---|---|
| `ClaimTypes` |  |
| `ClaimValueTypes` |  |
| `Claim` | Clone, ToString, WriteTo |
| `ClaimsIdentity` | AddClaim, AddClaims, Clone, FindAll, FindFirst, HasClaim, RemoveClaim, TryRemoveClaim, WriteTo |
| `ClaimsPrincipal` | AddIdentities, AddIdentity, Clone, FindAll, FindFirst, HasClaim, IsInRole, WriteTo |

## System.Security.Cryptography

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.security.cryptography?view=net-10.0)

| Тип | Методы |
|---|---|
| `AesCcm` | Decrypt, Dispose, Encrypt |
| `AesCng` | CreateDecryptor, CreateEncryptor, GenerateIV, GenerateKey |
| `AesCryptoServiceProvider` | CreateDecryptor, CreateEncryptor, GenerateIV, GenerateKey |
| `AesGcm` | Decrypt, Dispose, Encrypt |
| `AesManaged` | CreateDecryptor, CreateEncryptor, GenerateIV, GenerateKey |
| `Aes` | Create, DecryptKeyWrapPadded, EncryptKeyWrapPadded, GetKeyWrapPaddedLength, TryDecryptKeyWrapPadded |
| `AsnEncodedDataCollection` | Add, CopyTo, GetEnumerator, Remove |
| `AsnEncodedDataEnumerator` | MoveNext, Reset |
| `AsnEncodedData` | CopyFrom, Format |
| `AsymmetricAlgorithm` | Clear, Create, Dispose, ExportEncryptedPkcs8PrivateKey, ExportEncryptedPkcs8PrivateKeyPem, ExportPkcs8PrivateKey, ExportPkcs8PrivateKeyPem, ExportSubjectPublicKeyInfo, ExportSubjectPublicKeyInfoPem, FromXmlString, ImportEncryptedPkcs8PrivateKey, ImportFromEncryptedPem, ImportFromPem, ImportPkcs8PrivateKey, ImportSubjectPublicKeyInfo, ToXmlString, TryExportEncryptedPkcs8PrivateKey, TryExportEncryptedPkcs8PrivateKeyPem, TryExportPkcs8PrivateKey, TryExportPkcs8PrivateKeyPem, TryExportSubjectPublicKeyInfo, TryExportSubjectPublicKeyInfoPem |
| `AsymmetricKeyExchangeDeformatter` | DecryptKeyExchange, SetKey |
| `AsymmetricKeyExchangeFormatter` | CreateKeyExchange, SetKey |
| `AsymmetricSignatureDeformatter` | SetHashAlgorithm, SetKey, VerifySignature |
| `AsymmetricSignatureFormatter` | CreateSignature, SetHashAlgorithm, SetKey |
| `AuthenticationTagMismatchException` |  |
| `ChaCha20Poly1305` | Decrypt, Dispose, Encrypt |
| `CipherMode` |  |
| `CngAlgorithmGroup` | Equals, GetHashCode, ToString |
| `CngAlgorithm` | Equals, GetHashCode, ToString |
| `CngExportPolicies` |  |
| `CngKeyBlobFormat` | Equals, GetHashCode, ToString |
| `CngKeyCreationOptions` |  |
| `CngKeyCreationParameters` |  |
| `CngKeyHandleOpenOptions` |  |
| `CngKeyOpenOptions` |  |
| `CngKeyUsages` |  |
| `CngKey` | Create, Delete, Dispose, Exists, Export, GetProperty, HasProperty, Import, Open, SetProperty |
| `CngPropertyCollection` |  |
| `CngPropertyOptions` |  |
| `CngProperty` | Equals, GetHashCode, GetValue |
| `CngProvider` | Equals, GetHashCode, ToString |
| `CngUIPolicy` |  |
| `CngUIProtectionLevels` |  |
| `CompositeMLDsaAlgorithm` | Equals, GetHashCode, ToString |
| `CompositeMLDsaCng` | GetKey |
| `CompositeMLDsa` | Dispose, ExportCompositeMLDsaPrivateKey, ExportCompositeMLDsaPublicKey, ExportEncryptedPkcs8PrivateKey, ExportEncryptedPkcs8PrivateKeyPem, ExportPkcs8PrivateKey, ExportPkcs8PrivateKeyPem, ExportSubjectPublicKeyInfo, ExportSubjectPublicKeyInfoPem, GenerateKey, ImportCompositeMLDsaPrivateKey, ImportCompositeMLDsaPublicKey, ImportEncryptedPkcs8PrivateKey, ImportFromEncryptedPem, ImportFromPem, ImportPkcs8PrivateKey, ImportSubjectPublicKeyInfo, IsAlgorithmSupported, SignData, TryExportCompositeMLDsaPrivateKey, TryExportCompositeMLDsaPublicKey, TryExportEncryptedPkcs8PrivateKey, TryExportPkcs8PrivateKey, TryExportSubjectPublicKeyInfo, VerifyData |
| `CryptoConfig` | AddAlgorithm, AddOID, CreateFromName, EncodeOID, MapNameToOID |
| `CryptoStreamMode` |  |
| `CryptoStream` | BeginRead, BeginWrite, Clear, CopyTo, CopyToAsync, DisposeAsync, EndRead, EndWrite, Flush, FlushAsync, FlushFinalBlock, FlushFinalBlockAsync, Read, ReadAsync, ReadByte, Seek, SetLength, Write, WriteAsync, WriteByte |
| `CryptographicException` |  |
| `CryptographicOperations` | FixedTimeEquals, HashData, HashDataAsync, HmacData, HmacDataAsync, TryHashData, TryHmacData, ZeroMemory |
| `CryptographicUnexpectedOperationException` |  |
| `CspKeyContainerInfo` |  |
| `CspParameters` |  |
| `CspProviderFlags` |  |
| `DESCryptoServiceProvider` | CreateDecryptor, CreateEncryptor, GenerateIV, GenerateKey |
| `DES` | Create, IsSemiWeakKey, IsWeakKey |
| `DSACng` | CreateSignature, ExportEncryptedPkcs8PrivateKey, ExportParameters, ImportEncryptedPkcs8PrivateKey, ImportParameters, TryExportEncryptedPkcs8PrivateKey, TryExportPkcs8PrivateKey, VerifySignature |
| `DSACryptoServiceProvider` | CreateSignature, ExportCspBlob, ExportParameters, ImportCspBlob, ImportEncryptedPkcs8PrivateKey, ImportParameters, SignData, SignHash, VerifyData, VerifyHash, VerifySignature |
| `DSAOpenSsl` | CreateSignature, DuplicateKeyHandle, ExportParameters, ImportParameters, VerifySignature |
| `DSAParameters` |  |
| `DSASignatureDeformatter` | SetHashAlgorithm, SetKey, VerifySignature |
| `DSASignatureFormat` |  |
| `DSASignatureFormatter` | CreateSignature, SetHashAlgorithm, SetKey |
| `DSA` | Create, CreateSignature, ExportParameters, FromXmlString, GetMaxSignatureSize, ImportEncryptedPkcs8PrivateKey, ImportFromEncryptedPem, ImportFromPem, ImportParameters, ImportPkcs8PrivateKey, ImportSubjectPublicKeyInfo, SignData, ToXmlString, TryCreateSignature, TryExportEncryptedPkcs8PrivateKey, TryExportPkcs8PrivateKey, TryExportSubjectPublicKeyInfo, TrySignData, VerifyData, VerifySignature |
| `DeriveBytes` | Dispose, GetBytes, Reset |
| `ECAlgorithm` | ExportECPrivateKey, ExportECPrivateKeyPem, ExportExplicitParameters, ExportParameters, GenerateKey, ImportECPrivateKey, ImportEncryptedPkcs8PrivateKey, ImportFromEncryptedPem, ImportFromPem, ImportParameters, ImportPkcs8PrivateKey, ImportSubjectPublicKeyInfo, TryExportECPrivateKey, TryExportECPrivateKeyPem, TryExportEncryptedPkcs8PrivateKey, TryExportPkcs8PrivateKey, TryExportSubjectPublicKeyInfo |
| `ECCurve.ECCurveType` |  |
| `ECCurve.NamedCurves` |  |
| `ECCurve` | CreateFromFriendlyName, CreateFromOid, CreateFromValue, Validate |
| `ECDiffieHellmanCngPublicKey` | ExportExplicitParameters, ExportParameters, FromByteArray, FromXmlString, Import, ToXmlString |
| `ECDiffieHellmanCng` | DeriveKeyFromHash, DeriveKeyFromHmac, DeriveKeyMaterial, DeriveKeyTls, DeriveSecretAgreementHandle, ExportEncryptedPkcs8PrivateKey, ExportExplicitParameters, ExportParameters, FromXmlString, GenerateKey, ImportEncryptedPkcs8PrivateKey, ImportParameters, ImportPkcs8PrivateKey, ToXmlString, TryExportEncryptedPkcs8PrivateKey, TryExportPkcs8PrivateKey |
| `ECDiffieHellmanKeyDerivationFunction` |  |
| `ECDiffieHellmanOpenSsl` | DuplicateKeyHandle, ExportParameters, ImportParameters |
| `ECDiffieHellmanPublicKey` | Dispose, ExportExplicitParameters, ExportParameters, ExportSubjectPublicKeyInfo, ToByteArray, ToXmlString, TryExportSubjectPublicKeyInfo |
| `ECDiffieHellman` | Create, DeriveKeyFromHash, DeriveKeyFromHmac, DeriveKeyMaterial, DeriveKeyTls, DeriveRawSecretAgreement, FromXmlString, ToXmlString |
| `ECDsaCng` | ExportEncryptedPkcs8PrivateKey, ExportExplicitParameters, ExportParameters, FromXmlString, GenerateKey, ImportEncryptedPkcs8PrivateKey, ImportParameters, ImportPkcs8PrivateKey, SignData, SignHash, ToXmlString, TryExportEncryptedPkcs8PrivateKey, TryExportPkcs8PrivateKey, TrySignHash, VerifyData, VerifyHash |
| `ECDsaOpenSsl` | DuplicateKeyHandle, SignHash, VerifyHash |
| `ECDsa` | Create, FromXmlString, GetMaxSignatureSize, SignData, SignHash, ToXmlString, TrySignData, TrySignHash, VerifyData, VerifyHash |
| `ECKeyXmlFormat` |  |
| `ECParameters` | Validate |
| `ECPoint` |  |
| `FromBase64TransformMode` |  |
| `FromBase64Transform` | Clear, Dispose, TransformBlock, TransformFinalBlock |
| `HKDF` | DeriveKey, Expand, Extract |
| `HMACMD5` | HashData, HashDataAsync, Initialize, TryHashData |
| `HMACSHA1` | HashData, HashDataAsync, Initialize, TryHashData |
| `HMACSHA256` | HashData, HashDataAsync, Initialize, TryHashData |
| `HMACSHA384` | HashData, HashDataAsync, Initialize, TryHashData |
| `HMACSHA3_256` | HashData, HashDataAsync, Initialize, TryHashData |
| `HMACSHA3_384` | HashData, HashDataAsync, Initialize, TryHashData |
| `HMACSHA3_512` | HashData, HashDataAsync, Initialize, TryHashData |
| `HMACSHA512` | HashData, HashDataAsync, Initialize, TryHashData |
| `HMAC` | Create, Initialize |
| `HashAlgorithmName` | Equals, FromOid, GetHashCode, ToString, TryFromOid |
| `HashAlgorithm` | Clear, ComputeHash, ComputeHashAsync, Create, Dispose, Initialize, TransformBlock, TransformFinalBlock, TryComputeHash |
| `ICryptoTransform` | TransformBlock, TransformFinalBlock |
| `ICspAsymmetricAlgorithm` | ExportCspBlob, ImportCspBlob |
| `IncrementalHash` | AppendData, Clone, CreateHMAC, CreateHash, Dispose, GetCurrentHash, GetHashAndReset, TryGetCurrentHash, TryGetHashAndReset |
| `KeyNumber` |  |
| `KeySizes` |  |
| `KeyedHashAlgorithm` | Create |
| `Kmac128` | AppendData, Clone, Dispose, GetCurrentHash, GetHashAndReset, HashData, HashDataAsync |
| `Kmac256` | AppendData, Clone, Dispose, GetCurrentHash, GetHashAndReset, HashData, HashDataAsync |
| `KmacXof128` | AppendData, Clone, Dispose, GetCurrentHash, GetHashAndReset, HashData, HashDataAsync |
| `KmacXof256` | AppendData, Clone, Dispose, GetCurrentHash, GetHashAndReset, HashData, HashDataAsync |
| `MD5CryptoServiceProvider` | Initialize |
| `MD5` | Create, HashData, HashDataAsync, TryHashData |
| `MLDsaAlgorithm` | Equals, GetHashCode, ToString |
| `MLDsaCng` | GetKey |
| `MLDsaOpenSsl` | DuplicateKeyHandle |
| `MLDsa` | Dispose, ExportEncryptedPkcs8PrivateKey, ExportEncryptedPkcs8PrivateKeyPem, ExportMLDsaPrivateKey, ExportMLDsaPrivateSeed, ExportMLDsaPublicKey, ExportPkcs8PrivateKey, ExportPkcs8PrivateKeyPem, ExportSubjectPublicKeyInfo, ExportSubjectPublicKeyInfoPem, GenerateKey, ImportEncryptedPkcs8PrivateKey, ImportFromEncryptedPem, ImportFromPem, ImportMLDsaPrivateKey, ImportMLDsaPrivateSeed, ImportMLDsaPublicKey, ImportPkcs8PrivateKey, ImportSubjectPublicKeyInfo, SignData, SignMu, SignPreHash, TryExportEncryptedPkcs8PrivateKey, TryExportPkcs8PrivateKey, TryExportSubjectPublicKeyInfo, VerifyData, VerifyMu, VerifyPreHash |
| `MLKemAlgorithm` | Equals, GetHashCode, ToString |
| `MLKemCng` | GetKey |
| `MLKemOpenSsl` | DuplicateKeyHandle |
| `MLKem` | Decapsulate, Dispose, Encapsulate, ExportDecapsulationKey, ExportEncapsulationKey, ExportEncryptedPkcs8PrivateKey, ExportEncryptedPkcs8PrivateKeyPem, ExportPkcs8PrivateKey, ExportPkcs8PrivateKeyPem, ExportPrivateSeed, ExportSubjectPublicKeyInfo, ExportSubjectPublicKeyInfoPem, GenerateKey, ImportDecapsulationKey, ImportEncapsulationKey, ImportEncryptedPkcs8PrivateKey, ImportFromEncryptedPem, ImportFromPem, ImportPkcs8PrivateKey, ImportPrivateSeed, ImportSubjectPublicKeyInfo, TryExportEncryptedPkcs8PrivateKey, TryExportPkcs8PrivateKey, TryExportSubjectPublicKeyInfo |
| `MaskGenerationMethod` | GenerateMask |
| `OidCollection` | Add, CopyTo, GetEnumerator |
| `OidEnumerator` | MoveNext, Reset |
| `OidGroup` |  |
| `Oid` | FromFriendlyName, FromOidValue |
| `PKCS1MaskGenerationMethod` | GenerateMask |
| `PaddingMode` |  |
| `PasswordDeriveBytes` | CryptDeriveKey, GetBytes, Reset |
| `PbeEncryptionAlgorithm` |  |
| `PbeParameters` |  |
| `PemEncoding` | Find, FindUtf8, GetEncodedSize, TryFind, TryFindUtf8, TryWrite, TryWriteUtf8, Write, WriteString, WriteUtf8 |
| `PemFields` |  |
| `RC2CryptoServiceProvider` | CreateDecryptor, CreateEncryptor, GenerateIV, GenerateKey |
| `RC2` | Create |
| `RNGCryptoServiceProvider` | GetBytes, GetNonZeroBytes |
| `RSACng` | Decrypt, Encrypt, ExportEncryptedPkcs8PrivateKey, ExportParameters, ImportEncryptedPkcs8PrivateKey, ImportParameters, ImportPkcs8PrivateKey, SignHash, TryDecrypt, TryEncrypt, TryExportEncryptedPkcs8PrivateKey, TryExportPkcs8PrivateKey, TrySignHash, VerifyHash |
| `RSACryptoServiceProvider` | Decrypt, DecryptValue, Encrypt, EncryptValue, ExportCspBlob, ExportParameters, ImportCspBlob, ImportEncryptedPkcs8PrivateKey, ImportParameters, SignData, SignHash, VerifyData, VerifyHash |
| `RSAEncryptionPaddingMode` |  |
| `RSAEncryptionPadding` | CreateOaep, Equals, GetHashCode, ToString |
| `RSAOAEPKeyExchangeDeformatter` | DecryptKeyExchange, SetKey |
| `RSAOAEPKeyExchangeFormatter` | CreateKeyExchange, SetKey |
| `RSAOpenSsl` | DuplicateKeyHandle, ExportParameters, ImportParameters |
| `RSAPKCS1KeyExchangeDeformatter` | DecryptKeyExchange, SetKey |
| `RSAPKCS1KeyExchangeFormatter` | CreateKeyExchange, SetKey |
| `RSAPKCS1SignatureDeformatter` | SetHashAlgorithm, SetKey, VerifySignature |
| `RSAPKCS1SignatureFormatter` | CreateSignature, SetHashAlgorithm, SetKey |
| `RSAParameters` |  |
| `RSASignaturePaddingMode` |  |
| `RSASignaturePadding` | Equals, GetHashCode, ToString |
| `RSA` | Create, Decrypt, DecryptValue, Encrypt, EncryptValue, ExportParameters, ExportRSAPrivateKey, ExportRSAPrivateKeyPem, ExportRSAPublicKey, ExportRSAPublicKeyPem, FromXmlString, GetMaxOutputSize, ImportEncryptedPkcs8PrivateKey, ImportFromEncryptedPem, ImportFromPem, ImportParameters, ImportPkcs8PrivateKey, ImportRSAPrivateKey, ImportRSAPublicKey, ImportSubjectPublicKeyInfo, SignData, SignHash, ToXmlString, TryDecrypt, TryEncrypt, TryExportEncryptedPkcs8PrivateKey, TryExportPkcs8PrivateKey, TryExportRSAPrivateKey, TryExportRSAPrivateKeyPem, TryExportRSAPublicKey, TryExportRSAPublicKeyPem, TryExportSubjectPublicKeyInfo, TrySignData, TrySignHash, VerifyData, VerifyHash |
| `RandomNumberGenerator` | Create, Dispose, Fill, GetBytes, GetHexString, GetInt32, GetItems, GetNonZeroBytes, GetString, Shuffle |
| `Rfc2898DeriveBytes` | CryptDeriveKey, GetBytes, Pbkdf2, Reset |
| `RijndaelManaged` | CreateDecryptor, CreateEncryptor, GenerateIV, GenerateKey |
| `Rijndael` | Create |
| `SHA1CryptoServiceProvider` | Initialize |
| `SHA1Managed` | Initialize |
| `SHA1` | Create, HashData, HashDataAsync, TryHashData |
| `SHA256CryptoServiceProvider` | Initialize |
| `SHA256Managed` | Initialize |
| `SHA256` | Create, HashData, HashDataAsync, TryHashData |
| `SHA384CryptoServiceProvider` | Initialize |
| `SHA384Managed` | Initialize |
| `SHA384` | Create, HashData, HashDataAsync, TryHashData |
| `SHA3_256` | Create, HashData, HashDataAsync, TryHashData |
| `SHA3_384` | Create, HashData, HashDataAsync, TryHashData |
| `SHA3_512` | Create, HashData, HashDataAsync, TryHashData |
| `SHA512CryptoServiceProvider` | Initialize |
| `SHA512Managed` | Initialize |
| `SHA512` | Create, HashData, HashDataAsync, TryHashData |
| `SP800108HmacCounterKdf` | DeriveBytes, DeriveKey, Dispose |
| `SafeEvpPKeyHandle` | DuplicateHandle, OpenKeyFromProvider, OpenPrivateKeyFromEngine, OpenPublicKeyFromEngine |
| `Shake128` | AppendData, Clone, Dispose, GetCurrentHash, GetHashAndReset, HashData, HashDataAsync, Read, Reset |
| `Shake256` | AppendData, Clone, Dispose, GetCurrentHash, GetHashAndReset, HashData, HashDataAsync, Read, Reset |
| `SignatureDescription` | CreateDeformatter, CreateDigest, CreateFormatter |
| `SlhDsaAlgorithm` | Equals, GetHashCode, ToString |
| `SlhDsaCng` | GetKey |
| `SlhDsaOpenSsl` | DuplicateKeyHandle |
| `SlhDsa` | Dispose, ExportEncryptedPkcs8PrivateKey, ExportEncryptedPkcs8PrivateKeyPem, ExportPkcs8PrivateKey, ExportPkcs8PrivateKeyPem, ExportSlhDsaPrivateKey, ExportSlhDsaPublicKey, ExportSubjectPublicKeyInfo, ExportSubjectPublicKeyInfoPem, GenerateKey, ImportEncryptedPkcs8PrivateKey, ImportFromEncryptedPem, ImportFromPem, ImportPkcs8PrivateKey, ImportSlhDsaPrivateKey, ImportSlhDsaPublicKey, ImportSubjectPublicKeyInfo, SignData, SignPreHash, TryExportEncryptedPkcs8PrivateKey, TryExportPkcs8PrivateKey, TryExportSubjectPublicKeyInfo, VerifyData, VerifyPreHash |
| `SymmetricAlgorithm` | Clear, Create, CreateDecryptor, CreateEncryptor, DecryptCbc, DecryptCfb, DecryptEcb, Dispose, EncryptCbc, EncryptCfb, EncryptEcb, GenerateIV, GenerateKey, GetCiphertextLengthCbc, GetCiphertextLengthCfb, GetCiphertextLengthEcb, SetKey, TryDecryptCbc, TryDecryptCfb, TryDecryptEcb, TryEncryptCbc, TryEncryptCfb, TryEncryptEcb, ValidKeySize |
| `ToBase64Transform` | Clear, Dispose, TransformBlock, TransformFinalBlock |
| `TripleDESCng` | CreateDecryptor, CreateEncryptor, GenerateIV, GenerateKey |
| `TripleDESCryptoServiceProvider` | CreateDecryptor, CreateEncryptor, GenerateIV, GenerateKey |
| `TripleDES` | Create, IsWeakKey |

## System.Security.Cryptography.X509Certificates

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.security.cryptography.x509certificates?view=net-10.0)

| Тип | Методы |
|---|---|
| `CertificateRequestLoadOptions` |  |
| `CertificateRequest` | Create, CreateSelfSigned, CreateSigningRequest, CreateSigningRequestPem, LoadSigningRequest, LoadSigningRequestPem |
| `CertificateRevocationListBuilder` | AddEntry, Build, BuildCrlDistributionPointExtension, Load, LoadPem, RemoveEntry |
| `DSACertificateExtensions` | CopyWithPrivateKey, GetDSAPrivateKey, GetDSAPublicKey |
| `ECDsaCertificateExtensions` | CopyWithPrivateKey, GetECDsaPrivateKey, GetECDsaPublicKey |
| `OpenFlags` |  |
| `Pkcs12ExportPbeParameters` |  |
| `Pkcs12LoadLimitExceededException` |  |
| `Pkcs12LoaderLimits` | MakeReadOnly |
| `PublicKey` | CreateFromSubjectPublicKeyInfo, ExportSubjectPublicKeyInfo, GetCompositeMLDsaPublicKey, GetDSAPublicKey, GetECDiffieHellmanPublicKey, GetECDsaPublicKey, GetMLDsaPublicKey, GetMLKemPublicKey, GetRSAPublicKey, GetSlhDsaPublicKey, TryExportSubjectPublicKeyInfo |
| `RSACertificateExtensions` | CopyWithPrivateKey, GetRSAPrivateKey, GetRSAPublicKey |
| `StoreLocation` |  |
| `StoreName` |  |
| `SubjectAlternativeNameBuilder` | AddDnsName, AddEmailAddress, AddIpAddress, AddUri, AddUserPrincipalName, Build |
| `X500DistinguishedNameBuilder` | Add, AddCommonName, AddCountryOrRegion, AddDomainComponent, AddEmailAddress, AddLocalityName, AddOrganizationName, AddOrganizationalUnitName, AddStateOrProvinceName, Build |
| `X500DistinguishedNameFlags` |  |
| `X500DistinguishedName` | Decode, EnumerateRelativeDistinguishedNames, Format |
| `X500RelativeDistinguishedName` | GetSingleElementType, GetSingleElementValue |
| `X509AuthorityInformationAccessExtension` | CopyFrom, EnumerateCAIssuersUris, EnumerateOcspUris, EnumerateUris |
| `X509AuthorityKeyIdentifierExtension` | CopyFrom, Create, CreateFromCertificate, CreateFromIssuerNameAndSerialNumber, CreateFromSubjectKeyIdentifier |
| `X509BasicConstraintsExtension` | CopyFrom, CreateForCertificateAuthority, CreateForEndEntity |
| `X509Certificate2Collection` | Add, AddRange, Contains, Export, ExportCertificatePems, ExportPkcs12, ExportPkcs7Pem, Find, FindByThumbprint, GetEnumerator, Import, ImportFromPem, ImportFromPemFile, Insert, Remove, RemoveRange, TryExportCertificatePems, TryExportPkcs7Pem |
| `X509Certificate2Enumerator` | MoveNext, Reset |
| `X509Certificate2` | CopyWithPrivateKey, CreateFromEncryptedPem, CreateFromEncryptedPemFile, CreateFromPem, CreateFromPemFile, ExportCertificatePem, GetCertContentType, GetCompositeMLDsaPrivateKey, GetCompositeMLDsaPublicKey, GetECDiffieHellmanPrivateKey, GetECDiffieHellmanPublicKey, GetMLDsaPrivateKey, GetMLDsaPublicKey, GetMLKemPrivateKey, GetMLKemPublicKey, GetNameInfo, GetSlhDsaPrivateKey, GetSlhDsaPublicKey, Import, MatchesHostname, Reset, ToString, TryExportCertificatePem, Verify |
| `X509CertificateCollection.X509CertificateEnumerator` | MoveNext, Reset |
| `X509CertificateCollection` | Add, AddRange, Contains, CopyTo, GetEnumerator, GetHashCode, IndexOf, Insert, Remove |
| `X509CertificateLoader` | LoadCertificate, LoadCertificateFromFile, LoadPkcs12, LoadPkcs12Collection, LoadPkcs12CollectionFromFile, LoadPkcs12FromFile |
| `X509Certificate` | CreateFromCertFile, CreateFromSignedFile, Dispose, Equals, Export, ExportPkcs12, GetCertHash, GetCertHashString, GetEffectiveDateString, GetExpirationDateString, GetFormat, GetHashCode, GetIssuerName, GetKeyAlgorithm, GetKeyAlgorithmParameters, GetKeyAlgorithmParametersString, GetName, GetPublicKey, GetPublicKeyString, GetRawCertData, GetRawCertDataString, GetSerialNumber, GetSerialNumberString, Import, Reset, ToString, TryGetCertHash |
| `X509ChainElementCollection` | CopyTo, GetEnumerator |
| `X509ChainElementEnumerator` | MoveNext, Reset |
| `X509ChainElement` |  |
| `X509ChainPolicy` | Clone, Reset |
| `X509ChainStatusFlags` |  |
| `X509ChainStatus` |  |
| `X509ChainTrustMode` |  |
| `X509Chain` | Build, Create, Dispose, Reset |
| `X509ContentType` |  |
| `X509EnhancedKeyUsageExtension` | CopyFrom |
| `X509ExtensionCollection` | Add, CopyTo, GetEnumerator |
| `X509ExtensionEnumerator` | MoveNext, Reset |
| `X509Extension` | CopyFrom |
| `X509FindType` |  |
| `X509IncludeOption` |  |
| `X509KeyStorageFlags` |  |
| `X509KeyUsageExtension` | CopyFrom |
| `X509KeyUsageFlags` |  |
| `X509NameType` |  |
| `X509RevocationFlag` |  |
| `X509RevocationMode` |  |
| `X509RevocationReason` |  |
| `X509SignatureGenerator` | CreateForCompositeMLDsa, CreateForECDsa, CreateForMLDsa, CreateForRSA, CreateForSlhDsa, GetSignatureAlgorithmIdentifier, SignData |
| `X509Store` | Add, AddRange, Close, Dispose, Open, Remove, RemoveRange |
| `X509SubjectAlternativeNameExtension` | CopyFrom, EnumerateDnsNames, EnumerateIPAddresses |
| `X509SubjectKeyIdentifierExtension` | CopyFrom |
| `X509SubjectKeyIdentifierHashAlgorithm` |  |
| `X509VerificationFlags` |  |

## System.Security.Permissions

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.security.permissions?view=net-10.0)

| Тип | Методы |
|---|---|
| `CodeAccessSecurityAttribute` |  |
| `PermissionState` |  |
| `SecurityAction` |  |
| `SecurityAttribute` | CreatePermission |
| `SecurityPermissionAttribute` | CreatePermission |
| `SecurityPermissionFlag` |  |

## System.Security.Policy

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.security.policy?view=net-10.0)

| Тип | Методы |
|---|---|
| `EvidenceBase` | Clone |
| `Evidence` | AddAssembly, AddAssemblyEvidence, AddHost, AddHostEvidence, Clear, Clone, CopyTo, GetAssemblyEnumerator, GetAssemblyEvidence, GetEnumerator, GetHostEnumerator, GetHostEvidence, Merge, RemoveType |

## System.Security.Principal

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.security.principal?view=net-10.0)

| Тип | Методы |
|---|---|
| `GenericIdentity` | Clone |
| `GenericPrincipal` | IsInRole |
| `IIdentity` |  |
| `IPrincipal` | IsInRole |
| `IdentityNotMappedException` | GetObjectData |
| `IdentityReferenceCollection` | Add, Clear, Contains, CopyTo, GetEnumerator, Remove, Translate |
| `IdentityReference` | Equals, GetHashCode, IsValidTargetType, ToString, Translate |
| `NTAccount` | Equals, GetHashCode, IsValidTargetType, ToString, Translate |
| `PrincipalPolicy` |  |
| `SecurityIdentifier` | CompareTo, Equals, GetBinaryForm, GetHashCode, IsAccountSid, IsEqualDomainSid, IsValidTargetType, IsWellKnown, ToString, Translate |
| `TokenAccessLevels` |  |
| `TokenImpersonationLevel` |  |
| `WellKnownSidType` |  |
| `WindowsAccountType` |  |
| `WindowsBuiltInRole` |  |
| `WindowsIdentity` | Clone, Dispose, GetAnonymous, GetCurrent, RunImpersonated, RunImpersonatedAsync |
| `WindowsPrincipal` | IsInRole |

## System.Text

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.text?view=net-10.0)

| Тип | Методы |
|---|---|
| `ASCIIEncoding` | GetByteCount, GetBytes, GetCharCount, GetChars, GetDecoder, GetEncoder, GetMaxByteCount, GetMaxCharCount, GetString, TryGetBytes, TryGetChars |
| `Ascii` | Equals, EqualsIgnoreCase, FromUtf16, IsValid, ToLower, ToLowerInPlace, ToUpper, ToUpperInPlace, ToUtf16, Trim, TrimEnd, TrimStart |
| `CodePagesEncodingProvider` | GetEncoding, GetEncodings |
| `CompositeFormat` | Parse |
| `DecoderExceptionFallbackBuffer` | Fallback, GetNextChar, MovePrevious |
| `DecoderExceptionFallback` | CreateFallbackBuffer, Equals, GetHashCode |
| `DecoderFallbackBuffer` | Fallback, GetNextChar, MovePrevious, Reset |
| `DecoderFallbackException` |  |
| `DecoderFallback` | CreateFallbackBuffer |
| `DecoderReplacementFallbackBuffer` | Fallback, GetNextChar, MovePrevious, Reset |
| `DecoderReplacementFallback` | CreateFallbackBuffer, Equals, GetHashCode |
| `Decoder` | Convert, GetCharCount, GetChars, Reset |
| `EncoderExceptionFallbackBuffer` | Fallback, GetNextChar, MovePrevious |
| `EncoderExceptionFallback` | CreateFallbackBuffer, Equals, GetHashCode |
| `EncoderFallbackBuffer` | Fallback, GetNextChar, MovePrevious, Reset |
| `EncoderFallbackException` | IsUnknownSurrogate |
| `EncoderFallback` | CreateFallbackBuffer |
| `EncoderReplacementFallbackBuffer` | Fallback, GetNextChar, MovePrevious, Reset |
| `EncoderReplacementFallback` | CreateFallbackBuffer, Equals, GetHashCode |
| `Encoder` | Convert, GetByteCount, GetBytes, Reset |
| `EncodingExtensions` | Convert, GetBytes, GetChars, GetString |
| `EncodingInfo` | Equals, GetEncoding, GetHashCode |
| `EncodingProvider` | GetEncoding, GetEncodings |
| `Encoding` | Clone, Convert, CreateTranscodingStream, Equals, GetByteCount, GetBytes, GetCharCount, GetChars, GetDecoder, GetEncoder, GetEncoding, GetEncodings, GetHashCode, GetMaxByteCount, GetMaxCharCount, GetPreamble, GetString, IsAlwaysNormalized, RegisterProvider, TryGetBytes, TryGetChars |
| `NormalizationForm` |  |
| `Rune` | CompareTo, DecodeFromUtf16, DecodeFromUtf8, DecodeLastFromUtf16, DecodeLastFromUtf8, EncodeToUtf16, EncodeToUtf8, Equals, GetHashCode, GetNumericValue, GetRuneAt, GetUnicodeCategory, IsControl, IsDigit, IsLetter, IsLetterOrDigit, IsLower, IsNumber, IsPunctuation, IsSeparator, IsSymbol, IsUpper, IsValid, IsWhiteSpace, ToLower, ToLowerInvariant, ToString, ToUpper, ToUpperInvariant, TryCreate, TryEncodeToUtf16, TryEncodeToUtf8, TryGetRuneAt |
| `SpanLineEnumerator` | GetEnumerator, MoveNext |
| `SpanRuneEnumerator` | GetEnumerator, MoveNext |
| `StringBuilder.AppendInterpolatedStringHandler` | AppendFormatted, AppendLiteral |
| `StringBuilder.ChunkEnumerator` | GetEnumerator, MoveNext |
| `StringBuilder` | Append, AppendFormat, AppendJoin, AppendLine, Clear, CopyTo, EnsureCapacity, Equals, GetChunks, Insert, Remove, Replace, ToString |
| `StringRuneEnumerator` | GetEnumerator, MoveNext |
| `UTF32Encoding` | Equals, GetByteCount, GetBytes, GetCharCount, GetChars, GetDecoder, GetEncoder, GetHashCode, GetMaxByteCount, GetMaxCharCount, GetPreamble, GetString |
| `UTF7Encoding` | Equals, GetByteCount, GetBytes, GetCharCount, GetChars, GetDecoder, GetEncoder, GetHashCode, GetMaxByteCount, GetMaxCharCount, GetString |
| `UTF8Encoding` | Equals, GetByteCount, GetBytes, GetCharCount, GetChars, GetDecoder, GetEncoder, GetHashCode, GetMaxByteCount, GetMaxCharCount, GetPreamble, GetString, TryGetBytes, TryGetChars |
| `UnicodeEncoding` | Equals, GetByteCount, GetBytes, GetCharCount, GetChars, GetDecoder, GetEncoder, GetHashCode, GetMaxByteCount, GetMaxCharCount, GetPreamble, GetString |

## System.Text.Encodings.Web

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.text.encodings.web?view=net-10.0)

| Тип | Методы |
|---|---|
| `HtmlEncoder` | Create |
| `JavaScriptEncoder` | Create |
| `TextEncoderSettings` | AllowCharacter, AllowCharacters, AllowCodePoints, AllowRange, AllowRanges, Clear, ForbidCharacter, ForbidCharacters, ForbidRange, ForbidRanges, GetAllowedCodePoints |
| `TextEncoder` | Encode, EncodeUtf8, FindFirstCharacterToEncode, FindFirstCharacterToEncodeUtf8, TryEncodeUnicodeScalar, WillEncode |
| `UrlEncoder` | Create |

## System.Text.Json

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.text.json?view=net-10.0)

| Тип | Методы |
|---|---|
| `JsonCommentHandling` |  |
| `JsonDocumentOptions` |  |
| `JsonDocument` | Dispose, Parse, ParseAsync, ParseValue, TryParseValue, WriteTo |
| `JsonElement.ArrayEnumerator` | Dispose, GetEnumerator, MoveNext, Reset |
| `JsonElement.ObjectEnumerator` | Dispose, GetEnumerator, MoveNext, Reset |
| `JsonElement` | Clone, DeepEquals, EnumerateArray, EnumerateObject, GetArrayLength, GetBoolean, GetByte, GetBytesFromBase64, GetDateTime, GetDateTimeOffset, GetDecimal, GetDouble, GetGuid, GetInt16, GetInt32, GetInt64, GetProperty, GetPropertyCount, GetRawText, GetSByte, GetSingle, GetString, GetUInt16, GetUInt32, GetUInt64, Parse, ParseValue, ToString, TryGetByte, TryGetBytesFromBase64, TryGetDateTime, TryGetDateTimeOffset, TryGetDecimal, TryGetDouble, TryGetGuid, TryGetInt16, TryGetInt32, TryGetInt64, TryGetProperty, TryGetSByte, TryGetSingle, TryGetUInt16, TryGetUInt32, TryGetUInt64, TryParseValue, ValueEquals, WriteTo |
| `JsonEncodedText` | Encode, Equals, GetHashCode, ToString |
| `JsonException` | GetObjectData |
| `JsonNamingPolicy` | ConvertName |
| `JsonProperty` | NameEquals, ToString, WriteTo |
| `JsonReaderOptions` |  |
| `JsonReaderState` |  |
| `JsonSerializerDefaults` |  |
| `JsonSerializerOptions` | AddContext, GetConverter, GetTypeInfo, MakeReadOnly, TryGetTypeInfo |
| `JsonSerializer` | Deserialize, DeserializeAsync, DeserializeAsyncEnumerable, Serialize, SerializeAsync, SerializeToDocument, SerializeToElement, SerializeToNode, SerializeToUtf8Bytes |
| `JsonTokenType` |  |
| `JsonValueKind` |  |
| `JsonWriterOptions` |  |
| `Utf8JsonReader` | CopyString, GetBoolean, GetByte, GetBytesFromBase64, GetComment, GetDateTime, GetDateTimeOffset, GetDecimal, GetDouble, GetGuid, GetInt16, GetInt32, GetInt64, GetSByte, GetSingle, GetString, GetUInt16, GetUInt32, GetUInt64, Read, Skip, TryGetByte, TryGetBytesFromBase64, TryGetDateTime, TryGetDateTimeOffset, TryGetDecimal, TryGetDouble, TryGetGuid, TryGetInt16, TryGetInt32, TryGetInt64, TryGetSByte, TryGetSingle, TryGetUInt16, TryGetUInt32, TryGetUInt64, TrySkip, ValueTextEquals |
| `Utf8JsonWriter` | Dispose, DisposeAsync, Flush, FlushAsync, Reset, WriteBase64String, WriteBase64StringSegment, WriteBase64StringValue, WriteBoolean, WriteBooleanValue, WriteCommentValue, WriteEndArray, WriteEndObject, WriteNull, WriteNullValue, WriteNumber, WriteNumberValue, WritePropertyName, WriteRawValue, WriteStartArray, WriteStartObject, WriteString, WriteStringValue, WriteStringValueSegment |

## System.Text.Json.Nodes

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.text.json.nodes?view=net-10.0)

| Тип | Методы |
|---|---|
| `JsonArray` | Add, Clear, Contains, Create, GetEnumerator, GetValues, IndexOf, Insert, Remove, RemoveAll, RemoveAt, RemoveRange, WriteTo |
| `JsonNodeOptions` |  |
| `JsonNode` | AsArray, AsObject, AsValue, DeepClone, DeepEquals, GetElementIndex, GetPath, GetPropertyName, GetValue, GetValueKind, Parse, ParseAsync, ReplaceWith, ToJsonString, ToString, WriteTo |
| `JsonObject` | Add, Clear, ContainsKey, Create, GetAt, GetEnumerator, IndexOf, Insert, Remove, RemoveAt, SetAt, TryAdd, TryGetPropertyValue, WriteTo |
| `JsonValue` | Create, TryGetValue |

## System.Text.Json.Schema

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.text.json.schema?view=net-10.0)

| Тип | Методы |
|---|---|
| `JsonSchemaExporterContext` |  |
| `JsonSchemaExporterOptions` |  |
| `JsonSchemaExporter` | GetJsonSchemaAsNode |

## System.Text.Json.Serialization

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.text.json.serialization?view=net-10.0)

| Тип | Методы |
|---|---|
| `IJsonOnDeserialized` | OnDeserialized |
| `IJsonOnDeserializing` | OnDeserializing |
| `IJsonOnSerialized` | OnSerialized |
| `IJsonOnSerializing` | OnSerializing |
| `JsonAttribute` |  |
| `JsonConstructorAttribute` |  |
| `JsonConverter<T>` | CanConvert, Read, ReadAsPropertyName, Write, WriteAsPropertyName |
| `JsonConverterAttribute` | CreateConverter |
| `JsonConverterFactory` | CreateConverter |
| `JsonConverter` | CanConvert |
| `JsonDerivedTypeAttribute` |  |
| `JsonExtensionDataAttribute` |  |
| `JsonIgnoreAttribute` |  |
| `JsonIgnoreCondition` |  |
| `JsonIncludeAttribute` |  |
| `JsonKnownNamingPolicy` |  |
| `JsonKnownReferenceHandler` |  |
| `JsonNumberEnumConverter<TEnum>` | CanConvert, CreateConverter |
| `JsonNumberHandlingAttribute` |  |
| `JsonNumberHandling` |  |
| `JsonObjectCreationHandlingAttribute` |  |
| `JsonObjectCreationHandling` |  |
| `JsonPolymorphicAttribute` |  |
| `JsonPropertyNameAttribute` |  |
| `JsonPropertyOrderAttribute` |  |
| `JsonRequiredAttribute` |  |
| `JsonSerializableAttribute` |  |
| `JsonSerializerContext` | GetTypeInfo |
| `JsonSourceGenerationMode` |  |
| `JsonSourceGenerationOptionsAttribute` |  |
| `JsonStringEnumConverter<TEnum>` | CanConvert, CreateConverter |
| `JsonStringEnumConverter` | CanConvert, CreateConverter |
| `JsonStringEnumMemberNameAttribute` |  |
| `JsonUnknownDerivedTypeHandling` |  |
| `JsonUnknownTypeHandling` |  |
| `JsonUnmappedMemberHandlingAttribute` |  |
| `JsonUnmappedMemberHandling` |  |
| `ReferenceHandler<T>` | CreateResolver |
| `ReferenceHandler` | CreateResolver |
| `ReferenceResolver` | AddReference, GetReference, ResolveReference |

## System.Text.Json.Serialization.Metadata

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.text.json.serialization.metadata?view=net-10.0)

| Тип | Методы |
|---|---|
| `DefaultJsonTypeInfoResolver` | GetTypeInfo |
| `IJsonTypeInfoResolver` | GetTypeInfo |
| `JsonCollectionInfoValues<TCollection>` |  |
| `JsonDerivedType` |  |
| `JsonMetadataServices` | CreateArrayInfo, CreateConcurrentQueueInfo, CreateConcurrentStackInfo, CreateDictionaryInfo, CreateIAsyncEnumerableInfo, CreateICollectionInfo, CreateIDictionaryInfo, CreateIEnumerableInfo, CreateIListInfo, CreateIReadOnlyDictionaryInfo, CreateISetInfo, CreateImmutableDictionaryInfo, CreateImmutableEnumerableInfo, CreateListInfo, CreateMemoryInfo, CreateObjectInfo, CreatePropertyInfo, CreateQueueInfo, CreateReadOnlyMemoryInfo, CreateStackInfo, CreateValueInfo, GetEnumConverter, GetNullableConverter, GetUnsupportedTypeConverter |
| `JsonObjectInfoValues<T>` |  |
| `JsonParameterInfoValues` |  |
| `JsonParameterInfo` |  |
| `JsonPolymorphismOptions` |  |
| `JsonPropertyInfoValues<T>` |  |
| `JsonPropertyInfo` |  |
| `JsonTypeInfo<T>` |  |
| `JsonTypeInfoKind` |  |
| `JsonTypeInfoResolver` | Combine, WithAddedModifier |
| `JsonTypeInfo` | CreateJsonPropertyInfo, CreateJsonTypeInfo, MakeReadOnly |

## System.Text.RegularExpressions

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.text.regularexpressions?view=net-10.0)

| Тип | Методы |
|---|---|
| `CaptureCollection` | CopyTo, GetEnumerator |
| `Capture` | ToString |
| `GeneratedRegexAttribute` |  |
| `GroupCollection` | ContainsKey, CopyTo, GetEnumerator, TryGetValue |
| `Group` | Synchronized |
| `MatchCollection` | CopyTo, GetEnumerator |
| `MatchEvaluator` | BeginInvoke, EndInvoke |
| `Match` | NextMatch, Result, Synchronized |
| `Regex.ValueMatchEnumerator` | GetEnumerator, MoveNext |
| `Regex.ValueSplitEnumerator` | GetEnumerator, MoveNext |
| `RegexCompilationInfo` |  |
| `RegexMatchTimeoutException` |  |
| `RegexOptions` |  |
| `RegexParseError` |  |
| `RegexParseException` | GetObjectData |
| `RegexRunnerFactory` |  |
| `RegexRunner` | CharInClass |
| `Regex` | CompileToAssembly, Count, EnumerateMatches, EnumerateSplits, Escape, GetGroupNames, GetGroupNumbers, GroupNameFromNumber, GroupNumberFromName, IsMatch, Match, Matches, Replace, Split, ToString, Unescape |
| `ValueMatch` |  |

## System.Text.Unicode

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.text.unicode?view=net-10.0)

| Тип | Методы |
|---|---|
| `UnicodeRange` | Create |
| `UnicodeRanges` |  |
| `Utf8.TryWriteInterpolatedStringHandler` | AppendFormatted, AppendLiteral |
| `Utf8` | FromUtf16, IsValid, ToUtf16, TryWrite |

## System.Threading

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.threading?view=net-10.0)

| Тип | Методы |
|---|---|
| `AbandonedMutexException` |  |
| `ApartmentState` |  |
| `AsyncFlowControl` | Dispose, Equals, GetHashCode, Undo |
| `AsyncLocal<T>` |  |
| `AsyncLocalValueChangedArgs<T>` |  |
| `AutoResetEvent` |  |
| `BarrierPostPhaseException` |  |
| `Barrier` | AddParticipant, AddParticipants, Dispose, RemoveParticipant, RemoveParticipants, SignalAndWait |
| `CancellationTokenRegistration` | Dispose, DisposeAsync, Equals, GetHashCode, Unregister |
| `CancellationTokenSource` | Cancel, CancelAfter, CancelAsync, CreateLinkedTokenSource, Dispose, TryReset |
| `CancellationToken` | Equals, GetHashCode, Register, ThrowIfCancellationRequested, UnsafeRegister |
| `CompressedStack` | Capture, CreateCopy, GetCompressedStack, GetObjectData, Run |
| `ContextCallback` | BeginInvoke, EndInvoke |
| `CountdownEvent` | AddCount, Dispose, Reset, Signal, TryAddCount, Wait |
| `EventResetMode` |  |
| `EventWaitHandleAcl` | Create, OpenExisting, TryOpenExisting |
| `EventWaitHandle` | OpenExisting, Reset, Set, TryOpenExisting |
| `ExecutionContext` | Capture, CreateCopy, Dispose, GetObjectData, IsFlowSuppressed, Restore, RestoreFlow, Run, SuppressFlow |
| `HostExecutionContextManager` | Capture, Revert, SetHostExecutionContext |
| `HostExecutionContext` | CreateCopy, Dispose |
| `IOCompletionCallback` | BeginInvoke, EndInvoke |
| `IThreadPoolWorkItem` | Execute |
| `ITimer` | Change |
| `Interlocked` | Add, And, CompareExchange, Decrement, Exchange, Increment, MemoryBarrier, MemoryBarrierProcessWide, Or, Read |
| `LazyInitializer` | EnsureInitialized |
| `LazyThreadSafetyMode` |  |
| `Lock.Scope` | Dispose |
| `LockCookie` | Equals, GetHashCode |
| `LockRecursionException` |  |
| `LockRecursionPolicy` |  |
| `Lock` | Enter, EnterScope, Exit, TryEnter |
| `ManualResetEventSlim` | Dispose, Reset, Set, Wait |
| `ManualResetEvent` |  |
| `Monitor` | Enter, Exit, IsEntered, Pulse, PulseAll, TryEnter, Wait |
| `MutexAcl` | Create, OpenExisting, TryOpenExisting |
| `Mutex` | OpenExisting, ReleaseMutex, TryOpenExisting |
| `NamedWaitHandleOptions` |  |
| `NativeOverlapped` |  |
| `Overlapped` | Free, Pack, Unpack, UnsafePack |
| `ParameterizedThreadStart` | BeginInvoke, EndInvoke |
| `PeriodicTimer` | Dispose, WaitForNextTickAsync |
| `PreAllocatedOverlapped` | Dispose, UnsafeCreate |
| `ReaderWriterLockSlim` | Dispose, EnterReadLock, EnterUpgradeableReadLock, EnterWriteLock, ExitReadLock, ExitUpgradeableReadLock, ExitWriteLock, TryEnterReadLock, TryEnterUpgradeableReadLock, TryEnterWriteLock |
| `ReaderWriterLock` | AcquireReaderLock, AcquireWriterLock, AnyWritersSince, DowngradeFromWriterLock, ReleaseLock, ReleaseReaderLock, ReleaseWriterLock, RestoreLock, UpgradeToWriterLock |
| `RegisteredWaitHandle` | Unregister |
| `SemaphoreAcl` | Create, OpenExisting, TryOpenExisting |
| `SemaphoreFullException` |  |
| `SemaphoreSlim` | Dispose, Release, Wait, WaitAsync |
| `Semaphore` | OpenExisting, Release, TryOpenExisting |
| `SendOrPostCallback` | BeginInvoke, EndInvoke |
| `SpinLock` | Enter, Exit, TryEnter |
| `SpinWait` | Reset, SpinOnce, SpinUntil |
| `SynchronizationContext` | CreateCopy, IsWaitNotificationRequired, OperationCompleted, OperationStarted, Post, Send, SetSynchronizationContext, Wait |
| `SynchronizationLockException` |  |
| `ThreadAbortException` |  |
| `ThreadExceptionEventArgs` |  |
| `ThreadExceptionEventHandler` | BeginInvoke, EndInvoke |
| `ThreadInterruptedException` |  |
| `ThreadLocal<T>` | Dispose, ToString |
| `ThreadPoolBoundHandle` | AllocateNativeOverlapped, BindHandle, Dispose, FreeNativeOverlapped, GetNativeOverlappedState, UnsafeAllocateNativeOverlapped |
| `ThreadPool` | BindHandle, GetAvailableThreads, GetMaxThreads, GetMinThreads, QueueUserWorkItem, RegisterWaitForSingleObject, SetMaxThreads, SetMinThreads, UnsafeQueueNativeOverlapped, UnsafeQueueUserWorkItem, UnsafeRegisterWaitForSingleObject |
| `ThreadPriority` |  |
| `ThreadStartException` |  |
| `ThreadStart` | BeginInvoke, EndInvoke |
| `ThreadStateException` |  |
| `ThreadState` |  |
| `Thread` | Abort, AllocateDataSlot, AllocateNamedDataSlot, BeginCriticalRegion, BeginThreadAffinity, DisableComObjectEagerCleanup, EndCriticalRegion, EndThreadAffinity, FreeNamedDataSlot, GetApartmentState, GetCompressedStack, GetCurrentProcessorId, GetData, GetDomain, GetDomainID, GetHashCode, GetNamedDataSlot, Interrupt, Join, MemoryBarrier, ResetAbort, Resume, SetApartmentState, SetCompressedStack, SetData, Sleep, SpinWait, Start, Suspend, TrySetApartmentState, UnsafeStart, VolatileRead, VolatileWrite, Yield |
| `ThreadingAclExtensions` | GetAccessControl, SetAccessControl |
| `Timeout` |  |
| `TimerCallback` | BeginInvoke, EndInvoke |
| `Timer` | Change, Dispose, DisposeAsync |
| `Volatile` | Read, ReadBarrier, Write, WriteBarrier |
| `WaitCallback` | BeginInvoke, EndInvoke |
| `WaitHandleCannotBeOpenedException` |  |
| `WaitHandleExtensions` | GetSafeWaitHandle, SetSafeWaitHandle |
| `WaitHandle` | Close, Dispose, SignalAndWait, WaitAll, WaitAny, WaitOne |
| `WaitOrTimerCallback` | BeginInvoke, EndInvoke |

## System.Threading.Channels

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.threading.channels?view=net-10.0)

| Тип | Методы |
|---|---|
| `BoundedChannelFullMode` |  |
| `BoundedChannelOptions` |  |
| `Channel<T>` |  |
| `Channel<TWrite, TRead>` |  |
| `ChannelClosedException` |  |
| `ChannelOptions` |  |
| `ChannelReader<T>` | ReadAllAsync, ReadAsync, TryPeek, TryRead, WaitToReadAsync |
| `ChannelWriter<T>` | Complete, TryComplete, TryWrite, WaitToWriteAsync, WriteAsync |
| `Channel` | CreateBounded, CreateUnbounded, CreateUnboundedPrioritized |
| `UnboundedChannelOptions` |  |
| `UnboundedPrioritizedChannelOptions<T>` |  |

## System.Threading.Tasks

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.threading.tasks?view=net-10.0)

| Тип | Методы |
|---|---|
| `ConcurrentExclusiveSchedulerPair` | Complete |
| `ConfigureAwaitOptions` |  |
| `ParallelLoopResult` |  |
| `ParallelLoopState` | Break, Stop |
| `ParallelOptions` |  |
| `Parallel` | For, ForAsync, ForEach, ForEachAsync, Invoke |
| `Task<TResult>` | ConfigureAwait, ContinueWith, GetAwaiter, WaitAsync |
| `TaskAsyncEnumerableExtensions` | ConfigureAwait, ToBlockingEnumerable, WithCancellation |
| `TaskCanceledException` |  |
| `TaskCompletionSource<TResult>` | SetCanceled, SetException, SetFromTask, SetResult, TrySetCanceled, TrySetException, TrySetFromTask, TrySetResult |
| `TaskCompletionSource` | SetCanceled, SetException, SetFromTask, SetResult, TrySetCanceled, TrySetException, TrySetFromTask, TrySetResult |
| `TaskContinuationOptions` |  |
| `TaskCreationOptions` |  |
| `TaskExtensions` | Unwrap |
| `TaskFactory<TResult>` | ContinueWhenAll, ContinueWhenAny, FromAsync, StartNew |
| `TaskFactory` | ContinueWhenAll, ContinueWhenAny, FromAsync, StartNew |
| `TaskSchedulerException` |  |
| `TaskScheduler` | FromCurrentSynchronizationContext |
| `TaskStatus` |  |
| `TaskToAsyncResult` | Begin, End, Unwrap |
| `Task` | ConfigureAwait, ContinueWith, Delay, Dispose, FromCanceled, FromException, FromResult, GetAwaiter, Run, RunSynchronously, Start, Wait, WaitAll, WaitAny, WaitAsync, WhenAll, WhenAny, WhenEach, Yield |
| `UnobservedTaskExceptionEventArgs` | SetObserved |
| `ValueTask<TResult>` | AsTask, ConfigureAwait, Equals, GetAwaiter, GetHashCode, Preserve, ToString |
| `ValueTask` | AsTask, ConfigureAwait, Equals, FromCanceled, FromException, FromResult, GetAwaiter, GetHashCode, Preserve |

## System.Threading.Tasks.Dataflow

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.threading.tasks.dataflow?view=net-10.0)

| Тип | Методы |
|---|---|
| `ActionBlock<TInput>` | Complete, Post, ToString |
| `BatchBlock<T>` | Complete, LinkTo, ToString, TriggerBatch, TryReceive, TryReceiveAll |
| `BatchedJoinBlock<T1, T2, T3>` | Complete, LinkTo, ToString, TryReceive, TryReceiveAll |
| `BatchedJoinBlock<T1, T2>` | Complete, LinkTo, ToString, TryReceive, TryReceiveAll |
| `BroadcastBlock<T>` | Complete, LinkTo, ToString, TryReceive |
| `BufferBlock<T>` | Complete, LinkTo, ToString, TryReceive, TryReceiveAll |
| `DataflowBlockOptions` |  |
| `DataflowBlock` | AsObservable, AsObserver, Choose, Encapsulate, LinkTo, NullTarget, OutputAvailableAsync, Post, Receive, ReceiveAllAsync, ReceiveAsync, SendAsync, TryReceive |
| `DataflowLinkOptions` |  |
| `DataflowMessageHeader` | Equals, GetHashCode |
| `DataflowMessageStatus` |  |
| `ExecutionDataflowBlockOptions` |  |
| `GroupingDataflowBlockOptions` |  |
| `IDataflowBlock` | Complete, Fault |
| `IPropagatorBlock<TInput, TOutput>` |  |
| `IReceivableSourceBlock<TOutput>` | TryReceive, TryReceiveAll |
| `ISourceBlock<TOutput>` | ConsumeMessage, LinkTo, ReleaseReservation, ReserveMessage |
| `ITargetBlock<TInput>` | OfferMessage |
| `JoinBlock<T1, T2, T3>` | Complete, LinkTo, ToString, TryReceive, TryReceiveAll |
| `JoinBlock<T1, T2>` | Complete, LinkTo, ToString, TryReceive, TryReceiveAll |
| `TransformBlock<TInput, TOutput>` | Complete, LinkTo, ToString, TryReceive, TryReceiveAll |
| `TransformManyBlock<TInput, TOutput>` | Complete, LinkTo, ToString, TryReceive, TryReceiveAll |
| `WriteOnceBlock<T>` | Complete, LinkTo, ToString, TryReceive |

## System.Threading.Tasks.Sources

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.threading.tasks.sources?view=net-10.0)

| Тип | Методы |
|---|---|
| `IValueTaskSource<TResult>` | GetResult, GetStatus, OnCompleted |
| `IValueTaskSource` | GetResult, GetStatus, OnCompleted |
| `ManualResetValueTaskSourceCore<TResult>` | GetResult, GetStatus, OnCompleted, Reset, SetException, SetResult |
| `ValueTaskSourceOnCompletedFlags` |  |
| `ValueTaskSourceStatus` |  |

## System.Timers

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.timers?view=net-10.0)

| Тип | Методы |
|---|---|
| `ElapsedEventArgs` |  |
| `ElapsedEventHandler` | BeginInvoke, EndInvoke |
| `Timer` | BeginInit, Close, EndInit, Start, Stop |
| `TimersDescriptionAttribute` |  |

## System.Transactions

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.transactions?view=net-10.0)

| Тип | Методы |
|---|---|
| `CommittableTransaction` | BeginCommit, Commit, EndCommit |
| `DependentCloneOption` |  |
| `DependentTransaction` | Complete |
| `EnlistmentOptions` |  |
| `Enlistment` | Done |
| `EnterpriseServicesInteropOption` |  |
| `HostCurrentTransactionCallback` | BeginInvoke, EndInvoke |
| `IDtcTransaction` | Abort, Commit, GetTransactionInfo |
| `IEnlistmentNotification` | Commit, InDoubt, Prepare, Rollback |
| `IPromotableSinglePhaseNotification` | Initialize, Rollback, SinglePhaseCommit |
| `ISimpleTransactionSuperior` | Rollback |
| `ISinglePhaseNotification` | SinglePhaseCommit |
| `ITransactionPromoter` | Promote |
| `IsolationLevel` |  |
| `PreparingEnlistment` | ForceRollback, Prepared, RecoveryInformation |
| `SinglePhaseEnlistment` | Aborted, Committed, InDoubt |
| `SubordinateTransaction` |  |
| `TransactionAbortedException` |  |
| `TransactionCompletedEventHandler` | BeginInvoke, EndInvoke |
| `TransactionEventArgs` |  |
| `TransactionException` |  |
| `TransactionInDoubtException` |  |
| `TransactionInformation` |  |
| `TransactionInterop` | GetDtcTransaction, GetExportCookie, GetTransactionFromDtcTransaction, GetTransactionFromExportCookie, GetTransactionFromTransmitterPropagationToken, GetTransmitterPropagationToken, GetWhereabouts |
| `TransactionManagerCommunicationException` |  |
| `TransactionManager` | RecoveryComplete, Reenlist |
| `TransactionOptions` | Equals, GetHashCode |
| `TransactionPromotionException` |  |
| `TransactionScopeAsyncFlowOption` |  |
| `TransactionScopeOption` |  |
| `TransactionScope` | Complete, Dispose |
| `TransactionStartedEventHandler` | BeginInvoke, EndInvoke |
| `TransactionStatus` |  |
| `Transaction` | Clone, DependentClone, Dispose, EnlistDurable, EnlistPromotableSinglePhase, EnlistVolatile, Equals, GetHashCode, GetPromotedToken, PromoteAndEnlistDurable, Rollback, SetDistributedTransactionIdentifier |

## System.Web

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.web?view=net-10.0)

| Тип | Методы |
|---|---|
| `HttpUtility` | HtmlAttributeEncode, HtmlDecode, HtmlEncode, JavaScriptStringEncode, ParseQueryString, UrlDecode, UrlDecodeToBytes, UrlEncode, UrlEncodeToBytes, UrlEncodeUnicode, UrlEncodeUnicodeToBytes, UrlPathEncode |
| `IHtmlString` | ToHtmlString |

## System.Windows.Input

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.windows.input?view=net-10.0)

| Тип | Методы |
|---|---|
| `ICommand` | CanExecute, Execute |

## System.Windows.Markup

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.windows.markup?view=net-10.0)

| Тип | Методы |
|---|---|
| `ValueSerializerAttribute` |  |

## System.Xml

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.xml?view=net-10.0)

| Тип | Методы |
|---|---|
| `ConformanceLevel` |  |
| `DtdProcessing` |  |
| `EntityHandling` |  |
| `Formatting` |  |
| `IApplicationResourceStreamResolver` | GetApplicationResourceStream |
| `IFragmentCapableXmlDictionaryWriter` | EndFragment, StartFragment, WriteFragment |
| `IHasXmlNode` | GetNode |
| `IStreamProvider` | GetStream, ReleaseStream |
| `IXmlBinaryReaderInitializer` | SetInput |
| `IXmlBinaryWriterInitializer` | SetOutput |
| `IXmlDictionary` | TryLookup |
| `IXmlLineInfo` | HasLineInfo |
| `IXmlNamespaceResolver` | GetNamespacesInScope, LookupNamespace, LookupPrefix |
| `IXmlTextReaderInitializer` | SetInput |
| `IXmlTextWriterInitializer` | SetOutput |
| `NameTable` | Add, Get |
| `NamespaceHandling` |  |
| `NewLineHandling` |  |
| `OnXmlDictionaryReaderClose` | BeginInvoke, EndInvoke |
| `ReadState` |  |
| `UniqueId` | Equals, GetHashCode, ToCharArray, ToString, TryGetGuid |
| `ValidationType` |  |
| `WhitespaceHandling` |  |
| `WriteState` |  |
| `XmlAttributeCollection` | Append, CopyTo, InsertAfter, InsertBefore, Prepend, Remove, RemoveAll, RemoveAt, SetNamedItem |
| `XmlAttribute` | AppendChild, CloneNode, InsertAfter, InsertBefore, PrependChild, RemoveChild, ReplaceChild, WriteContentTo, WriteTo |
| `XmlBinaryReaderSession` | Add, Clear, TryLookup |
| `XmlBinaryWriterSession` | Reset, TryAdd |
| `XmlCDataSection` | CloneNode, WriteContentTo, WriteTo |
| `XmlCharacterData` | AppendData, DeleteData, InsertData, ReplaceData, Substring |
| `XmlComment` | CloneNode, WriteContentTo, WriteTo |
| `XmlConvert` | DecodeName, EncodeLocalName, EncodeName, EncodeNmToken, IsNCNameChar, IsPublicIdChar, IsStartNCNameChar, IsWhitespaceChar, IsXmlChar, IsXmlSurrogatePair, ToBoolean, ToByte, ToChar, ToDateTime, ToDateTimeOffset, ToDecimal, ToDouble, ToGuid, ToInt16, ToInt32, ToInt64, ToSByte, ToSingle, ToString, ToTimeSpan, ToUInt16, ToUInt32, ToUInt64, VerifyNCName, VerifyNMTOKEN, VerifyName, VerifyPublicId, VerifyTOKEN, VerifyWhitespace, VerifyXmlChars |
| `XmlDataDocument` | CloneNode, CreateElement, CreateEntityReference, GetElementById, GetElementFromRow, GetElementsByTagName, GetRowFromElement, Load |
| `XmlDateTimeSerializationMode` |  |
| `XmlDeclaration` | CloneNode, WriteContentTo, WriteTo |
| `XmlDictionaryReaderQuotaTypes` |  |
| `XmlDictionaryReaderQuotas` | CopyTo |
| `XmlDictionaryReader` | CreateBinaryReader, CreateDictionaryReader, CreateMtomReader, CreateTextReader, EndCanonicalization, GetAttribute, GetNonAtomizedNames, IndexOfLocalName, IsLocalName, IsNamespaceUri, IsStartArray, IsStartElement, MoveToStartElement, ReadArray, ReadBooleanArray, ReadContentAs, ReadContentAsBase64, ReadContentAsBinHex, ReadContentAsChars, ReadContentAsDecimal, ReadContentAsFloat, ReadContentAsGuid, ReadContentAsQualifiedName, ReadContentAsString, ReadContentAsTimeSpan, ReadContentAsUniqueId, ReadDateTimeArray, ReadDecimalArray, ReadDoubleArray, ReadElementContentAsBase64, ReadElementContentAsBinHex, ReadElementContentAsBoolean, ReadElementContentAsDateTime, ReadElementContentAsDecimal, ReadElementContentAsDouble, ReadElementContentAsFloat, ReadElementContentAsGuid, ReadElementContentAsInt, ReadElementContentAsLong, ReadElementContentAsString, ReadElementContentAsTimeSpan, ReadElementContentAsUniqueId, ReadFullStartElement, ReadGuidArray, ReadInt16Array, ReadInt32Array, ReadInt64Array, ReadSingleArray, ReadStartElement, ReadString, ReadTimeSpanArray, ReadValueAsBase64, StartCanonicalization, TryGetArrayLength, TryGetBase64ContentLength, TryGetLocalNameAsDictionaryString, TryGetNamespaceUriAsDictionaryString, TryGetValueAsDictionaryString |
| `XmlDictionaryString` | ToString |
| `XmlDictionaryWriter` | Close, CreateBinaryWriter, CreateDictionaryWriter, CreateMtomWriter, CreateTextWriter, EndCanonicalization, StartCanonicalization, WriteArray, WriteAttributeString, WriteBase64Async, WriteElementString, WriteNode, WriteQualifiedName, WriteStartAttribute, WriteStartElement, WriteString, WriteValue, WriteValueAsync, WriteXmlAttribute, WriteXmlnsAttribute |
| `XmlDictionary` | Add, TryLookup |
| `XmlDocumentFragment` | CloneNode, WriteContentTo, WriteTo |
| `XmlDocumentType` | CloneNode, WriteContentTo, WriteTo |
| `XmlDocument` | CloneNode, CreateAttribute, CreateCDataSection, CreateComment, CreateDocumentFragment, CreateDocumentType, CreateElement, CreateEntityReference, CreateNavigator, CreateNode, CreateProcessingInstruction, CreateSignificantWhitespace, CreateTextNode, CreateWhitespace, CreateXmlDeclaration, GetElementById, GetElementsByTagName, ImportNode, Load, LoadXml, ReadNode, Save, Validate, WriteContentTo, WriteTo |
| `XmlElement` | CloneNode, GetAttribute, GetAttributeNode, GetElementsByTagName, HasAttribute, RemoveAll, RemoveAllAttributes, RemoveAttribute, RemoveAttributeAt, RemoveAttributeNode, SetAttribute, SetAttributeNode, WriteContentTo, WriteTo |
| `XmlEntityReference` | CloneNode, WriteContentTo, WriteTo |
| `XmlEntity` | CloneNode, WriteContentTo, WriteTo |
| `XmlException` | GetObjectData |
| `XmlImplementation` | CreateDocument, HasFeature |
| `XmlLinkedNode` |  |
| `XmlNameTable` | Add, Get |
| `XmlNamedNodeMap` | GetEnumerator, GetNamedItem, Item, RemoveNamedItem, SetNamedItem |
| `XmlNamespaceManager` | AddNamespace, GetEnumerator, GetNamespacesInScope, HasNamespace, LookupNamespace, LookupPrefix, PopScope, PushScope, RemoveNamespace |
| `XmlNamespaceScope` |  |
| `XmlNodeChangedAction` |  |
| `XmlNodeChangedEventArgs` |  |
| `XmlNodeChangedEventHandler` | BeginInvoke, EndInvoke |
| `XmlNodeList` | GetEnumerator, Item |
| `XmlNodeOrder` |  |
| `XmlNodeReader` | Close, GetAttribute, LookupNamespace, MoveToAttribute, MoveToElement, MoveToFirstAttribute, MoveToNextAttribute, Read, ReadAttributeValue, ReadContentAsBase64, ReadContentAsBinHex, ReadElementContentAsBase64, ReadElementContentAsBinHex, ReadString, ResolveEntity, Skip |
| `XmlNodeType` |  |
| `XmlNode` | AppendChild, Clone, CloneNode, CreateNavigator, GetEnumerator, GetNamespaceOfPrefix, GetPrefixOfNamespace, InsertAfter, InsertBefore, Normalize, PrependChild, RemoveAll, RemoveChild, ReplaceChild, SelectNodes, SelectSingleNode, Supports, WriteContentTo, WriteTo |
| `XmlNotation` | CloneNode, WriteContentTo, WriteTo |
| `XmlOutputMethod` |  |
| `XmlParserContext` |  |
| `XmlProcessingInstruction` | CloneNode, WriteContentTo, WriteTo |
| `XmlQualifiedName` | Equals, GetHashCode, ToString |
| `XmlReaderSettings` | Clone, Reset |
| `XmlReader` | Close, Create, Dispose, GetAttribute, GetValueAsync, IsName, IsNameToken, IsStartElement, LookupNamespace, MoveToAttribute, MoveToContent, MoveToContentAsync, MoveToElement, MoveToFirstAttribute, MoveToNextAttribute, Read, ReadAsync, ReadAttributeValue, ReadContentAs, ReadContentAsAsync, ReadContentAsBase64, ReadContentAsBase64Async, ReadContentAsBinHex, ReadContentAsBinHexAsync, ReadContentAsBoolean, ReadContentAsDateTime, ReadContentAsDateTimeOffset, ReadContentAsDecimal, ReadContentAsDouble, ReadContentAsFloat, ReadContentAsInt, ReadContentAsLong, ReadContentAsObject, ReadContentAsObjectAsync, ReadContentAsString, ReadContentAsStringAsync, ReadElementContentAs, ReadElementContentAsAsync, ReadElementContentAsBase64, ReadElementContentAsBase64Async, ReadElementContentAsBinHex, ReadElementContentAsBinHexAsync, ReadElementContentAsBoolean, ReadElementContentAsDateTime, ReadElementContentAsDecimal, ReadElementContentAsDouble, ReadElementContentAsFloat, ReadElementContentAsInt, ReadElementContentAsLong, ReadElementContentAsObject, ReadElementContentAsObjectAsync, ReadElementContentAsString, ReadElementContentAsStringAsync, ReadElementString, ReadEndElement, ReadInnerXml, ReadInnerXmlAsync, ReadOuterXml, ReadOuterXmlAsync, ReadStartElement, ReadString, ReadSubtree, ReadToDescendant, ReadToFollowing, ReadToNextSibling, ReadValueChunk, ReadValueChunkAsync, ResolveEntity, Skip, SkipAsync |
| `XmlResolver` | GetEntity, GetEntityAsync, ResolveUri, SupportsType |
| `XmlSecureResolver` | GetEntity, GetEntityAsync, ResolveUri |
| `XmlSignificantWhitespace` | CloneNode, WriteContentTo, WriteTo |
| `XmlSpace` |  |
| `XmlTextReader` | Close, GetAttribute, GetNamespacesInScope, GetRemainder, HasLineInfo, LookupNamespace, MoveToAttribute, MoveToElement, MoveToFirstAttribute, MoveToNextAttribute, Read, ReadAttributeValue, ReadBase64, ReadBinHex, ReadChars, ReadContentAsBase64, ReadContentAsBinHex, ReadElementContentAsBase64, ReadElementContentAsBinHex, ReadString, ResetState, ResolveEntity, Skip |
| `XmlTextWriter` | Close, Flush, LookupPrefix, WriteBase64, WriteBinHex, WriteCData, WriteCharEntity, WriteChars, WriteComment, WriteDocType, WriteEndAttribute, WriteEndDocument, WriteEndElement, WriteEntityRef, WriteFullEndElement, WriteName, WriteNmToken, WriteProcessingInstruction, WriteQualifiedName, WriteRaw, WriteStartAttribute, WriteStartDocument, WriteStartElement, WriteString, WriteSurrogateCharEntity, WriteWhitespace |
| `XmlText` | CloneNode, SplitText, WriteContentTo, WriteTo |
| `XmlTokenizedType` |  |
| `XmlUrlResolver` | GetEntity, GetEntityAsync, ResolveUri |
| `XmlValidatingReader` | Close, GetAttribute, HasLineInfo, LookupNamespace, MoveToAttribute, MoveToElement, MoveToFirstAttribute, MoveToNextAttribute, Read, ReadAttributeValue, ReadContentAsBase64, ReadContentAsBinHex, ReadElementContentAsBase64, ReadElementContentAsBinHex, ReadString, ReadTypedValue, ResolveEntity |
| `XmlWhitespace` | CloneNode, WriteContentTo, WriteTo |
| `XmlWriterSettings` | Clone, Reset |
| `XmlWriter` | Close, Create, Dispose, DisposeAsync, Flush, FlushAsync, LookupPrefix, WriteAttributeString, WriteAttributeStringAsync, WriteAttributes, WriteAttributesAsync, WriteBase64, WriteBase64Async, WriteBinHex, WriteBinHexAsync, WriteCData, WriteCDataAsync, WriteCharEntity, WriteCharEntityAsync, WriteChars, WriteCharsAsync, WriteComment, WriteCommentAsync, WriteDocType, WriteDocTypeAsync, WriteElementString, WriteElementStringAsync, WriteEndAttribute, WriteEndDocument, WriteEndDocumentAsync, WriteEndElement, WriteEndElementAsync, WriteEntityRef, WriteEntityRefAsync, WriteFullEndElement, WriteFullEndElementAsync, WriteName, WriteNameAsync, WriteNmToken, WriteNmTokenAsync, WriteNode, WriteNodeAsync, WriteProcessingInstruction, WriteProcessingInstructionAsync, WriteQualifiedName, WriteQualifiedNameAsync, WriteRaw, WriteRawAsync, WriteStartAttribute, WriteStartDocument, WriteStartDocumentAsync, WriteStartElement, WriteStartElementAsync, WriteString, WriteStringAsync, WriteSurrogateCharEntity, WriteSurrogateCharEntityAsync, WriteValue, WriteWhitespace, WriteWhitespaceAsync |

## System.Xml.Linq

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.xml.linq?view=net-10.0)

| Тип | Методы |
|---|---|
| `Extensions` | Ancestors, AncestorsAndSelf, Attributes, DescendantNodes, DescendantNodesAndSelf, Descendants, DescendantsAndSelf, Elements, InDocumentOrder, Nodes, Remove |
| `LoadOptions` |  |
| `ReaderOptions` |  |
| `SaveOptions` |  |
| `XAttribute` | Remove, SetValue, ToString |
| `XCData` | WriteTo, WriteToAsync |
| `XComment` | WriteTo, WriteToAsync |
| `XContainer` | Add, AddFirst, CreateWriter, DescendantNodes, Descendants, Element, Elements, Nodes, RemoveNodes, ReplaceNodes |
| `XDeclaration` | ToString |
| `XDocumentType` | WriteTo, WriteToAsync |
| `XDocument` | Load, LoadAsync, Parse, Save, SaveAsync, WriteTo, WriteToAsync |
| `XElement` | AncestorsAndSelf, Attribute, Attributes, DescendantNodesAndSelf, DescendantsAndSelf, GetDefaultNamespace, GetNamespaceOfPrefix, GetPrefixOfNamespace, Load, LoadAsync, Parse, RemoveAll, RemoveAttributes, ReplaceAll, ReplaceAttributes, Save, SaveAsync, SetAttributeValue, SetElementValue, SetValue, WriteTo, WriteToAsync |
| `XName` | Equals, Get, GetHashCode, ToString |
| `XNamespace` | Equals, Get, GetHashCode, GetName, ToString |
| `XNodeDocumentOrderComparer` | Compare |
| `XNodeEqualityComparer` | Equals, GetHashCode |
| `XNode` | AddAfterSelf, AddBeforeSelf, Ancestors, CompareDocumentOrder, CreateReader, DeepEquals, ElementsAfterSelf, ElementsBeforeSelf, IsAfter, IsBefore, NodesAfterSelf, NodesBeforeSelf, ReadFrom, ReadFromAsync, Remove, ReplaceWith, ToString, WriteTo, WriteToAsync |
| `XObjectChangeEventArgs` |  |
| `XObjectChange` |  |
| `XObject` | AddAnnotation, Annotation, Annotations, RemoveAnnotations |
| `XProcessingInstruction` | WriteTo, WriteToAsync |
| `XStreamingElement` | Add, Save, ToString, WriteTo |
| `XText` | WriteTo, WriteToAsync |

## System.Xml.Resolvers

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.xml.resolvers?view=net-10.0)

| Тип | Методы |
|---|---|
| `XmlKnownDtds` |  |
| `XmlPreloadedResolver` | Add, GetEntity, GetEntityAsync, Remove, ResolveUri, SupportsType |

## System.Xml.Schema

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.xml.schema?view=net-10.0)

| Тип | Методы |
|---|---|
| `Extensions` | GetSchemaInfo, Validate |
| `IXmlSchemaInfo` |  |
| `ValidationEventArgs` |  |
| `ValidationEventHandler` | BeginInvoke, EndInvoke |
| `XmlAtomicValue` | Clone, ToString, ValueAs |
| `XmlSchemaAll` |  |
| `XmlSchemaAnnotated` |  |
| `XmlSchemaAnnotation` |  |
| `XmlSchemaAnyAttribute` |  |
| `XmlSchemaAny` |  |
| `XmlSchemaAppInfo` |  |
| `XmlSchemaAttributeGroupRef` |  |
| `XmlSchemaAttributeGroup` |  |
| `XmlSchemaAttribute` |  |
| `XmlSchemaChoice` |  |
| `XmlSchemaCollectionEnumerator` | MoveNext |
| `XmlSchemaCollection` | Add, Contains, CopyTo, GetEnumerator |
| `XmlSchemaCompilationSettings` |  |
| `XmlSchemaComplexContentExtension` |  |
| `XmlSchemaComplexContentRestriction` |  |
| `XmlSchemaComplexContent` |  |
| `XmlSchemaComplexType` |  |
| `XmlSchemaContentModel` |  |
| `XmlSchemaContentProcessing` |  |
| `XmlSchemaContentType` |  |
| `XmlSchemaContent` |  |
| `XmlSchemaDatatypeVariety` |  |
| `XmlSchemaDatatype` | ChangeType, IsDerivedFrom, ParseValue |
| `XmlSchemaDerivationMethod` |  |
| `XmlSchemaDocumentation` |  |
| `XmlSchemaElement` |  |
| `XmlSchemaEnumerationFacet` |  |
| `XmlSchemaException` | GetObjectData |
| `XmlSchemaExternal` |  |
| `XmlSchemaFacet` |  |
| `XmlSchemaForm` |  |
| `XmlSchemaFractionDigitsFacet` |  |
| `XmlSchemaGroupBase` |  |
| `XmlSchemaGroupRef` |  |
| `XmlSchemaGroup` |  |
| `XmlSchemaIdentityConstraint` |  |
| `XmlSchemaImport` |  |
| `XmlSchemaInclude` |  |
| `XmlSchemaInference.InferenceOption` |  |
| `XmlSchemaInferenceException` | GetObjectData |
| `XmlSchemaInference` | InferSchema |
| `XmlSchemaInfo` |  |
| `XmlSchemaKey` |  |
| `XmlSchemaKeyref` |  |
| `XmlSchemaLengthFacet` |  |
| `XmlSchemaMaxExclusiveFacet` |  |
| `XmlSchemaMaxInclusiveFacet` |  |
| `XmlSchemaMaxLengthFacet` |  |
| `XmlSchemaMinExclusiveFacet` |  |
| `XmlSchemaMinInclusiveFacet` |  |
| `XmlSchemaMinLengthFacet` |  |
| `XmlSchemaNotation` |  |
| `XmlSchemaNumericFacet` |  |
| `XmlSchemaObjectCollection` | Add, Contains, CopyTo, GetEnumerator, IndexOf, Insert, Remove |
| `XmlSchemaObjectEnumerator` | MoveNext, Reset |
| `XmlSchemaObjectTable` | Contains, GetEnumerator |
| `XmlSchemaObject` |  |
| `XmlSchemaParticle` |  |
| `XmlSchemaPatternFacet` |  |
| `XmlSchemaRedefine` |  |
| `XmlSchemaSequence` |  |
| `XmlSchemaSet` | Add, Compile, Contains, CopyTo, Remove, RemoveRecursive, Reprocess, Schemas |
| `XmlSchemaSimpleContentExtension` |  |
| `XmlSchemaSimpleContentRestriction` |  |
| `XmlSchemaSimpleContent` |  |
| `XmlSchemaSimpleTypeContent` |  |
| `XmlSchemaSimpleTypeList` |  |
| `XmlSchemaSimpleTypeRestriction` |  |
| `XmlSchemaSimpleTypeUnion` |  |
| `XmlSchemaSimpleType` |  |
| `XmlSchemaTotalDigitsFacet` |  |
| `XmlSchemaType` | GetBuiltInComplexType, GetBuiltInSimpleType, IsDerivedFrom |
| `XmlSchemaUnique` |  |
| `XmlSchemaUse` |  |
| `XmlSchemaValidationException` | GetObjectData |
| `XmlSchemaValidationFlags` |  |
| `XmlSchemaValidator` | AddSchema, EndValidation, GetExpectedAttributes, GetExpectedParticles, GetUnspecifiedDefaultAttributes, Initialize, SkipToEndElement, ValidateAttribute, ValidateElement, ValidateEndElement, ValidateEndOfAttributes, ValidateText, ValidateWhitespace |
| `XmlSchemaValidity` |  |
| `XmlSchemaWhiteSpaceFacet` |  |
| `XmlSchemaXPath` |  |
| `XmlSchema` | Compile, Read, Write |
| `XmlSeverityType` |  |
| `XmlTypeCode` |  |
| `XmlValueGetter` | BeginInvoke, EndInvoke |

## System.Xml.Serialization

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.xml.serialization?view=net-10.0)

| Тип | Методы |
|---|---|
| `CodeGenerationOptions` |  |
| `CodeIdentifier` | MakeCamel, MakePascal, MakeValid |
| `CodeIdentifiers` | Add, AddReserved, AddUnique, Clear, IsInUse, MakeRightCase, MakeUnique, Remove, RemoveReserved, ToArray |
| `IXmlSerializable` | GetSchema, ReadXml, WriteXml |
| `IXmlTextParser` |  |
| `ImportContext` |  |
| `SchemaImporter` |  |
| `SoapAttributeAttribute` |  |
| `SoapAttributeOverrides` | Add |
| `SoapAttributes` |  |
| `SoapElementAttribute` |  |
| `SoapEnumAttribute` |  |
| `SoapIgnoreAttribute` |  |
| `SoapIncludeAttribute` |  |
| `SoapReflectionImporter` | ImportMembersMapping, ImportTypeMapping, IncludeType, IncludeTypes |
| `SoapSchemaMember` |  |
| `SoapTypeAttribute` |  |
| `UnreferencedObjectEventArgs` |  |
| `UnreferencedObjectEventHandler` | BeginInvoke, EndInvoke |
| `XmlAnyAttributeAttribute` |  |
| `XmlAnyElementAttribute` |  |
| `XmlAnyElementAttributes` | Add, Contains, CopyTo, IndexOf, Insert, Remove |
| `XmlArrayAttribute` |  |
| `XmlArrayItemAttribute` |  |
| `XmlArrayItemAttributes` | Add, Contains, CopyTo, IndexOf, Insert, Remove |
| `XmlAttributeAttribute` |  |
| `XmlAttributeEventArgs` |  |
| `XmlAttributeEventHandler` | BeginInvoke, EndInvoke |
| `XmlAttributeOverrides` | Add |
| `XmlAttributes` |  |
| `XmlChoiceIdentifierAttribute` |  |
| `XmlDeserializationEvents` |  |
| `XmlElementAttribute` |  |
| `XmlElementAttributes` | Add, Contains, CopyTo, IndexOf, Insert, Remove |
| `XmlElementEventArgs` |  |
| `XmlElementEventHandler` | BeginInvoke, EndInvoke |
| `XmlEnumAttribute` |  |
| `XmlIgnoreAttribute` |  |
| `XmlIncludeAttribute` |  |
| `XmlMappingAccess` |  |
| `XmlMapping` | SetKey |
| `XmlMemberMapping` |  |
| `XmlMembersMapping` |  |
| `XmlNamespaceDeclarationsAttribute` |  |
| `XmlNodeEventArgs` |  |
| `XmlNodeEventHandler` | BeginInvoke, EndInvoke |
| `XmlReflectionImporter` | ImportMembersMapping, ImportTypeMapping, IncludeType, IncludeTypes |
| `XmlReflectionMember` |  |
| `XmlRootAttribute` |  |
| `XmlSchemaEnumerator` | Dispose, MoveNext |
| `XmlSchemaExporter` | ExportAnyType, ExportMembersMapping, ExportTypeMapping |
| `XmlSchemaImporter` | ImportAnyType, ImportDerivedTypeMapping, ImportMembersMapping, ImportSchemaType, ImportTypeMapping |
| `XmlSchemaProviderAttribute` |  |
| `XmlSchemas` | Add, AddReference, Compile, Contains, CopyTo, Find, GetSchemas, IndexOf, Insert, IsDataSet, Remove |
| `XmlSerializationCollectionFixupCallback` | BeginInvoke, EndInvoke |
| `XmlSerializationFixupCallback` | BeginInvoke, EndInvoke |
| `XmlSerializationGeneratedCode` |  |
| `XmlSerializationReadCallback` | BeginInvoke, EndInvoke |
| `XmlSerializationReader` |  |
| `XmlSerializationWriteCallback` | BeginInvoke, EndInvoke |
| `XmlSerializationWriter` |  |
| `XmlSerializerAssemblyAttribute` |  |
| `XmlSerializerFactory` | CreateSerializer |
| `XmlSerializerImplementation` | CanSerialize, GetSerializer |
| `XmlSerializerNamespaces` | Add, ToArray |
| `XmlSerializerVersionAttribute` |  |
| `XmlSerializer` | CanDeserialize, Deserialize, FromMappings, FromTypes, GetXmlSerializerAssemblyName, Serialize |
| `XmlTextAttribute` |  |
| `XmlTypeAttribute` |  |
| `XmlTypeMapping` |  |

## System.Xml.XPath

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.xml.xpath?view=net-10.0)

| Тип | Методы |
|---|---|
| `Extensions` | CreateNavigator, XPathEvaluate, XPathSelectElement, XPathSelectElements |
| `IXPathNavigable` | CreateNavigator |
| `XDocumentExtensions` | ToXPathNavigable |
| `XPathDocument` | CreateNavigator |
| `XPathException` | GetObjectData |
| `XPathExpression` | AddSort, Clone, Compile, SetContext |
| `XPathItem` | ValueAs |
| `XPathNamespaceScope` |  |
| `XPathNavigator` | AppendChild, AppendChildElement, CheckValidity, Clone, ComparePosition, Compile, CreateAttribute, CreateAttributes, CreateNavigator, DeleteRange, DeleteSelf, Evaluate, GetAttribute, GetNamespace, GetNamespacesInScope, InsertAfter, InsertBefore, InsertElementAfter, InsertElementBefore, IsDescendant, IsSamePosition, LookupNamespace, LookupPrefix, Matches, MoveTo, MoveToAttribute, MoveToChild, MoveToFirst, MoveToFirstAttribute, MoveToFirstChild, MoveToFirstNamespace, MoveToFollowing, MoveToId, MoveToNamespace, MoveToNext, MoveToNextAttribute, MoveToNextNamespace, MoveToParent, MoveToPrevious, MoveToRoot, PrependChild, PrependChildElement, ReadSubtree, ReplaceRange, ReplaceSelf, Select, SelectAncestors, SelectChildren, SelectDescendants, SelectSingleNode, SetTypedValue, SetValue, ToString, ValueAs, WriteSubtree |
| `XPathNodeIterator` | Clone, GetEnumerator, MoveNext |
| `XPathNodeType` |  |
| `XPathResultType` |  |
| `XmlCaseOrder` |  |
| `XmlDataType` |  |
| `XmlSortOrder` |  |

## System.Xml.Xsl

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.xml.xsl?view=net-10.0)

| Тип | Методы |
|---|---|
| `IXsltContextFunction` | Invoke |
| `IXsltContextVariable` | Evaluate |
| `XslCompiledTransform` | Load, Transform |
| `XslTransform` | Load, Transform |
| `XsltArgumentList` | AddExtensionObject, AddParam, Clear, GetExtensionObject, GetParam, RemoveExtensionObject, RemoveParam |
| `XsltCompileException` | GetObjectData |
| `XsltContext` | CompareDocument, PreserveWhitespace, ResolveFunction, ResolveVariable |
| `XsltException` | GetObjectData |
| `XsltMessageEncounteredEventArgs` |  |
| `XsltMessageEncounteredEventHandler` | BeginInvoke, EndInvoke |
| `XsltSettings` |  |

