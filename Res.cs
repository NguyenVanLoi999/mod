using System;
using UnityEngine;

// Token: 0x020000C3 RID: 195
public class Res
{
	// Token: 0x060009C4 RID: 2500 RVA: 0x0009831C File Offset: 0x0009651C
	public static void init()
	{
		Res.cosz = new short[91];
		Res.tanz = new int[91];
		for (int i = 0; i <= 90; i++)
		{
			Res.cosz[i] = Res.sinz[90 - i];
			if (Res.cosz[i] == 0)
			{
				Res.tanz[i] = int.MaxValue;
			}
			else
			{
				Res.tanz[i] = ((int)Res.sinz[i] << 10) / (int)Res.cosz[i];
			}
		}
	}

	// Token: 0x060009C5 RID: 2501 RVA: 0x0009839C File Offset: 0x0009659C
	public static int sin(int a)
	{
		a = Res.fixangle(a);
		if (a >= 0 && a < 90)
		{
			return (int)Res.sinz[a];
		}
		if (a >= 90 && a < 180)
		{
			return (int)Res.sinz[180 - a];
		}
		if (a >= 180 && a < 270)
		{
			return (int)(-(int)Res.sinz[a - 180]);
		}
		return (int)(-(int)Res.sinz[360 - a]);
	}

	// Token: 0x060009C6 RID: 2502 RVA: 0x0009841C File Offset: 0x0009661C
	public static int cos(int a)
	{
		a = Res.fixangle(a);
		if (a >= 0 && a < 90)
		{
			return (int)Res.cosz[a];
		}
		if (a >= 90 && a < 180)
		{
			return (int)(-(int)Res.cosz[180 - a]);
		}
		if (a >= 180 && a < 270)
		{
			return (int)(-(int)Res.cosz[a - 180]);
		}
		return (int)Res.cosz[360 - a];
	}

	// Token: 0x060009C7 RID: 2503 RVA: 0x0009849C File Offset: 0x0009669C
	public static int tan(int a)
	{
		a = Res.fixangle(a);
		if (a >= 0 && a < 90)
		{
			return Res.tanz[a];
		}
		if (a >= 90 && a < 180)
		{
			return -Res.tanz[180 - a];
		}
		if (a >= 180 && a < 270)
		{
			return Res.tanz[a - 180];
		}
		return -Res.tanz[360 - a];
	}

	// Token: 0x060009C8 RID: 2504 RVA: 0x0009851C File Offset: 0x0009671C
	public static int atan(int a)
	{
		for (int i = 0; i <= 90; i++)
		{
			if (Res.tanz[i] >= a)
			{
				return i;
			}
		}
		return 0;
	}

	// Token: 0x060009C9 RID: 2505 RVA: 0x0009854C File Offset: 0x0009674C
	public static int angle(int dx, int dy)
	{
		int num2;
		if (dx != 0)
		{
			int num = global::Math.abs((dy << 10) / dx);
			num2 = Res.atan(num);
			if (dy >= 0 && dx < 0)
			{
				num2 = 180 - num2;
			}
			if (dy < 0 && dx < 0)
			{
				num2 = 180 + num2;
			}
			if (dy < 0 && dx >= 0)
			{
				num2 = 360 - num2;
			}
		}
		else
		{
			num2 = ((dy <= 0) ? 270 : 90);
		}
		return num2;
	}

	// Token: 0x060009CA RID: 2506 RVA: 0x0000836D File Offset: 0x0000656D
	public static int fixangle(int angle)
	{
		if (angle >= 360)
		{
			angle -= 360;
		}
		if (angle < 0)
		{
			angle += 360;
		}
		return angle;
	}

	// Token: 0x060009CB RID: 2507 RVA: 0x00004226 File Offset: 0x00002426
	public static sbyte[] TakeSnapShot()
	{
		return null;
	}

	// Token: 0x060009CC RID: 2508 RVA: 0x00003C7A File Offset: 0x00001E7A
	public static void outz(string s)
	{
		if (mSystem.isTest)
		{
			Debug.Log(s);
		}
	}

	// Token: 0x060009CD RID: 2509 RVA: 0x00008394 File Offset: 0x00006594
	public static void outz(string s, int logIndex)
	{
		if (mSystem.isTest)
		{
			Debug.Log(Res.LOG_CAT[logIndex] + s);
		}
	}

	// Token: 0x060009CE RID: 2510 RVA: 0x00003C8C File Offset: 0x00001E8C
	public static void err(string s)
	{
		if (mSystem.isTest)
		{
			Debug.LogError(s);
		}
	}

	// Token: 0x060009CF RID: 2511 RVA: 0x00004229 File Offset: 0x00002429
	public static void outz2(string s)
	{
	}

