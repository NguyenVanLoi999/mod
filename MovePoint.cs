using System;

// Token: 0x02000070 RID: 112
public class MovePoint
{
	// Token: 0x060003D7 RID: 983 RVA: 0x00005BC8 File Offset: 0x00003DC8
	public MovePoint(int xEnd, int yEnd, int act, int dir)
	{
		this.xEnd = xEnd;
		this.yEnd = yEnd;
		this.dir = dir;
		this.status = act;
	}

	// Token: 0x060003D8 RID: 984 RVA: 0x00005BED File Offset: 0x00003DED
	public MovePoint(int xEnd, int yEnd)
	{
		this.xEnd = xEnd;
		this.yEnd = yEnd;
	}

	// Token: 0x040006B1 RID: 1713
	public int xEnd;

	// Token: 0x040006B2 RID: 1714
	public int yEnd;

	// Token: 0x040006B3 RID: 1715
	public int dir;

	// Token: 0x040006B4 RID: 1716
	public int cvx;

	// Token: 0x040006B5 RID: 1717
	public int cvy;

	// Token: 0x040006B6 RID: 1718
	public int status;
}
