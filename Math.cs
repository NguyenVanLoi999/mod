using System;

// Token: 0x0200000B RID: 11
public class Math
{
	// Token: 0x06000057 RID: 87 RVA: 0x00003F4A File Offset: 0x0000214A
	public static int abs(int i)
	{
		return (i <= 0) ? (-i) : i;
	}

	// Token: 0x06000058 RID: 88 RVA: 0x00003F5B File Offset: 0x0000215B
	public static int min(int x, int y)
	{
		return (x >= y) ? y : x;
	}

	// Token: 0x06000059 RID: 89 RVA: 0x00003F6B File Offset: 0x0000216B
	public static int max(int x, int y)
	{
		return (x <= y) ? y : x;
	}

	// Token: 0x0600005A RID: 90 RVA: 0x00009918 File Offset: 0x00007B18
	public static int pow(int data, int x)
	{
		int num = 1;
		for (int i = 0; i < x; i++)
		{
			num *= data;
		}
		return num;
	}

	// Token: 0x04000020 RID: 32
	public const double PI = 3.141592653589793;
}
