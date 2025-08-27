using System;

// Token: 0x0200006B RID: 107
public class Line
{
	// Token: 0x060003C7 RID: 967 RVA: 0x00005B55 File Offset: 0x00003D55
	public void setLine(int x0, int y0, int x1, int y1, int vx, int vy, bool is2Line)
	{
		this.x0 = x0;
		this.y0 = y0;
		this.x1 = x1;
		this.y1 = y1;
		this.vx = vx;
		this.vy = vy;
		this.is2Line = is2Line;
	}

	// Token: 0x060003C8 RID: 968 RVA: 0x00023FE4 File Offset: 0x000221E4
	public void update()
	{
		this.x0 += this.vx;
		this.x1 += this.vx;
		this.y0 += this.vy;
		this.y1 += this.vy;
		this.f++;
	}

	// Token: 0x060003C9 RID: 969 RVA: 0x0002404C File Offset: 0x0002224C
	public void update_not_F()
	{
		this.x0 += this.vx;
		this.x1 += this.vx;
		this.y0 += this.vy;
		this.y1 += this.vy;
	}

	// Token: 0x04000668 RID: 1640
	public int x0;

	// Token: 0x04000669 RID: 1641
	public int y0;

	// Token: 0x0400066A RID: 1642
	public int x1;

	// Token: 0x0400066B RID: 1643
	public int y1;

	// Token: 0x0400066C RID: 1644
	public int vx;

	// Token: 0x0400066D RID: 1645
	public int vy;

	// Token: 0x0400066E RID: 1646
	public int f;

	// Token: 0x0400066F RID: 1647
	public int fRe;

	// Token: 0x04000670 RID: 1648
	public int idColor;

	// Token: 0x04000671 RID: 1649
	public int type;

	// Token: 0x04000672 RID: 1650
	public bool is2Line;

	// Token: 0x04000673 RID: 1651
	public FrameImage fraImgEff;

	// Token: 0x04000674 RID: 1652
	public int[] frame;
}
