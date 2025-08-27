using System;
using System.Text;
using UnityEngine;

// Token: 0x0200001F RID: 31
public class mSystem
{
	// Token: 0x06000109 RID: 265 RVA: 0x00004229 File Offset: 0x00002429
	public static void AddIpTest()
	{
	}

	// Token: 0x0600010A RID: 266 RVA: 0x00004712 File Offset: 0x00002912
	public static void resetCurInapp()
	{
		mSystem.curINAPP = 0;
	}

	// Token: 0x0600010B RID: 267 RVA: 0x0000471A File Offset: 0x0000291A
	public static int getWidth(Image img)
	{
		if (mSystem.clientType == 5)
		{
			return img.getWidth();
		}
		return img.getWidth();
	}

	// Token: 0x0600010C RID: 268 RVA: 0x00004734 File Offset: 0x00002934
	public static int getHeight(Image img)
	{
		if (mSystem.clientType == 5)
		{
			return img.getHeight();
		}
		return img.getWidth();
	}

	// Token: 0x0600010D RID: 269 RVA: 0x0000CC64 File Offset: 0x0000AE64
	public static string getTimeCountDown(long timeStart, int secondCount, bool isOnlySecond, bool isShortText)
	{
		string text = string.Empty;
		long num = (timeStart + (long)(secondCount * 1000) - mSystem.currentTimeMillis()) / 1000L;
		if (num <= 0L)
		{
			return string.Empty;
		}
		long num2 = 0L;
		long num3 = 0L;
		long num4 = num / 60L;
		long num5 = num;
		if (isOnlySecond)
		{
			return num5 + string.Empty;
		}
		if (num >= 86400L)
		{
			num2 = num / 86400L;
			num3 = num % 86400L / 3600L;
		}
		else if (num >= 3600L)
		{
			num3 = num / 3600L;
			num4 = num % 3600L / 60L;
		}
		else if (num >= 60L)
		{
			num4 = num / 60L;
			num5 = num % 60L;
		}
		else
		{
			num5 = num;
		}
		if (isShortText)
		{
			if (num2 > 0L)
			{
				return num2 + "d";
			}
			if (num3 > 0L)
			{
				return num3 + "h";
			}
			if (num4 > 0L)
			{
				return num4 + "m";
			}
			if (num5 > 0L)
			{
				return num5 + "s";
			}
		}
		if (num2 > 0L)
		{
			if (num2 >= 10L)
			{
				if (num3 < 1L)
				{
					text = num2 + "d";
				}
				else if (num3 < 10L)
				{
					text = string.Concat(new object[] { num2, "d0", num3, "h" });
				}
				else
				{
					text = string.Concat(new object[] { num2, "d", num3, "h" });
				}
			}
			else if (num2 < 10L)
			{
				if (num3 < 1L)
				{
					text = num2 + "d";
				}
				else if (num3 < 10L)
				{
					text = string.Concat(new object[] { num2, "d0", num3, "h" });
				}
				else
				{
					text = string.Concat(new object[] { num2, "d", num3, "h" });
				}
			}
		}
		else if (num3 > 0L)
		{
			if (num3 >= 10L)
			{
				if (num4 < 1L)
				{
					text = num3 + "h";
				}
				else if (num4 < 10L)
				{
					text = string.Concat(new object[] { num3, "h0", num4, "m" });
				}
				else
				{
					text = string.Concat(new object[] { num3, "h", num4, "m" });
				}
			}
			else if (num3 < 10L)
			{
				if (num4 < 1L)
				{
					text = num3 + "h";
				}
				else if (num4 < 10L)
				{
					text = string.Concat(new object[] { num3, "h0", num4, "m" });
				}
				else
				{
					text = string.Concat(new object[] { num3, "h", num4, "m" });
				}
			}
		}
		else if (num4 > 0L)
		{
			if (num4 >= 10L)
			{
				if (num5 >= 10L)
				{
					text = string.Concat(new object[]
					{
						num4,
						"m",
						num5,
						string.Empty
					});
				}
				else if (num5 < 10L)
				{
					text = string.Concat(new object[]
					{
						num4,
						"m0",
						num5,
						string.Empty
					});
				}
			}
			else if (num4 < 10L)
			{
				if (num5 >= 10L)
				{
					text = string.Concat(new object[]
					{
						num4,
						"m",
						num5,
						string.Empty
					});
				}
				else if (num5 < 10L)
				{
					text = string.Concat(new object[]
					{
						num4,
						"m0",
						num5,
						string.Empty
					});
				}
			}
		}
		else
		{
			text = ((num5 >= 10L) ? (num5 + string.Empty) : ("0" + num5 + string.Empty));
		}
		return text;
	}

