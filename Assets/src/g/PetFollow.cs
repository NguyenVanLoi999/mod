using System;

namespace Assets.src.g
{
	// Token: 0x020000BF RID: 191
	public class PetFollow
	{
		// Token: 0x0600098F RID: 2447 RVA: 0x00008129 File Offset: 0x00006329
		public PetFollow()
		{
			this.f = Res.random(0, 3);
		}

		// Token: 0x06000990 RID: 2448 RVA: 0x00008167 File Offset: 0x00006367
		public void SetImg(int fimg, int[] frameNew, int wimg, int himg)
		{
			if (fimg < 1)
			{
				return;
			}
			this.fimg = fimg;
			this.frame = frameNew;
			this.wimg = wimg;
			this.himg = himg;
		}

		// Token: 0x06000991 RID: 2449 RVA: 0x00094B8C File Offset: 0x00092D8C
		public void paint(mGraphics g)
		{
			int num = 32;
			int num2 = 32;
			int num3 = ((GameCanvas.gameTick % 10 <= 5) ? 0 : 1);
			if (this.fimg > 0)
			{
				num = this.wimg;
				num2 = this.himg;
				num3 = 0;
			}
			SmallImage.drawSmallImage(g, (int)this.smallID, this.f, this.cmx, this.cmy + 3 + num3, num, num2, (this.dir != 1) ? 2 : 0, StaticObj.VCENTER_HCENTER);
		}

		// Token: 0x06000992 RID: 2450 RVA: 0x00094C10 File Offset: 0x00092E10
		public void update()
		{
			this.moveCamera();
			if (GameCanvas.gameTick % 3 == 0)
			{
				this.f = this.frame[this.count];
				this.count++;
			}
			if (this.count >= this.frame.Length)
			{
				this.count = 0;
			}
		}

		// Token: 0x06000993 RID: 2451 RVA: 0x0000818E File Offset: 0x0000638E
		public void remove()
		{
			ServerEffect.addServerEffect(60, this.cmx, this.cmy + 3 + ((GameCanvas.gameTick % 10 <= 5) ? 0 : 1), 1);
		}

		// Token: 0x06000994 RID: 2452 RVA: 0x00094C6C File Offset: 0x00092E6C
		public void moveCamera()
		{
			if (this.cmy != this.cmtoY)
			{
				this.cmvy = this.cmtoY - this.cmy << 2;
				this.cmdy += this.cmvy;
				this.cmy += this.cmdy >> 4;
				this.cmdy &= 15;
			}
			if (this.cmx != this.cmtoX)
			{
				this.cmvx = this.cmtoX - this.cmx << 2;
				this.cmdx += this.cmvx;
				this.cmx += this.cmdx >> 4;
				this.cmdx &= 15;
			}
		}

		// Token: 0x040011C8 RID: 4552
		public short smallID;

		// Token: 0x040011C9 RID: 4553
		public Info info = new Info();

		// Token: 0x040011CA RID: 4554
		public int dir;

		// Token: 0x040011CB RID: 4555
		public int f;

		// Token: 0x040011CC RID: 4556
		public int tF;

		// Token: 0x040011CD RID: 4557
		public int cmtoY;

		// Token: 0x040011CE RID: 4558
		public int cmy;

		// Token: 0x040011CF RID: 4559
		public int cmdy;

		// Token: 0x040011D0 RID: 4560
		public int cmvy;

		// Token: 0x040011D1 RID: 4561
		public int cmyLim;

		// Token: 0x040011D2 RID: 4562
		public int cmtoX;

		// Token: 0x040011D3 RID: 4563
		public int cmx;

		// Token: 0x040011D4 RID: 4564
		public int cmdx;

		// Token: 0x040011D5 RID: 4565
		public int cmvx;

		// Token: 0x040011D6 RID: 4566
		public int cmxLim;

		// Token: 0x040011D7 RID: 4567
		public int fimg = -1;

		// Token: 0x040011D8 RID: 4568
		public int wimg;

		// Token: 0x040011D9 RID: 4569
		public int himg;

		// Token: 0x040011DA RID: 4570
		private int[] frame = new int[] { 0, 1, 2, 1 };

		// Token: 0x040011DB RID: 4571
		private int count;
	}
}
