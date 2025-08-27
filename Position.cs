using System;

// Token: 0x0200007D RID: 125
public class Position
{
	// Token: 0x0600043B RID: 1083 RVA: 0x0000607C File Offset: 0x0000427C
	public Position()
	{
		this.x = 0;
		this.y = 0;
	}

	// Token: 0x0600043C RID: 1084 RVA: 0x00006092 File Offset: 0x00004292
	public Position(int x, int y, int anchor)
	{
		this.x = x;
		this.y = y;
		this.anchor = anchor;
	}

	// Token: 0x0600043D RID: 1085 RVA: 0x000060AF File Offset: 0x000042AF
	public Position(int x, int y)
	{
		this.x = x;
		this.y = y;
	}

	// Token: 0x0600043E RID: 1086 RVA: 0x000060C5 File Offset: 0x000042C5
	public void setPosTo(int xT, int yT)
	{
		this.xTo = (short)xT;
		this.yTo = (short)yT;
		this.distant = (short)Res.distance(this.x, this.y, (int)this.xTo, (int)this.yTo);
	}

	// Token: 0x0600043F RID: 1087 RVA: 0x000282C8 File Offset: 0x000264C8
	public int translate()
	{
		if (this.x == (int)this.xTo && this.y == (int)this.yTo)
		{
			return -1;
		}
		if (global::Math.abs(((int)this.xTo - this.x) / 2) <= 1 && global::Math.abs(((int)this.yTo - this.y) / 2) <= 1)
		{
			this.x = (int)this.xTo;
			this.y = (int)this.yTo;
			return 0;
		}
		if (this.x != (int)this.xTo)
		{
			this.x += ((int)this.xTo - this.x) / 2;
		}
		if (this.y != (int)this.yTo)
		{
			this.y += ((int)this.yTo - this.y) / 2;
		}
		if (Res.distance(this.x, this.y, (int)this.xTo, (int)this.yTo) <= (int)(this.distant / 5))
		{
			return 2;
		}
		return 1;
	}

	// Token: 0x06000440 RID: 1088 RVA: 0x000060FB File Offset: 0x000042FB
	public void update()
	{
		this.layer.update();
	}

	// Token: 0x06000441 RID: 1089 RVA: 0x00006108 File Offset: 0x00004308
	public void paint(mGraphics g)
	{
		this.layer.paint(g, this.x, this.y);
	}

	// Token: 0x0400076F RID: 1903
	public int x;

	// Token: 0x04000770 RID: 1904
	public int y;

	// Token: 0x04000771 RID: 1905
	public int anchor;

	// Token: 0x04000772 RID: 1906
	public int g;

	// Token: 0x04000773 RID: 1907
	public int v;

	// Token: 0x04000774 RID: 1908
	public int w;

	// Token: 0x04000775 RID: 1909
	public int h;

	// Token: 0x04000776 RID: 1910
	public int color;

	// Token: 0x04000777 RID: 1911
	public int limitY;

	// Token: 0x04000778 RID: 1912
	public Layer layer;

	// Token: 0x04000779 RID: 1913
	public short yTo;

	// Token: 0x0400077A RID: 1914
	public short xTo;

	// Token: 0x0400077B RID: 1915
	public short distant;
}