	// Token: 0x0600010E RID: 270 RVA: 0x0000D168 File Offset: 0x0000B368
	public static string numberTostring2(int aa)
	{
		string text4;
		try
		{
			string text = string.Empty;
			string text2 = string.Empty;
			string text3 = aa + string.Empty;
			if (text3.Equals(string.Empty))
			{
				text4 = text;
			}
			else
			{
				if (text3[0] == '-')
				{
					text2 = "-";
					text3 = text3.Substring(1);
				}
				for (int i = text3.Length - 1; i >= 0; i--)
				{
					if ((text3.Length - 1 - i) % 3 == 0 && text3.Length - 1 - i > 0)
					{
						text = text3[i] + "." + text;
					}
					else
					{
						text = text3[i] + text;
					}
				}
				text4 = text2 + text;
			}
		}
		catch (Exception ex)
		{
			text4 = aa + string.Empty;
		}
		return text4;
	}

	// Token: 0x0600010F RID: 271 RVA: 0x0000D270 File Offset: 0x0000B470
	public static string numberTostring(long number)
	{
		string text = string.Empty + number;
		bool flag = false;
		try
		{
			string text2 = string.Empty;
			if (number < 0L)
			{
				flag = true;
				number = -number;
				text = string.Empty + number;
			}
			int num;
			if (number >= 1000000000L)
			{
				text2 = "b";
				number /= 1000000000L;
				num = (string.Empty + number).Length;
			}
			else if (number >= 1000000L)
			{
				text2 = "m";
				number /= 1000000L;
				num = (string.Empty + number).Length;
			}
			else if (number >= 1000L)
			{
				text2 = "k";
				number /= 1000L;
				num = (string.Empty + number).Length;
			}
			else
			{
				if (flag)
				{
					return "-" + text;
				}
				return text;
			}
			int num2 = int.Parse(text.Substring(num, 2));
			if (num2 == 0)
			{
				text = text.Substring(0, num) + text2;
			}
			else if (num2 % 10 == 0)
			{
				text = text.Substring(0, num) + "," + text.Substring(num, 1) + text2;
			}
			else
			{
				text = text.Substring(0, num) + "," + text.Substring(num, 2) + text2;
			}
		}
		catch (Exception ex)
		{
		}
		if (flag)
		{
			return "-" + text;
		}
		return text;
	}

	// Token: 0x06000110 RID: 272 RVA: 0x0000474E File Offset: 0x0000294E
	public static void callHotlinePC()
	{
		Application.OpenURL("http://ngocrongonline.com/");
	}

	// Token: 0x06000111 RID: 273 RVA: 0x00004229 File Offset: 0x00002429
	public static void callHotlineJava()
	{
	}

	// Token: 0x06000112 RID: 274 RVA: 0x00004229 File Offset: 0x00002429
	public static void callHotlineIphone()
	{
	}

	// Token: 0x06000113 RID: 275 RVA: 0x00004229 File Offset: 0x00002429
	public static void callHotlineWindowsPhone()
	{
	}

