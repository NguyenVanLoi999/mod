using System;

// Token: 0x0200004D RID: 77
public class Arrow
{
	// Token: 0x060002CD RID: 717 RVA: 0x00005490 File Offset: 0x00003690
	public Arrow(global::Char charBelong, Arrowpaint arrp)
	{
		this.charBelong = charBelong;
		this.arrp = arrp;
	}

	// Token: 0x060002CE RID: 718 RVA: 0x0001B330 File Offset: 0x00019530
	public void update()
	{
		if (this.charBelong.mobFocus == null && this.charBelong.charFocus == null)
		{
			this.endMe();
		}
		else
		{
			if (this.charBelong.mobFocus != null)
			{
				this.axTo = this.charBelong.mobFocus.x;
				this.ayTo = this.charBelong.mobFocus.y - this.charBelong.mobFocus.h / 4;
			}
			else if (this.charBelong.charFocus != null)
			{
				this.axTo = this.charBelong.charFocus.cx;
				this.ayTo = this.charBelong.charFocus.cy - this.charBelong.charFocus.ch / 4;
			}
			int num = this.axTo - this.ax;
			int num2 = this.ayTo - this.ay;
			int num3 = 5;
			int num4 = 4;
			if (num + num2 < 60)
			{
				num4 = 3;
			}
			else if (num + num2 < 30)
			{
				num4 = 2;
			}
			if (this.ax != this.axTo)
			{
				if (num > 0 && num < num3)
				{
					this.ax = this.axTo;
				}
				else if (num < 0 && num > -num3)
				{
					this.ax = this.axTo;
				}
				else
				{
					this.avx = this.axTo - this.ax << 2;
					this.adx += this.avx;
					this.ax += this.adx >> num4;
					this.adx &= 15;
				}
			}
			if (this.ay != this.ayTo)
			{
				if (num2 > 0 && num2 < num3)
				{
					this.ay = this.ayTo;
				}
				else if (num2 < 0 && num2 > -num3)
				{
					this.ay = this.ayTo;
				}
				else
				{
					this.avy = this.ayTo - this.ay << 2;
					this.ady += this.avy;
					this.ay += this.ady >> num4;
					this.ady &= 15;
				}
			}
			int num5 = 0;
			int num6 = 0;
			int num7 = 0;
			int num8 = 0;
			if (this.charBelong.mobFocus != null)
			{
				num5 = this.axTo - this.charBelong.mobFocus.w / 4;
				num7 = this.axTo + this.charBelong.mobFocus.w / 4;
				num6 = this.ayTo - this.charBelong.mobFocus.h / 4;
				num8 = this.ayTo + this.charBelong.mobFocus.h / 4;
			}
			else if (this.charBelong.charFocus != null)
			{
				num5 = this.axTo - this.charBelong.charFocus.cw / 4;
				num7 = this.axTo + this.charBelong.charFocus.cw / 4;
				num6 = this.ayTo - this.charBelong.charFocus.ch / 4;
				num8 = this.ayTo + this.charBelong.charFocus.ch / 4;
			}
			if (this.life > 0)
			{
				this.life--;
			}
			if (this.life == 0 || (this.ax >= num5 && this.ax <= num7 && this.ay >= num6 && this.ay <= num8))
			{
				this.endMe();
			}
		}
	}

	// Token: 0x060002CF RID: 719 RVA: 0x0001B6F0 File Offset: 0x000198F0
	private void endMe()
	{
		this.charBelong.arr = null;
		this.ax = (this.ay = (this.axTo = (this.ayTo = (this.avx = (this.avy = (this.adx = (this.ady = 0)))))));
		this.charBelong.setAttack();
		if (this.charBelong.me)
		{
			this.charBelong.saveLoadPreviousSkill();
		}
	}

	// Token: 0x060002D0 RID: 720 RVA: 0x0001B778 File Offset: 0x00019978
	public void paint(mGraphics g)
	{
		int num = this.axTo - this.ax;
		int num2 = this.ayTo - this.ay;
		int num3 = Arrow.findDirIndexFromAngle(Res.angle(num, -num2));
		SmallImage.drawSmallImage(g, this.arrp.imgId[(int)Arrow.FRAME[num3]], this.ax, this.ay, Arrow.TRANSFORM[num3], mGraphics.VCENTER | mGraphics.HCENTER);
	}

	// Token: 0x060002D1 RID: 721 RVA: 0x0001B7E8 File Offset: 0x000199E8
	public static int findDirIndexFromAngle(int angle)
	{
		int i = 0;
		while (i < Arrow.ARROWINDEX.Length - 1)
		{
			if (angle >= Arrow.ARROWINDEX[i] && angle <= Arrow.ARROWINDEX[i + 1])
			{
				if (i >= 16)
				{
					return 0;
				}
				return i;
			}
			else
			{
				i++;
			}
		}
		return 0;
	}

	// Token: 0x0400037A RID: 890
	public int life;

	// Token: 0x0400037B RID: 891
	public int ax;

	// Token: 0x0400037C RID: 892
	public int ay;

	// Token: 0x0400037D RID: 893
	public int axTo;

	// Token: 0x0400037E RID: 894
	public int ayTo;

	// Token: 0x0400037F RID: 895
	public int avx;

	// Token: 0x04000380 RID: 896
	public int avy;

	// Token: 0x04000381 RID: 897
	public int adx;

	// Token: 0x04000382 RID: 898
	public int ady;

	// Token: 0x04000383 RID: 899
	public global::Char charBelong;

	// Token: 0x04000384 RID: 900
	public Arrowpaint arrp;

	// Token: 0x04000385 RID: 901
	public static sbyte[] FRAME = new sbyte[]
	{
		0, 1, 2, 1, 0, 1, 2, 1, 0, 1,
		2, 1, 0, 1, 2, 1, 0, 1, 2, 1,
		0, 1, 2, 1, 0
	};

	// Token: 0x04000386 RID: 902
	public static int[] ARROWINDEX = new int[]
	{
		0, 15, 37, 52, 75, 105, 127, 142, 165, 195,
		217, 232, 255, 285, 307, 322, 345, 370
	};

	// Token: 0x04000387 RID: 903
	public static int[] TRANSFORM = new int[]
	{
		0, 0, 0, 7, 6, 6, 6, 2, 2, 3,
		3, 4, 5, 5, 5, 1
	};
}
