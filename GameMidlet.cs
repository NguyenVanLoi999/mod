using System;
using UnityEngine;

// Token: 0x020000CF RID: 207
public class GameMidlet
{
	// Token: 0x06000AC9 RID: 2761 RVA: 0x00008B54 File Offset: 0x00006D54
	public GameMidlet()
	{
		this.initGame();
	}

	// Token: 0x06000ACA RID: 2762 RVA: 0x000A58E8 File Offset: 0x000A3AE8
	public void initGame()
	{
		GameMidlet.instance = this;
		MotherCanvas.instance = new MotherCanvas();
		Session_ME.gI().setHandler(Controller.gI());
		Session_ME2.gI().setHandler(Controller.gI());
		Session_ME2.isMainSession = false;
		GameMidlet.instance = this;
		GameMidlet.gameCanvas = new GameCanvas();
		GameMidlet.gameCanvas.start();
		SplashScr.loadImg();
		SplashScr.loadSplashScr();
		GameCanvas.currentScreen = new SplashScr();
	}

	// Token: 0x06000ACB RID: 2763 RVA: 0x00008B62 File Offset: 0x00006D62
	public void exit()
	{
		if (Main.typeClient == 6)
		{
			mSystem.exitWP();
		}
		else
		{
			GameCanvas.bRun = false;
			mSystem.gcc();
			this.notifyDestroyed();
		}
	}

	// Token: 0x06000ACC RID: 2764 RVA: 0x00008B8A File Offset: 0x00006D8A
	public static void sendSMS(string data, string to, Command successAction, Command failAction)
	{
		Cout.println("SEND SMS");
	}

	// Token: 0x06000ACD RID: 2765 RVA: 0x00008B96 File Offset: 0x00006D96
	public static void flatForm(string url)
	{
		Cout.LogWarning("PLATFORM REQUEST: " + url);
		Application.OpenURL(url);
	}

	// Token: 0x06000ACE RID: 2766 RVA: 0x00008BAE File Offset: 0x00006DAE
	public void notifyDestroyed()
	{
		Main.exit();
	}

	// Token: 0x06000ACF RID: 2767 RVA: 0x00008BB5 File Offset: 0x00006DB5
	public void platformRequest(string url)
	{
		Cout.LogWarning("PLATFORM REQUEST: " + url);
		Application.OpenURL(url);
	}

	// Token: 0x04001474 RID: 5236
	public static string IP = "112.213.94.23";

	// Token: 0x04001475 RID: 5237
	public static int PORT = 14445;

	// Token: 0x04001476 RID: 5238
	public static string IP2;

	// Token: 0x04001477 RID: 5239
	public static int PORT2;

	// Token: 0x04001478 RID: 5240
	public static sbyte PROVIDER;

	// Token: 0x04001479 RID: 5241
	public static int LANGUAGE;

	// Token: 0x0400147A RID: 5242
	public static string VERSION = "2.4.2";

	// Token: 0x0400147B RID: 5243
	public static int intVERSION = 241;

	// Token: 0x0400147C RID: 5244
	public static GameCanvas gameCanvas;

	// Token: 0x0400147D RID: 5245
	public static GameMidlet instance;

	// Token: 0x0400147E RID: 5246
	public static bool isConnect2;

	// Token: 0x0400147F RID: 5247
	public static bool isBackWindowsPhone;
}
