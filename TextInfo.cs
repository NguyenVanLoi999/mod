using System;

// Token: 0x02000095 RID: 149
public class TextInfo
{
	// Token: 0x060004C2 RID: 1218 RVA: 0x000067E2 File Offset: 0x000049E2
	public static void reset()
	{
		TextInfo.dx = 0;
		TextInfo.tx = 0;
		TextInfo.isBack = false;
	}

	// Token: 0x060004C3 RID: 1219 RVA: 0x0002F698 File Offset: 0x0002D898
	public static void paint(mGraphics g, string str, int x, int y, int w, int h, mFont f)
	{
		if (TextInfo.wStr != f.getWidth(str) || !TextInfo.laststring.Equals(str))
		{
			TextInfo.laststring = str;
			TextInfo.dx = 0;
			TextInfo.wStr = f.getWidth(str);
			TextInfo.isBack = false;
			TextInfo.tx = 0;
		}
		g.setClip(x, y, w, h);
		if (TextInfo.wStr > w)
		{
			f.drawString(g, str, x - TextInfo.dx, y, 0);
		}
		else
		{
			f.drawString(g, str, x + w / 2, y, 2);
		}
		GameCanvas.resetTrans(g);
		if (TextInfo.wStr > w)
		{
			if (!TextInfo.isBack)
			{
				TextInfo.tx++;
				if (TextInfo.tx > 50)
				{
					TextInfo.dx++;
					if (TextInfo.dx >= TextInfo.wStr)
					{
						TextInfo.tx = 0;
						TextInfo.dx = -w + 30;
						TextInfo.isBack = true;
					}
				}
			}
			else
			{
				if (TextInfo.dx < 0)
				{
					int num = w + TextInfo.dx >> 1;
					TextInfo.dx += num;
				}
				if (TextInfo.dx > 0)
				{
					TextInfo.dx = 0;
				}
				if (TextInfo.dx == 0)
				{
					TextInfo.tx++;
					if (TextInfo.tx == 50)
					{
						TextInfo.tx = 0;
						TextInfo.isBack = false;
					}
				}
			}
		}
	}

	// Token: 0x04000843 RID: 2115
	public static int dx;

	// Token: 0x04000844 RID: 2116
	public static int tx;

	// Token: 0x04000845 RID: 2117
	public static int wStr;

	// Token: 0x04000846 RID: 2118
	public static bool isBack;

	// Token: 0x04000847 RID: 2119
	public static string laststring = string.Empty;
}