	// Token: 0x06000114 RID: 276 RVA: 0x00004229 File Offset: 0x00002429
	public static void closeBanner()
	{
	}

	// Token: 0x06000115 RID: 277 RVA: 0x00004229 File Offset: 0x00002429
	public static void showBanner()
	{
	}

	// Token: 0x06000116 RID: 278 RVA: 0x00004229 File Offset: 0x00002429
	public static void createAdmob()
	{
	}

	// Token: 0x06000117 RID: 279 RVA: 0x00004229 File Offset: 0x00002429
	public static void checkAdComlete()
	{
	}

	// Token: 0x06000118 RID: 280 RVA: 0x0000475A File Offset: 0x0000295A
	public static void paintPopUp2(mGraphics g, int x, int y, int w, int h)
	{
		g.fillRect(x, y, w + 10, h, 0, 90);
	}

	// Token: 0x06000119 RID: 281 RVA: 0x0000476D File Offset: 0x0000296D
	public static void arraycopy(sbyte[] scr, int scrPos, sbyte[] dest, int destPos, int lenght)
	{
		Array.Copy(scr, scrPos, dest, destPos, lenght);
	}

	// Token: 0x0600011A RID: 282 RVA: 0x0000D42C File Offset: 0x0000B62C
	public static void arrayReplace(sbyte[] scr, int scrPos, ref sbyte[] dest, int destPos, int lenght)
	{
		if (scr == null || dest == null || scrPos + lenght > scr.Length)
		{
			return;
		}
		sbyte[] array = new sbyte[dest.Length + lenght];
		for (int i = 0; i < destPos; i++)
		{
			array[i] = dest[i];
		}
		for (int j = destPos; j < destPos + lenght; j++)
		{
			array[j] = scr[scrPos + j - destPos];
		}
		for (int k = destPos + lenght; k < array.Length; k++)
		{
			array[k] = dest[destPos + k - lenght];
		}
	}

	// Token: 0x0600011B RID: 283 RVA: 0x0000D4BC File Offset: 0x0000B6BC
	public static long currentTimeMillis()
	{
		DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
		return (DateTime.UtcNow.Ticks - dateTime.Ticks) / 10000L;
	}

	// Token: 0x0600011C RID: 284 RVA: 0x0000477A File Offset: 0x0000297A
	public static void freeData()
	{
		Resources.UnloadUnusedAssets();
		GC.Collect();
	}

	// Token: 0x0600011D RID: 285 RVA: 0x0000D4FC File Offset: 0x0000B6FC
	public static sbyte[] convertToSbyte(byte[] scr)
	{
		sbyte[] array = new sbyte[scr.Length];
		for (int i = 0; i < scr.Length; i++)
		{
			array[i] = (sbyte)scr[i];
		}
		return array;
	}

	// Token: 0x0600011E RID: 286 RVA: 0x0000D530 File Offset: 0x0000B730
	public static sbyte[] convertToSbyte(string scr)
	{
		ASCIIEncoding asciiencoding = new ASCIIEncoding();
		byte[] bytes = asciiencoding.GetBytes(scr);
		return mSystem.convertToSbyte(bytes);
	}

	// Token: 0x0600011F RID: 287 RVA: 0x00009180 File Offset: 0x00007380
	public static byte[] convetToByte(sbyte[] scr)
	{
		byte[] array = new byte[scr.Length];
		for (int i = 0; i < scr.Length; i++)
		{
			if ((int)scr[i] > 0)
			{
				array[i] = (byte)scr[i];
			}
			else
			{
				array[i] = (byte)((int)scr[i] + 256);
			}
		}
		return array;
	}

	// Token: 0x06000120 RID: 288 RVA: 0x0000D554 File Offset: 0x0000B754
	public static char[] ToCharArray(sbyte[] scr)
	{
		char[] array = new char[scr.Length];
		for (int i = 0; i < scr.Length; i++)
		{
			array[i] = (char)scr[i];
		}
		return array;
	}

