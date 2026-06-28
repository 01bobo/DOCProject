using System;

namespace KOXP.Win32;

public class Win32Enum
{
	[Flags]
	public enum ProcessAccessFlags : uint
	{
		All = 0x1F0FFFu,
		Terminate = 1u,
		CreateThread = 2u,
		VMOperation = 8u,
		VMRead = 0x10u,
		VMWrite = 0x20u,
		DupHandle = 0x40u,
		SetInformation = 0x200u,
		QueryInformation = 0x400u,
		Synchronize = 0x100000u
	}

	public const int MEM_COMMIT = 4096;

	public const int MEM_RESERVE = 8192;

	public const int MEM_DECOMMIT = 16384;

	public const int MEM_RELEASE = 32768;

	public const int PAGE_EXECUTE_READWRITE = 64;

	public const int PAGE_READWRITE = 4;
}
