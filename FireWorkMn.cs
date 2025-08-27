using System;

// Token: 0x02000040 RID: 64
public class FireWorkMn
{
	// Token: 0x06000291 RID: 657 RVA: 0x000196A8 File Offset: 0x000178A8
	public FireWorkMn(int x, int y, int goc, int n)
	{
		this.x = x;
		this.y = y;
		this.goc = goc;
		this.n = n;
		for (int i = 0; i < n; i++)
		{
			this.fw.addElement(new Firework(x, y, global::Math.abs(this.rd.nextInt() % 8) + 3, i * goc, this.color[global::Math.abs(this.rd.nextInt() % this.color.Length)]));
		}
	}

	// Token: 0x06000292 RID: 658 RVA: 0x00019774 File Offset: 0x00017974
	public void paint(mGraphics g)
	{
		for (int i = 0; i < this.fw.size(); i++)
		{
			Firework firework = (Firework)this.fw.elementAt(i);
			if (firework.y < -200)
			{
				this.fw.removeElementAt(i);
			}
			firework.paint(g);
		}
	}

	// Token: 0x04000310 RID: 784
	private int x;

	// Token: 0x04000311 RID: 785
	private int y;

	// Token: 0x04000312 RID: 786
	private int goc = 1;

	// Token: 0x04000313 RID: 787
	private int n = 360;

	// Token: 0x04000314 RID: 788
	private MyRandom rd = new MyRandom();

	// Token: 0x04000315 RID: 789
	private MyVector fw = new MyVector();

	// Token: 0x04000316 RID: 790
	private int[] color = new int[] { 16711680, 16776960, 65280, 16777215, 255, 65535, 15790320, 12632256 };
}