	// Token: 0x06000121 RID: 289 RVA: 0x0000D588 File Offset: 0x0000B788
	public static int currentHour()
	{
		return DateTime.Now.Hour;
	}

	// Token: 0x06000122 RID: 290 RVA: 0x00004787 File Offset: 0x00002987
	public static void println(object str)
	{
		Debug.Log(str);
	}

	// Token: 0x06000123 RID: 291 RVA: 0x0000477A File Offset: 0x0000297A
	public static void gcc()
	{
		Resources.UnloadUnusedAssets();
		GC.Collect();
	}

	// Token: 0x06000124 RID: 292 RVA: 0x0000478F File Offset: 0x0000298F
	public static mSystem gI()
	{
		if (mSystem.instance == null)
		{
			mSystem.instance = new mSystem();
		}
		return mSystem.instance;
	}

	// Token: 0x06000125 RID: 293 RVA: 0x000047AA File Offset: 0x000029AA
	public static void onConnectOK()
	{
		Controller.isConnectOK = true;
	}

	// Token: 0x06000126 RID: 294 RVA: 0x000047B2 File Offset: 0x000029B2
	public static void onConnectionFail()
	{
		Controller.isConnectionFail = true;
		Debug.LogError(">>>>>>>> Controller.isConnectionFail = true;");
	}

	// Token: 0x06000127 RID: 295 RVA: 0x000047C4 File Offset: 0x000029C4
	public static void onDisconnected()
	{
		Controller.isDisconnected = true;
	}

	// Token: 0x06000128 RID: 296 RVA: 0x00004229 File Offset: 0x00002429
	public static void exitWP()
	{
	}

	// Token: 0x06000129 RID: 297 RVA: 0x0000D5A4 File Offset: 0x0000B7A4
	public static void paintFlyText(mGraphics g)
	{
		for (int i = 0; i < 5; i++)
		{
			if (GameScr.flyTextState[i] != -1)
			{
				if (GameCanvas.isPaint(GameScr.flyTextX[i], GameScr.flyTextY[i]))
				{
					if (GameScr.flyTextColor[i] == mFont.RED)
					{
						mFont.bigNumber_red.drawStringBorder(g, GameScr.flyTextString[i], GameScr.flyTextX[i], GameScr.flyTextY[i], mFont.CENTER);
					}
					else if (GameScr.flyTextColor[i] == mFont.YELLOW)
					{
						mFont.bigNumber_yellow.drawStringBorder(g, GameScr.flyTextString[i], GameScr.flyTextX[i], GameScr.flyTextY[i], mFont.CENTER);
					}
					else if (GameScr.flyTextColor[i] == mFont.GREEN)
					{
						mFont.bigNumber_green.drawStringBorder(g, GameScr.flyTextString[i], GameScr.flyTextX[i], GameScr.flyTextY[i], mFont.CENTER);
					}
					else if (GameScr.flyTextColor[i] == mFont.FATAL)
					{
						mFont.bigNumber_yellow.drawStringBorder(g, GameScr.flyTextString[i], GameScr.flyTextX[i], GameScr.flyTextY[i], mFont.CENTER, mFont.bigNumber_black);
					}
					else if (GameScr.flyTextColor[i] == mFont.FATAL_ME)
					{
						mFont.bigNumber_green.drawStringBorder(g, GameScr.flyTextString[i], GameScr.flyTextX[i], GameScr.flyTextY[i], mFont.CENTER, mFont.bigNumber_black);
					}
					else if (GameScr.flyTextColor[i] == mFont.MISS)
					{
						mFont.bigNumber_While.drawStringBorder(g, GameScr.flyTextString[i], GameScr.flyTextX[i], GameScr.flyTextY[i], mFont.CENTER, mFont.tahoma_7_grey);
					}
					else if (GameScr.flyTextColor[i] == mFont.ORANGE)
					{
						mFont.bigNumber_orange.drawStringBorder(g, GameScr.flyTextString[i], GameScr.flyTextX[i], GameScr.flyTextY[i], mFont.CENTER);
					}
					else if (GameScr.flyTextColor[i] == mFont.ADDMONEY)
					{
						mFont.bigNumber_yellow.drawStringBorder(g, GameScr.flyTextString[i], GameScr.flyTextX[i], GameScr.flyTextY[i], mFont.CENTER, mFont.bigNumber_black);
					}
					else if (GameScr.flyTextColor[i] == mFont.MISS_ME)
					{
						mFont.bigNumber_While.drawStringBorder(g, GameScr.flyTextString[i], GameScr.flyTextX[i], GameScr.flyTextY[i], mFont.CENTER, mFont.bigNumber_black);
					}
					else if (GameScr.flyTextColor[i] == mFont.HP)
					{
						mFont.bigNumber_red.drawStringBorder(g, GameScr.flyTextString[i], GameScr.flyTextX[i], GameScr.flyTextY[i], mFont.CENTER, mFont.bigNumber_black);
					}
					else if (GameScr.flyTextColor[i] == mFont.MP)
					{
						mFont.bigNumber_blue.drawStringBorder(g, GameScr.flyTextString[i], GameScr.flyTextX[i], GameScr.flyTextY[i], mFont.CENTER, mFont.bigNumber_black);
					}
				}
			}
		}
	}

