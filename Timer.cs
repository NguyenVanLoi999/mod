using System;

// Token: 0x020000CC RID: 204
public class Timer
{
	// Token: 0x06000A6A RID: 2666 RVA: 0x000087A2 File Offset: 0x000069A2
	public static void setTimer(IActionListener actionListener, int action, long timeEllapse)
	{
		Timer.timeListener = actionListener;
		Timer.idAction = action;
		Timer.timeExecute = mSystem.currentTimeMillis() + timeEllapse;
		Timer.isON = true;
	}

	// Token: 0x06000A6B RID: 2667 RVA: 0x0009F3C8 File Offset: 0x0009D5C8
	public static void update()
	{
		long num = mSystem.currentTimeMillis();
		if (Timer.isON && num > Timer.timeExecute)
		{
			Timer.isON = false;
			try
			{
				if (Timer.idAction > 0)
				{
					GameScr.gI().actionPerform(Timer.idAction, null);
				}
			}
			catch (Exception ex)
			{
			}
		}
	}

	// Token: 0x040013A0 RID: 5024
	public static IActionListener timeListener;

	// Token: 0x040013A1 RID: 5025
	public static int idAction;

	// Token: 0x040013A2 RID: 5026
	public static long timeExecute;

	// Token: 0x040013A3 RID: 5027
	public static bool isON;
}
