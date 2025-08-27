using System;

// Token: 0x02000069 RID: 105
public class ItemTime
{
	// Token: 0x060003B7 RID: 951 RVA: 0x00005B1C File Offset: 0x00003D1C
	public ItemTime()
	{
	}

	// Token: 0x060003B8 RID: 952 RVA: 0x00023A5C File Offset: 0x00021C5C
	public ItemTime(short idIcon, int s)
	{
		this.idIcon = idIcon;
		this.minute = s / 60;
		this.second = s % 60;
		this.time = s;
		this.coutTime = s;
		this.curr = (this.last = mSystem.currentTimeMillis());
		this.isPaint_coolDownBar = idIcon == 14;
	}

	// Token: 0x060003B9 RID: 953 RVA: 0x00023AC0 File Offset: 0x00021CC0
	public void initTimeText(sbyte id, string text, int time)
	{
		if (time == -1)
		{
			this.dontClear = true;
		}
		else
		{
			this.dontClear = false;
		}
		this.isText = true;
		this.minute = time / 60;
		this.second = time % 60;
		this.idIcon = (short)id;
		this.time = time;
		this.coutTime = time;
		this.text = text;
		this.curr = (this.last = mSystem.currentTimeMillis());
		this.isPaint_coolDownBar = this.idIcon == 14;
	}

	// Token: 0x060003BA RID: 954 RVA: 0x00023B44 File Offset: 0x00021D44
	public void initTime(int time, bool isText)
	{
		this.minute = time / 60;
		this.second = time % 60;
		this.time = time;
		this.coutTime = time;
		this.isText = isText;
		this.curr = (this.last = mSystem.currentTimeMillis());
	}

	// Token: 0x060003BB RID: 955 RVA: 0x00023B90 File Offset: 0x00021D90
	public static bool isExistItem(int id)
	{
		for (int i = 0; i < global::Char.vItemTime.size(); i++)
		{
			ItemTime itemTime = (ItemTime)global::Char.vItemTime.elementAt(i);
			if ((int)itemTime.idIcon == id)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060003BC RID: 956 RVA: 0x00023BD8 File Offset: 0x00021DD8
	public static ItemTime getMessageById(int id)
	{
		for (int i = 0; i < GameScr.textTime.size(); i++)
		{
			ItemTime itemTime = (ItemTime)GameScr.textTime.elementAt(i);
			if ((int)itemTime.idIcon == id)
			{
				return itemTime;
			}
		}
		return null;
	}

	// Token: 0x060003BD RID: 957 RVA: 0x00023C20 File Offset: 0x00021E20
	public static bool isExistMessage(int id)
	{
		for (int i = 0; i < GameScr.textTime.size(); i++)
		{
			ItemTime itemTime = (ItemTime)GameScr.textTime.elementAt(i);
			if ((int)itemTime.idIcon == id)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060003BE RID: 958 RVA: 0x00023C68 File Offset: 0x00021E68
	public static ItemTime getItemById(int id)
	{
		for (int i = 0; i < global::Char.vItemTime.size(); i++)
		{
			ItemTime itemTime = (ItemTime)global::Char.vItemTime.elementAt(i);
			if ((int)itemTime.idIcon == id)
			{
				return itemTime;
			}
		}
		return null;
	}

	// Token: 0x060003BF RID: 959 RVA: 0x00023CB0 File Offset: 0x00021EB0
	public void initTime(int time)
	{
		this.minute = time / 60;
		this.second = time % 60;
		this.coutTime = time;
		this.curr = (this.last = mSystem.currentTimeMillis());
	}

	// Token: 0x060003C0 RID: 960 RVA: 0x00023CEC File Offset: 0x00021EEC
	public void paint(mGraphics g, int x, int y)
	{
		SmallImage.drawSmallImage(g, (int)this.idIcon, x, y, 0, 3);
		string text = string.Empty;
		text = this.minute + "'";
		if (this.minute == 0)
		{
			text = this.second + "s";
		}
		mFont.tahoma_7b_white.drawString(g, text, x, y + 15, 2, mFont.tahoma_7b_dark);
	}

	// Token: 0x060003C1 RID: 961 RVA: 0x00023D60 File Offset: 0x00021F60
	public void paintText(mGraphics g, int x, int y)
	{
		if (this.isPaint_coolDownBar)
		{
			if (global::Char.myCharz() != null)
			{
				int num = 80;
				int num2 = GameCanvas.w / 2 - num / 2;
				int num3 = GameCanvas.h - 80;
				g.setColor(8421504);
				g.fillRect(num2, num3, num, 2);
				g.setColor(16777215);
				if (this.per > 0)
				{
					g.fillRect(num2, num3, num * this.per / 100, 2);
				}
			}
		}
		else
		{
			string text = string.Empty;
			text = this.minute + "'";
			if (this.minute < 1)
			{
				text = this.second + "s";
			}
			if (this.minute < 0)
			{
				text = string.Empty;
			}
			if (this.dontClear)
			{
				text = string.Empty;
			}
			mFont.tahoma_7b_white.drawString(g, this.text + " " + text, x, y, 0, mFont.tahoma_7b_dark);
		}
	}

	// Token: 0x060003C2 RID: 962 RVA: 0x00023E64 File Offset: 0x00022064
	public void update()
	{
		this.curr = mSystem.currentTimeMillis();
		if (this.curr - this.last >= 1000L)
		{
			this.last = mSystem.currentTimeMillis();
			this.second--;
			this.coutTime--;
			if (this.second <= 0)
			{
				this.second = 60;
				this.minute--;
			}
			if (this.time > 0)
			{
				this.per = this.coutTime * 100 / this.time;
			}
		}
		if (this.minute < 0 && !this.isText)
		{
			global::Char.vItemTime.removeElement(this);
		}
		if (this.minute < 0 && this.isText && !this.dontClear)
		{
			GameScr.textTime.removeElement(this);
		}
	}

	// Token: 0x04000647 RID: 1607
	public short idIcon;

	// Token: 0x04000648 RID: 1608
	public int second;

	// Token: 0x04000649 RID: 1609
	public int minute;

	// Token: 0x0400064A RID: 1610
	private long curr;

	// Token: 0x0400064B RID: 1611
	private long last;

	// Token: 0x0400064C RID: 1612
	private bool isText;

	// Token: 0x0400064D RID: 1613
	private bool dontClear;

	// Token: 0x0400064E RID: 1614
	private string text;

	// Token: 0x0400064F RID: 1615
	private bool isPaint_coolDownBar;

	// Token: 0x04000650 RID: 1616
	public int time;

	// Token: 0x04000651 RID: 1617
	public int coutTime;

	// Token: 0x04000652 RID: 1618
	private int per = 100;
}
