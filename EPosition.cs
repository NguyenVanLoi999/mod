using System;

// Token: 0x02000038 RID: 56
public class EPosition
{
	// Token: 0x06000254 RID: 596 RVA: 0x0000513B File Offset: 0x0000333B
	public EPosition(int x, int y)
	{
		this.x = x;
		this.y = y;
	}

	// Token: 0x06000255 RID: 597 RVA: 0x0000515F File Offset: 0x0000335F
	public EPosition(int x, int y, int fol)
	{
		this.x = x;
		this.y = y;
		this.follow = (sbyte)fol;
	}

	// Token: 0x06000256 RID: 598 RVA: 0x0000518B File Offset: 0x0000338B
	public EPosition()
	{
	}

	// Token: 0x04000292 RID: 658
	public int x;

	// Token: 0x04000293 RID: 659
	public int y;

	// Token: 0x04000294 RID: 660
	public int anchor;

	// Token: 0x04000295 RID: 661
	public sbyte follow;

	// Token: 0x04000296 RID: 662
	public sbyte count;

	// Token: 0x04000297 RID: 663
	public sbyte dir = 1;

	// Token: 0x04000298 RID: 664
	public short index = -1;
}