	// Token: 0x0600012A RID: 298 RVA: 0x00004229 File Offset: 0x00002429
	public static void endKey()
	{
	}

	// Token: 0x0600012B RID: 299 RVA: 0x0000D894 File Offset: 0x0000BA94
	public static FrameImage getFraImage(string nameImg)
	{
		FrameImage frameImage = null;
		MainImage mainImage = null;
		if (mainImage == null)
		{
			mainImage = ImgByName.getImagePath(nameImg, ImgByName.hashImagePath);
		}
		if (mainImage.img != null)
		{
			int num = mainImage.img.getHeight() / (int)mainImage.nFrame;
			if (num < 1)
			{
				num = 1;
			}
			frameImage = new FrameImage(mainImage.img, mainImage.img.getWidth(), num);
		}
		return frameImage;
	}

	// Token: 0x0600012C RID: 300 RVA: 0x000047CC File Offset: 0x000029CC
	public static Image loadImage(string path)
	{
		return GameCanvas.loadImage(path);
	}

	// Token: 0x040000EC RID: 236
	public static bool isTest;

	// Token: 0x040000ED RID: 237
	public static string strAdmob;

	// Token: 0x040000EE RID: 238
	public static bool loadAdOk;

	// Token: 0x040000EF RID: 239
	public static string publicID;

	// Token: 0x040000F0 RID: 240
	public static string android_pack;

	// Token: 0x040000F1 RID: 241
	public static int clientType = 4;

	// Token: 0x040000F2 RID: 242
	public static sbyte LANGUAGE;

	// Token: 0x040000F3 RID: 243
	public static sbyte curINAPP;

	// Token: 0x040000F4 RID: 244
	public static sbyte maxINAPP = 5;

	// Token: 0x040000F5 RID: 245
	public const int JAVA = 1;

	// Token: 0x040000F6 RID: 246
	public const int ANDROID = 2;

	// Token: 0x040000F7 RID: 247
	public const int IP_JB = 3;

	// Token: 0x040000F8 RID: 248
	public const int PC = 4;

	// Token: 0x040000F9 RID: 249
	public const int IP_APPSTORE = 5;

	// Token: 0x040000FA RID: 250
	public const int WINDOWS_PHONE = 6;

	// Token: 0x040000FB RID: 251
	public const int GOOGLE_PLAY = 7;

	// Token: 0x040000FC RID: 252
	public static mSystem instance;

	// Token: 0x040000FD RID: 253
	internal static bool isANDROID;
}
