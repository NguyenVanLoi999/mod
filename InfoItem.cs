using System;

// Token: 0x020000AF RID: 175
public class InfoItem
{
	// Token: 0x060007DE RID: 2014 RVA: 0x000077DF File Offset: 0x000059DF
	public InfoItem(string s)
	{
		this.f = mFont.tahoma_7_green2;
		this.s = s;
		this.speed = 20;
	}

	// Token: 0x060007DF RID: 2015 RVA: 0x00007809 File Offset: 0x00005A09
	public InfoItem(string s, mFont f, int speed)
	{
		this.f = f;
		this.s = s;
		this.speed = speed;
	}

	// Token: 0x04000F01 RID: 3841
	public string s;

	// Token: 0x04000F02 RID: 3842
	private mFont f;

	// Token: 0x04000F03 RID: 3843
	public int speed = 70;

	// Token: 0x04000F04 RID: 3844
	public global::Char charInfo;

	// Token: 0x04000F05 RID: 3845
	public bool isChatServer;

	// Token: 0x04000F06 RID: 3846
	public bool isOnline;

	// Token: 0x04000F07 RID: 3847
	public int timeCount;

	// Token: 0x04000F08 RID: 3848
	public int maxTime;

	// Token: 0x04000F09 RID: 3849
	public long last;

	// Token: 0x04000F0A RID: 3850
	public long curr;
}