	// Token: 0x060009D0 RID: 2512 RVA: 0x00004229 File Offset: 0x00002429
	public static void onScreenDebug(string s)
	{
	}

	// Token: 0x060009D1 RID: 2513 RVA: 0x00004229 File Offset: 0x00002429
	public static void paintOnScreenDebug(mGraphics g)
	{
	}

	// Token: 0x060009D2 RID: 2514 RVA: 0x00004229 File Offset: 0x00002429
	public static void updateOnScreenDebug()
	{
	}

	// Token: 0x060009D3 RID: 2515 RVA: 0x000083B2 File Offset: 0x000065B2
	public static string changeString(string str)
	{
		return str;
	}

	// Token: 0x060009D4 RID: 2516 RVA: 0x000068B5 File Offset: 0x00004AB5
	public static string replace(string _text, string _searchStr, string _replacementStr)
	{
		return _text.Replace(_searchStr, _replacementStr);
	}

	// Token: 0x060009D5 RID: 2517 RVA: 0x000083B5 File Offset: 0x000065B5
	public static int xetVX(int goc, int d)
	{
		return Res.cos(Res.fixangle(goc)) * d >> 10;
	}

	// Token: 0x060009D6 RID: 2518 RVA: 0x000083C7 File Offset: 0x000065C7
	public static int xetVY(int goc, int d)
	{
		return Res.sin(Res.fixangle(goc)) * d >> 10;
	}

	// Token: 0x060009D7 RID: 2519 RVA: 0x000083D9 File Offset: 0x000065D9
	public static int random(int a, int b)
	{
		if (a == b)
		{
			return a;
		}
		return a + Res.r.nextInt(b - a);
	}

	// Token: 0x060009D8 RID: 2520 RVA: 0x000083F3 File Offset: 0x000065F3
	public static int random(int a)
	{
		return Res.r.nextInt(a);
	}

	// Token: 0x060009D9 RID: 2521 RVA: 0x000985D0 File Offset: 0x000967D0
	public static int random_Am(int a, int b)
	{
		int num = a + Res.r.nextInt(b - a);
		if (Res.random(2) == 0)
		{
			num = -num;
		}
		return num;
	}

	// Token: 0x060009DA RID: 2522 RVA: 0x000985FC File Offset: 0x000967FC
	public static int random_Am_0(int a)
	{
		int num;
		for (num = 0; num == 0; num = Res.r.nextInt() % a)
		{
		}
		return num;
	}

	// Token: 0x060009DB RID: 2523 RVA: 0x00098624 File Offset: 0x00096824
	public static int s2tick(int currentTimeMillis)
	{
		int num = currentTimeMillis * 16 / 1000;
		if (currentTimeMillis * 16 % 1000 >= 5)
		{
			num++;
		}
		return num;
	}

	// Token: 0x060009DC RID: 2524 RVA: 0x00008400 File Offset: 0x00006600
	public static int distance(int x1, int y1, int x2, int y2)
	{
		return Res.sqrt((x1 - x2) * (x1 - x2) + (y1 - y2) * (y1 - y2));
	}

	// Token: 0x060009DD RID: 2525 RVA: 0x00008416 File Offset: 0x00006616
	public static int getDistance(int x, int y)
	{
		return Res.sqrt(x * x + y * y);
	}

	// Token: 0x060009DE RID: 2526 RVA: 0x00098654 File Offset: 0x00096854
	public static int sqrt(int a)
	{
		if (a <= 0)
		{
			return 0;
		}
		int num = (a + 1) / 2;
		int num2;
		do
		{
			num2 = num;
			num = num / 2 + a / (2 * num);
		}
		while (global::Math.abs(num2 - num) > 1);
		return num;
	}

	// Token: 0x060009DF RID: 2527 RVA: 0x000083F3 File Offset: 0x000065F3
	public static int rnd(int a)
	{
		return Res.r.nextInt(a);
	}

	// Token: 0x060009E0 RID: 2528 RVA: 0x00003F4A File Offset: 0x0000214A
	public static int abs(int i)
	{
		return (i <= 0) ? (-i) : i;
	}

	// Token: 0x060009E1 RID: 2529 RVA: 0x00008424 File Offset: 0x00006624
	public static bool inRect(int x1, int y1, int width, int height, int x2, int y2)
	{
		return x2 >= x1 && x2 <= x1 + width && y2 >= y1 && y2 <= y1 + height;
	}

	// Token: 0x060009E2 RID: 2530 RVA: 0x0009868C File Offset: 0x0009688C
	public static string[] split(string original, string separator, int count)
	{
		int num = original.IndexOf(separator);
		string[] array;
		if (num >= 0)
		{
			array = Res.split(original.Substring(num + separator.Length), separator, count + 1);
		}
		else
		{
			array = new string[count + 1];
			num = original.Length;
		}
		array[count] = original.Substring(0, num);
		return array;
	}

