using System;

// Token: 0x020000AE RID: 174
public class InfoDlg
{
	// Token: 0x060007D8 RID: 2008 RVA: 0x0000773A File Offset: 0x0000593A
	public static void show(string title, string subtitle, int delay)
	{
		if (title == null)
		{
			return;
		}
		InfoDlg.isShow = true;
		InfoDlg.title = title;
		InfoDlg.subtitke = subtitle;
		InfoDlg.delay = delay;
	}

	// Token: 0x060007D9 RID: 2009 RVA: 0x0000775B File Offset: 0x0000595B
	public static void showWait()
	{
		InfoDlg.show(mResources.PLEASEWAIT, null, 1000);
		InfoDlg.isLock = true;
	}

	// Token: 0x060007DA RID: 2010 RVA: 0x00007773 File Offset: 0x00005973
	public static void showWait(string str)
	{
		InfoDlg.show(str, null, 700);
		InfoDlg.isLock = true;
	}

	// Token: 0x060007DB RID: 2011 RVA: 0x000714E0 File Offset: 0x0006F6E0
	public static void paint(mGraphics g)
	{
		if (!InfoDlg.isShow)
		{
			return;
		}
		if (InfoDlg.isLock && InfoDlg.delay > 4990)
		{
			return;
		}
		if (GameScr.isPaintAlert)
		{
			return;
		}
		int num = 10;
		GameCanvas.paintz.paintPopUp(GameCanvas.hw - 75, num, 150, 55, g);
		if (InfoDlg.isLock)
		{
			GameCanvas.paintShukiren(GameCanvas.hw - mFont.tahoma_8b.getWidth(InfoDlg.title) / 2 - 10, num + 28, g);
			mFont.tahoma_8b.drawString(g, InfoDlg.title, GameCanvas.hw + 5, num + 21, 2);
		}
		else if (InfoDlg.subtitke != null)
		{
			mFont.tahoma_8b.drawString(g, InfoDlg.title, GameCanvas.hw, num + 13, 2);
			mFont.tahoma_7_green2.drawString(g, InfoDlg.subtitke, GameCanvas.hw, num + 30, 2);
		}
		else
		{
			mFont.tahoma_8b.drawString(g, InfoDlg.title, GameCanvas.hw, num + 21, 2);
		}
	}

	// Token: 0x060007DC RID: 2012 RVA: 0x00007787 File Offset: 0x00005987
	public static void update()
	{
		if (!InfoDlg.isShow)
		{
			return;
		}
		if (InfoDlg.delay > 0)
		{
			InfoDlg.delay--;
			if (InfoDlg.delay <= 0)
			{
				InfoDlg.hide();
			}
		}
	}

	// Token: 0x060007DD RID: 2013 RVA: 0x000077BB File Offset: 0x000059BB
	public static void hide()
	{
		InfoDlg.title = string.Empty;
		InfoDlg.subtitke = null;
		InfoDlg.isLock = false;
		InfoDlg.delay = 0;
		InfoDlg.isShow = false;
	}

	// Token: 0x04000EFC RID: 3836
	public static bool isShow;

	// Token: 0x04000EFD RID: 3837
	private static string title;

	// Token: 0x04000EFE RID: 3838
	private static string subtitke;

	// Token: 0x04000EFF RID: 3839
	public static int delay;

	// Token: 0x04000F00 RID: 3840
	public static bool isLock;
}
