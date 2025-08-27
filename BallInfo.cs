using System;

// Token: 0x0200009E RID: 158
public class BallInfo
{
	// Token: 0x060005C7 RID: 1479 RVA: 0x0004B084 File Offset: 0x00049284
	public void SetChar()
	{
		this.cFocus = new global::Char();
		this.cFocus.charID = Res.random(-999, -800);
		this.cFocus.head = -1;
		this.cFocus.body = -1;
		this.cFocus.leg = -1;
		this.cFocus.bag = -1;
		this.cFocus.cName = string.Empty;
		this.cFocus.cHP = (this.cFocus.cHPFull = 20L);
	}

	// Token: 0x060005C8 RID: 1480 RVA: 0x00006ABD File Offset: 0x00004CBD
	public void UpdChar()
	{
		this.cFocus.cx = this.x;
		this.cFocus.cy = this.y;
	}

	// Token: 0x04000A69 RID: 2665
	public int x;

	// Token: 0x04000A6A RID: 2666
	public int y;

	// Token: 0x04000A6B RID: 2667
	public int xTo = -999;

	// Token: 0x04000A6C RID: 2668
	public int yTo = -999;

	// Token: 0x04000A6D RID: 2669
	public int count;

	// Token: 0x04000A6E RID: 2670
	public int vy;

	// Token: 0x04000A6F RID: 2671
	public int vx;

	// Token: 0x04000A70 RID: 2672
	public int dir;

	// Token: 0x04000A71 RID: 2673
	public int idImg;

	// Token: 0x04000A72 RID: 2674
	public bool isPaint = true;

	// Token: 0x04000A73 RID: 2675
	public bool isDone;

	// Token: 0x04000A74 RID: 2676
	public bool isSetImg;

	// Token: 0x04000A75 RID: 2677
	public global::Char cFocus;
}
