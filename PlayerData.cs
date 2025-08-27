using System;

// Token: 0x020000C0 RID: 192
public class PlayerData
{
	// Token: 0x06000995 RID: 2453 RVA: 0x000081BC File Offset: 0x000063BC
	public PlayerData(int playerID, string name, short head, short body, short leg, long ppoint)
	{
		this.playerID = playerID;
		this.name = name;
		this.head = head;
		this.body = body;
		this.leg = leg;
		this.powpoint = ppoint;
	}

	// Token: 0x06000996 RID: 2454 RVA: 0x000081F1 File Offset: 0x000063F1
	public string getInfo()
	{
		return string.Concat(new object[]
		{
			this.name,
			"\n",
			mResources.power_point,
			" ",
			this.powpoint
		});
	}

	// Token: 0x040011DC RID: 4572
	public int playerID;

	// Token: 0x040011DD RID: 4573
	public string name;

	// Token: 0x040011DE RID: 4574
	public short head;

	// Token: 0x040011DF RID: 4575
	public short body;

	// Token: 0x040011E0 RID: 4576
	public short leg;

	// Token: 0x040011E1 RID: 4577
	public long powpoint;
}