	// Token: 0x060009E3 RID: 2531 RVA: 0x000986E4 File Offset: 0x000968E4
	public static string formatNumber(long number)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		text = string.Empty;
		if (number >= 1000000000L)
		{
			text2 = mResources.billion;
			long num = number % 1000000000L / 100000000L;
			number /= 1000000000L;
			text = number + string.Empty;
			if (num > 0L)
			{
				string text3 = text;
				text = string.Concat(new object[] { text3, ",", num, text2 });
			}
			else
			{
				text += text2;
			}
		}
		else if (number >= 1000000L)
		{
			text2 = mResources.million;
			long num2 = number % 1000000L / 100000L;
			number /= 1000000L;
			text = number + string.Empty;
			if (num2 > 0L)
			{
				string text3 = text;
				text = string.Concat(new object[] { text3, ",", num2, text2 });
			}
			else
			{
				text += text2;
			}
		}
		else
		{
			text = number + string.Empty;
		}
		return text;
	}

	// Token: 0x060009E4 RID: 2532 RVA: 0x00098814 File Offset: 0x00096A14
	public static string formatNumber2(long number)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		text = string.Empty;
		if (number >= 1000000000L)
		{
			text2 = mResources.billion;
			long num = number % 1000000000L / 10000000L;
			number /= 1000000000L;
			text = number + string.Empty;
			if (num >= 10L)
			{
				if (num % 10L == 0L)
				{
					num /= 10L;
				}
				string text3 = text;
				text = string.Concat(new object[] { text3, ",", num, text2 });
			}
			else if (num > 0L)
			{
				string text3 = text;
				text = string.Concat(new object[] { text3, ",0", num, text2 });
			}
			else
			{
				text += text2;
			}
		}
		else if (number >= 1000000L)
		{
			text2 = mResources.million;
			long num2 = number % 1000000L / 10000L;
			number /= 1000000L;
			text = number + string.Empty;
			if (num2 >= 10L)
			{
				if (num2 % 10L == 0L)
				{
					num2 /= 10L;
				}
				string text3 = text;
				text = string.Concat(new object[] { text3, ",", num2, text2 });
			}
			else if (num2 > 0L)
			{
				string text3 = text;
				text = string.Concat(new object[] { text3, ",0", num2, text2 });
			}
			else
			{
				text += text2;
			}
		}
		else if (number >= 10000L)
		{
			text2 = "k";
			long num3 = number % 1000L / 10L;
			number /= 1000L;
			text = number + string.Empty;
			if (num3 >= 10L)
			{
				if (num3 % 10L == 0L)
				{
					num3 /= 10L;
				}
				string text3 = text;
				text = string.Concat(new object[] { text3, ",", num3, text2 });
			}
			else if (num3 > 0L)
			{
				string text3 = text;
				text = string.Concat(new object[] { text3, ",0", num3, text2 });
			}
			else
			{
				text += text2;
			}
		}
		else
		{
			text = number + string.Empty;
		}
		return text;
	}

	// Token: 0x0400125E RID: 4702
	private static short[] sinz = new short[]
	{
		0, 18, 36, 54, 71, 89, 107, 125, 143, 160,
		178, 195, 213, 230, 248, 265, 282, 299, 316, 333,
		350, 367, 384, 400, 416, 433, 449, 465, 481, 496,
		512, 527, 543, 558, 573, 587, 602, 616, 630, 644,
		658, 672, 685, 698, 711, 724, 737, 749, 761, 773,
		784, 796, 807, 818, 828, 839, 849, 859, 868, 878,
		887, 896, 904, 912, 920, 928, 935, 943, 949, 956,
		962, 968, 974, 979, 984, 989, 994, 998, 1002, 1005,
		1008, 1011, 1014, 1016, 1018, 1020, 1022, 1023, 1023, 1024,
		1024
	};

	// Token: 0x0400125F RID: 4703
	private static short[] cosz;

	// Token: 0x04001260 RID: 4704
	private static int[] tanz;

	// Token: 0x04001261 RID: 4705
	public static string[] LOG_CAT = new string[]
	{
		"<color=#ff0000ff>[  LOG_CAT  ]</color>",
		"<color=#ff0000ff>[LOG_SESSION]</color>",
		"<color=#ffff00ff>[LOG_SESSION]</color>",
		"<color=#ff0000ff>[LOG_MOBILE ]</color>",
		string.Empty
	};

	// Token: 0x04001262 RID: 4706
	public static int count;

	// Token: 0x04001263 RID: 4707
	public static bool isIcon;

	// Token: 0x04001264 RID: 4708
	public static bool isBig;

	// Token: 0x04001265 RID: 4709
	public static MyVector debug = new MyVector();

	// Token: 0x04001266 RID: 4710
	public static MyRandom r = new MyRandom();
}
