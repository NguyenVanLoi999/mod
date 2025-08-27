using System;

// Token: 0x020000CD RID: 205
public class TransportScr : mScreen, IActionListener
{
	// Token: 0x06000A6C RID: 2668 RVA: 0x0009F42C File Offset: 0x0009D62C
	public TransportScr()
	{
		this.posX = new int[this.n];
		this.posY = new int[this.n];
		for (int i = 0; i < this.n; i++)
		{
			this.posX[i] = Res.random(0, GameCanvas.w);
			this.posY[i] = i * (GameCanvas.h / this.n);
		}
		this.posX2 = new int[this.n];
		this.posY2 = new int[this.n];
		for (int j = 0; j < this.n; j++)
		{
			this.posX2[j] = Res.random(0, GameCanvas.w);
			this.posY2[j] = j * (GameCanvas.h / this.n);
		}
	}

	// Token: 0x06000A6D RID: 2669 RVA: 0x000087C2 File Offset: 0x000069C2
	public static TransportScr gI()
	{
		if (TransportScr.instance == null)
		{
			TransportScr.instance = new TransportScr();
		}
		return TransportScr.instance;
	}

	// Token: 0x06000A6E RID: 2670 RVA: 0x0009F514 File Offset: 0x0009D714
	public override void switchToMe()
	{
		if (TransportScr.ship == null)
		{
			TransportScr.ship = GameCanvas.loadImage("/mainImage/myTexture2dfutherShip.png");
		}
		if (TransportScr.taungam == null)
		{
			TransportScr.taungam = GameCanvas.loadImage("/mainImage/taungam.png");
		}
		this.isSpeed = false;
		this.transNow = false;
		if (global::Char.myCharz().checkLuong() > 0 && (int)this.type == 0)
		{
			this.center = new Command(mResources.faster, this, 1, null);
		}
		else
		{
			this.center = null;
		}
		this.currSpeed = 0;
		base.switchToMe();
	}

	// Token: 0x06000A6F RID: 2671 RVA: 0x0009F5AC File Offset: 0x0009D7AC
	public override void paint(mGraphics g)
	{
		g.setColor(((int)this.type != 0) ? 3056895 : 0);
		g.fillRect(0, 0, GameCanvas.w, GameCanvas.h);
		for (int i = 0; i < this.n; i++)
		{
			g.setColor(((int)this.type != 0) ? 11140863 : 14802654);
			g.fillRect(this.posX[i], this.posY[i], 10, 2);
		}
		if ((int)this.type == 0)
		{
			g.drawRegion(TransportScr.ship, 0, 0, 72, 95, 7, this.cmx + this.currSpeed, GameCanvas.h / 2, 3);
		}
		if ((int)this.type == 1)
		{
			g.drawRegion(TransportScr.taungam, 0, 0, 144, 79, 2, this.cmx + this.currSpeed, GameCanvas.h / 2, 3);
		}
		for (int j = 0; j < this.n; j++)
		{
			g.setColor(((int)this.type != 0) ? 7536127 : 14935011);
			g.fillRect(this.posX2[j], this.posY2[j], 18, 3);
		}
		base.paint(g);
	}

	// Token: 0x06000A70 RID: 2672 RVA: 0x0009F6FC File Offset: 0x0009D8FC
	public override void update()
	{
		if ((int)this.type == 0)
		{
			if (!this.isSpeed)
			{
				this.currSpeed = GameCanvas.w / 2 * (int)this.time / (int)this.maxTime;
			}
		}
		else
		{
			this.currSpeed += 2;
		}
		Controller.isStopReadMessage = false;
		this.cmx = (((GameCanvas.w / 2 + this.cmx) / 2 + this.cmx) / 2 + this.cmx) / 2;
		if ((int)this.type == 1)
		{
			this.cmx = 0;
		}
		for (int i = 0; i < this.n; i++)
		{
			this.posX[i] -= this.speed / 2;
			if (this.posX[i] < -20)
			{
				this.posX[i] = GameCanvas.w;
			}
		}
		for (int j = 0; j < this.n; j++)
		{
			this.posX2[j] -= this.speed;
			if (this.posX2[j] < -20)
			{
				this.posX2[j] = GameCanvas.w;
			}
		}
		if (GameCanvas.gameTick % 3 == 0)
		{
			this.speed += ((!this.isSpeed) ? 1 : 2);
		}
		if (this.speed > ((!this.isSpeed) ? 25 : 80))
		{
			this.speed = ((!this.isSpeed) ? 25 : 80);
		}
		this.curr = mSystem.currentTimeMillis();
		if (this.curr - this.last >= 1000L)
		{
			this.time += 1;
			this.last = this.curr;
		}
		if (this.isSpeed)
		{
			this.currSpeed += 3;
		}
		if (this.currSpeed >= GameCanvas.w / 2 + 30 && !this.transNow)
		{
			this.transNow = true;
			Service.gI().transportNow();
		}
		base.update();
	}

	// Token: 0x06000A71 RID: 2673 RVA: 0x000087DD File Offset: 0x000069DD
	public override void updateKey()
	{
		base.updateKey();
	}

	// Token: 0x06000A72 RID: 2674 RVA: 0x0009F918 File Offset: 0x0009DB18
	public void perform(int idAction, object p)
	{
		if (idAction == 1)
		{
			GameCanvas.startYesNoDlg(mResources.fasterQuestion, new Command(mResources.YES, this, 2, null), new Command(mResources.NO, this, 3, null));
		}
		if (idAction == 2 && global::Char.myCharz().checkLuong() > 0)
		{
			this.isSpeed = true;
			GameCanvas.endDlg();
			this.center = null;
		}
		if (idAction == 3)
		{
			GameCanvas.endDlg();
		}
	}

	// Token: 0x040013A4 RID: 5028
	public static TransportScr instance;

	// Token: 0x040013A5 RID: 5029
	public static Image ship;

	// Token: 0x040013A6 RID: 5030
	public static Image taungam;

	// Token: 0x040013A7 RID: 5031
	public sbyte type;

	// Token: 0x040013A8 RID: 5032
	public int speed = 5;

	// Token: 0x040013A9 RID: 5033
	public int[] posX;

	// Token: 0x040013AA RID: 5034
	public int[] posY;

	// Token: 0x040013AB RID: 5035
	public int[] posX2;

	// Token: 0x040013AC RID: 5036
	public int[] posY2;

	// Token: 0x040013AD RID: 5037
	private int cmx;

	// Token: 0x040013AE RID: 5038
	private int n = 20;

	// Token: 0x040013AF RID: 5039
	public short time;

	// Token: 0x040013B0 RID: 5040
	public short maxTime;

	// Token: 0x040013B1 RID: 5041
	public long last;

	// Token: 0x040013B2 RID: 5042
	public long curr;

	// Token: 0x040013B3 RID: 5043
	private bool isSpeed;

	// Token: 0x040013B4 RID: 5044
	private bool transNow;

	// Token: 0x040013B5 RID: 5045
	private int currSpeed;
}
