using System;

// Token: 0x0200010A RID: 266
public class Boss
{
	// Token: 0x06000AF0 RID: 2800 RVA: 0x000A6670 File Offset: 0x000A4870
	public Boss(string chatVip)
	{
		chatVip = chatVip.Replace("BOSS ", "").Replace(" vừa xuất hiện tại ", "|").Replace(" appear at ", "|");
		string[] array = chatVip.Split(new char[] { '|' });
		this.NameBoss = array[0].Trim();
		this.MapName = ((array.Length > 1) ? array[1].Trim() : "Unknown");
		this.MapId = this.GetMapID(this.MapName);
		this.AppearTime = DateTime.Now;
	}

	// Token: 0x06000AF1 RID: 2801 RVA: 0x000A670C File Offset: 0x000A490C
	public int GetMapID(string mapName)
	{
		for (int i = 0; i < TileMap.mapNames.Length; i++)
		{
			if (TileMap.mapNames[i].Equals(mapName))
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06000AF2 RID: 2802 RVA: 0x000A6740 File Offset: 0x000A4940
	public void Paint(mGraphics g, int x, int y, int align)
	{
		TimeSpan timeSpan = DateTime.Now.Subtract(this.AppearTime);
		int num = (int)timeSpan.TotalSeconds;
		mFont mFont = mFont.tahoma_7_yellow;
		if (TileMap.mapID == this.MapId)
		{
			mFont = mFont.tahoma_7_red;
			for (int i = 0; i < GameScr.vCharInMap.size(); i++)
			{
				if (((global::Char)GameScr.vCharInMap.elementAt(i)).cName.Equals(this.NameBoss))
				{
					mFont = mFont.tahoma_7b_red;
					break;
				}
			}
		}
		string text = ((num < 60) ? (num.ToString() + "s") : (timeSpan.Minutes.ToString() + "ph"));
		mFont.drawString(g, string.Concat(new string[] { this.NameBoss, " - ", this.MapName, " - ", text, " trước" }), x, y, align);
	}

	// Token: 0x040015B1 RID: 5553
	public string NameBoss;

	// Token: 0x040015B2 RID: 5554
	public string MapName;

	// Token: 0x040015B3 RID: 5555
	public int MapId;

	// Token: 0x040015B4 RID: 5556
	public DateTime AppearTime;
}
