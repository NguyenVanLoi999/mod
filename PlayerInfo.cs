using System;

// Token: 0x02000079 RID: 121
public class PlayerInfo
{
	// Token: 0x06000417 RID: 1047 RVA: 0x00005F40 File Offset: 0x00004140
	public string getName()
	{
		return this.name;
	}

	// Token: 0x06000418 RID: 1048 RVA: 0x00005F48 File Offset: 0x00004148
	public void setMoney(int m)
	{
		this.xu = m;
		this.strMoney = GameCanvas.getMoneys(this.xu);
	}

	// Token: 0x06000419 RID: 1049 RVA: 0x00005F62 File Offset: 0x00004162
	public void setName(string name)
	{
		this.name = name;
		if (name.Length > 9)
		{
			this.showName = name.Substring(0, 8);
		}
		else
		{
			this.showName = name;
		}
	}

	// Token: 0x0600041A RID: 1050 RVA: 0x00004229 File Offset: 0x00002429
	public void paint(mGraphics g, int x, int y)
	{
	}

	// Token: 0x0600041B RID: 1051 RVA: 0x00005F92 File Offset: 0x00004192
	public int getExp()
	{
		return this.exp;
	}

	// Token: 0x04000707 RID: 1799
	public string name;

	// Token: 0x04000708 RID: 1800
	public string showName;

	// Token: 0x04000709 RID: 1801
	public string status;

	// Token: 0x0400070A RID: 1802
	public int IDDB;

	// Token: 0x0400070B RID: 1803
	private int exp;

	// Token: 0x0400070C RID: 1804
	public bool isReady;

	// Token: 0x0400070D RID: 1805
	public int xu;

	// Token: 0x0400070E RID: 1806
	public int gold;

	// Token: 0x0400070F RID: 1807
	public string strMoney = string.Empty;

	// Token: 0x04000710 RID: 1808
	public sbyte finishPosition;

	// Token: 0x04000711 RID: 1809
	public bool isMaster;

	// Token: 0x04000712 RID: 1810
	public static Image[] imgStart;

	// Token: 0x04000713 RID: 1811
	public sbyte[] indexLv;

	// Token: 0x04000714 RID: 1812
	public int onlineTime;
}
