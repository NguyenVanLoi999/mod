using System;

// Token: 0x020000BA RID: 186
public class MsgDlg : Dialog
{
	// Token: 0x0600086E RID: 2158 RVA: 0x00079608 File Offset: 0x00077808
	public MsgDlg()
	{
		this.padLeft = 35;
		if (GameCanvas.w <= 176)
		{
			this.padLeft = 10;
		}
		if (GameCanvas.w > 320)
		{
			this.padLeft = 80;
		}
	}

	// Token: 0x0600086F RID: 2159 RVA: 0x00007C01 File Offset: 0x00005E01
	public void pleasewait()
	{
		this.setInfo(mResources.PLEASEWAIT, null, null, null);
		GameCanvas.currentDialog = this;
		this.time = mSystem.currentTimeMillis() + 5000L;
	}

	// Token: 0x06000870 RID: 2160 RVA: 0x00007C29 File Offset: 0x00005E29
	public override void show()
	{
		GameCanvas.currentDialog = this;
		this.time = -1L;
	}

	// Token: 0x06000871 RID: 2161 RVA: 0x0007965C File Offset: 0x0007785C
	public void setInfo(string info)
	{
		this.info = mFont.tahoma_8b.splitFontArray(info, GameCanvas.w - (this.padLeft * 2 + 20));
		this.h = 80;
		if (this.info.Length >= 5)
		{
			this.h = this.info.Length * mFont.tahoma_8b.getHeight() + 20;
		}
	}

	// Token: 0x06000872 RID: 2162 RVA: 0x000796C0 File Offset: 0x000778C0
	public void setInfo(string info, Command left, Command center, Command right)
	{
		this.info = mFont.tahoma_8b.splitFontArray(info, GameCanvas.w - (this.padLeft * 2 + 20));
		this.left = left;
		this.center = center;
		this.right = right;
		this.h = 80;
		if (this.info.Length >= 5)
		{
			this.h = this.info.Length * mFont.tahoma_8b.getHeight() + 20;
		}
		if (GameCanvas.isTouch)
		{
			if (left != null)
			{
				this.left.x = GameCanvas.w / 2 - 68 - 5;
				this.left.y = GameCanvas.h - 50;
			}
			if (right != null)
			{
				this.right.x = GameCanvas.w / 2 + 5;
				this.right.y = GameCanvas.h - 50;
			}
			if (center != null)
			{
				this.center.x = GameCanvas.w / 2 - 35;
				this.center.y = GameCanvas.h - 50;
			}
		}
		this.isWait = false;
		this.time = -1L;
	}

	// Token: 0x06000873 RID: 2163 RVA: 0x000797DC File Offset: 0x000779DC
	public override void paint(mGraphics g)
	{
		g.setClip(0, 0, GameCanvas.w, GameCanvas.h);
		if (LoginScr.isContinueToLogin)
		{
			return;
		}
		int num = GameCanvas.h - this.h - 38;
		int num2 = GameCanvas.w - this.padLeft * 2;
		GameCanvas.paintz.paintPopUp(this.padLeft, num, num2, this.h, g);
		int num3 = num + (this.h - this.info.Length * mFont.tahoma_8b.getHeight()) / 2 - 2;
		if (this.isWait)
		{
			num3 += 8;
			GameCanvas.paintShukiren(GameCanvas.hw, num3 - 12, g);
		}
		int i = 0;
		int num4 = num3;
		while (i < this.info.Length)
		{
			mFont.tahoma_7b_dark.drawString(g, this.info[i], GameCanvas.hw, num4, 2);
			i++;
			num4 += mFont.tahoma_8b.getHeight();
		}
		base.paint(g);
	}

	// Token: 0x06000874 RID: 2164 RVA: 0x00007C39 File Offset: 0x00005E39
	public override void update()
	{
		base.update();
		if (this.time != -1L && mSystem.currentTimeMillis() > this.time)
		{
			GameCanvas.endDlg();
		}
	}

	// Token: 0x04001049 RID: 4169
	public string[] info;

	// Token: 0x0400104A RID: 4170
	public bool isWait;

	// Token: 0x0400104B RID: 4171
	private int h;

	// Token: 0x0400104C RID: 4172
	private int padLeft;

	// Token: 0x0400104D RID: 4173
	private long time = -1L;
}
