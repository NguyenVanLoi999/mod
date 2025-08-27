using System;

// Token: 0x020000D0 RID: 208
public class GamePad
{
	// Token: 0x06000AD1 RID: 2769 RVA: 0x000A5958 File Offset: 0x000A3B58
	public GamePad()
	{
		this.R = 28;
		if (GameCanvas.w < 300)
		{
			this.isSmallGamePad = true;
			this.isMediumGamePad = false;
			this.isLargeGamePad = false;
		}
		if (GameCanvas.w >= 300 && GameCanvas.w <= 380)
		{
			this.isSmallGamePad = false;
			this.isMediumGamePad = true;
			this.isLargeGamePad = false;
		}
		if (GameCanvas.w > 380)
		{
			this.isSmallGamePad = false;
			this.isMediumGamePad = false;
			this.isLargeGamePad = true;
		}
		if (!this.isLargeGamePad)
		{
			this.xZone = 0;
			this.wZone = GameCanvas.hw;
			this.yZone = GameCanvas.hh >> 1;
			this.hZone = GameCanvas.h - 80;
		}
		else
		{
			this.xZone = 0;
			this.wZone = GameCanvas.hw / 4 * 3 - 20;
			this.yZone = GameCanvas.hh >> 1;
			this.hZone = GameCanvas.h;
			if (mSystem.clientType == 2)
			{
				this.xZone = 0;
				this.yZone = (GameCanvas.h >> 1) + 40;
				this.wZone = GameCanvas.hw / 4 * 3 - 40;
				this.hZone = GameCanvas.h;
			}
		}
	}

	// Token: 0x06000AD2 RID: 2770 RVA: 0x000A5A9C File Offset: 0x000A3C9C
	public void update()
	{
		try
		{
			if (GameScr.isAnalog != 0)
			{
				if (GameCanvas.isPointerDown && !GameCanvas.isPointerJustRelease)
				{
					this.xTemp = GameCanvas.pxFirst;
					this.yTemp = GameCanvas.pyFirst;
					if (this.xTemp >= this.xZone && this.xTemp <= this.wZone && this.yTemp >= this.yZone && this.yTemp <= this.hZone)
					{
						if (!this.isGamePad)
						{
							this.xC = (this.xM = this.xTemp);
							this.yC = (this.yM = this.yTemp);
						}
						this.isGamePad = true;
						this.deltaX = GameCanvas.px - this.xC;
						this.deltaY = GameCanvas.py - this.yC;
						this.delta = global::Math.pow(this.deltaX, 2) + global::Math.pow(this.deltaY, 2);
						this.d = Res.sqrt(this.delta);
						if (global::Math.abs(this.deltaX) > 4 || global::Math.abs(this.deltaY) > 4)
						{
							this.angle = Res.angle(this.deltaX, this.deltaY);
							if (!GameCanvas.isPointerHoldIn(this.xC - this.R, this.yC - this.R, 2 * this.R, 2 * this.R))
							{
								if (this.d != 0)
								{
									this.yM = this.deltaY * this.R / this.d;
									this.xM = this.deltaX * this.R / this.d;
									this.xM += this.xC;
									this.yM += this.yC;
									if (!Res.inRect(this.xC - this.R, this.yC - this.R, 2 * this.R, 2 * this.R, this.xM, this.yM))
									{
										this.xM = this.xMLast;
										this.yM = this.yMLast;
									}
									else
									{
										this.xMLast = this.xM;
										this.yMLast = this.yM;
									}
								}
								else
								{
									this.xM = this.xMLast;
									this.yM = this.yMLast;
								}
							}
							else
							{
								this.xM = GameCanvas.px;
								this.yM = GameCanvas.py;
							}
							this.resetHold();
							if (this.checkPointerMove(2))
							{
								if ((this.angle <= 360 && this.angle >= 340) || (this.angle >= 0 && this.angle <= 20))
								{
									GameCanvas.keyHold[(!Main.isPC) ? 6 : 24] = true;
									GameCanvas.keyPressed[(!Main.isPC) ? 6 : 24] = true;
								}
								else if (this.angle > 40 && this.angle < 70)
								{
									GameCanvas.keyHold[(!Main.isPC) ? 6 : 24] = true;
									GameCanvas.keyPressed[(!Main.isPC) ? 6 : 24] = true;
								}
								else if (this.angle >= 70 && this.angle <= 110)
								{
									GameCanvas.keyHold[(!Main.isPC) ? 8 : 22] = true;
									GameCanvas.keyPressed[(!Main.isPC) ? 8 : 22] = true;
								}
								else if (this.angle > 110 && this.angle < 120)
								{
									GameCanvas.keyHold[(!Main.isPC) ? 4 : 23] = true;
									GameCanvas.keyPressed[(!Main.isPC) ? 4 : 23] = true;
								}
								else if (this.angle >= 120 && this.angle <= 200)
								{
									GameCanvas.keyHold[(!Main.isPC) ? 4 : 23] = true;
									GameCanvas.keyPressed[(!Main.isPC) ? 4 : 23] = true;
								}
								else if (this.angle > 200 && this.angle < 250)
								{
									GameCanvas.keyHold[(!Main.isPC) ? 2 : 21] = true;
									GameCanvas.keyPressed[(!Main.isPC) ? 2 : 21] = true;
									GameCanvas.keyHold[(!Main.isPC) ? 4 : 23] = true;
									GameCanvas.keyPressed[(!Main.isPC) ? 4 : 23] = true;
								}
								else if (this.angle >= 250 && this.angle <= 290)
								{
									GameCanvas.keyHold[(!Main.isPC) ? 2 : 21] = true;
									GameCanvas.keyPressed[(!Main.isPC) ? 2 : 21] = true;
								}
								else if (this.angle > 290 && this.angle < 340)
								{
									GameCanvas.keyHold[(!Main.isPC) ? 2 : 21] = true;
									GameCanvas.keyPressed[(!Main.isPC) ? 2 : 21] = true;
									GameCanvas.keyHold[(!Main.isPC) ? 6 : 24] = true;
									GameCanvas.keyPressed[(!Main.isPC) ? 6 : 24] = true;
								}
							}
							else
							{
								this.resetHold();
							}
						}
					}
				}
				else
				{
					this.xM = (this.xC = 45);
					if (!this.isLargeGamePad)
					{
						this.yM = (this.yC = GameCanvas.h - 90);
					}
					else
					{
						this.yM = (this.yC = GameCanvas.h - 45);
					}
					this.isGamePad = false;
					this.resetHold();
				}
			}
		}
		catch (Exception ex)
		{
		}
	}

	// Token: 0x06000AD3 RID: 2771 RVA: 0x000A60F8 File Offset: 0x000A42F8
	private bool checkPointerMove(int distance)
	{
		if (GameScr.isAnalog == 0)
		{
			return false;
		}
		if (global::Char.myCharz().statusMe == 3)
		{
			return true;
		}
		try
		{
			for (int i = 2; i > 0; i--)
			{
				int num = GameCanvas.arrPos[i].x - GameCanvas.arrPos[i - 1].x;
				int num2 = GameCanvas.arrPos[i].y - GameCanvas.arrPos[i - 1].y;
				if (Res.abs(num) > distance && Res.abs(num2) > distance)
				{
					return false;
				}
			}
		}
		catch (Exception ex)
		{
		}
		return true;
	}

	// Token: 0x06000AD4 RID: 2772 RVA: 0x00008BF7 File Offset: 0x00006DF7
	private void resetHold()
	{
		GameCanvas.clearKeyHold();
	}

	// Token: 0x06000AD5 RID: 2773 RVA: 0x000A61AC File Offset: 0x000A43AC
	public void paint(mGraphics g)
	{
		if (GameScr.isAnalog == 0)
		{
			return;
		}
		this.xZone = 0;
		this.yZone = (GameCanvas.h >> 1) + 40;
		this.wZone = GameCanvas.hw / 4 * 3 - 40;
		this.hZone = GameCanvas.h;
		g.drawImage(GameScr.imgAnalog1, this.xC, this.yC, mGraphics.HCENTER | mGraphics.VCENTER);
		g.drawImage(GameScr.imgAnalog2, this.xM, this.yM, mGraphics.HCENTER | mGraphics.VCENTER);
	}

	// Token: 0x06000AD6 RID: 2774 RVA: 0x00008BFE File Offset: 0x00006DFE
	public bool disableCheckDrag()
	{
		return GameScr.isAnalog != 0 && this.isGamePad;
	}

	// Token: 0x06000AD7 RID: 2775 RVA: 0x000A623C File Offset: 0x000A443C
	public bool disableClickMove()
	{
		bool flag;
		try
		{
			if (GameScr.isAnalog == 0)
			{
				flag = false;
			}
			else
			{
				bool flag2 = (GameCanvas.px >= this.xZone && GameCanvas.px <= this.xZone + this.wZone && GameCanvas.py >= this.yZone && GameCanvas.py <= this.yZone + this.hZone) || (GameCanvas.px >= this.xZone && GameCanvas.px <= GameCanvas.w && GameCanvas.py >= this.yZone && GameCanvas.py <= this.yZone + this.hZone) || GameCanvas.px >= GameCanvas.w - 50;
				flag = flag2;
			}
		}
		catch (Exception ex)
		{
			flag = false;
		}
		return flag;
	}

	// Token: 0x04001480 RID: 5248
	private int xC;

	// Token: 0x04001481 RID: 5249
	private int yC;

	// Token: 0x04001482 RID: 5250
	private int xM;

	// Token: 0x04001483 RID: 5251
	private int yM;

	// Token: 0x04001484 RID: 5252
	private int xMLast;

	// Token: 0x04001485 RID: 5253
	private int yMLast;

	// Token: 0x04001486 RID: 5254
	private int R;

	// Token: 0x04001487 RID: 5255
	private int r;

	// Token: 0x04001488 RID: 5256
	private int d;

	// Token: 0x04001489 RID: 5257
	private int xTemp;

	// Token: 0x0400148A RID: 5258
	private int yTemp;

	// Token: 0x0400148B RID: 5259
	private int deltaX;

	// Token: 0x0400148C RID: 5260
	private int deltaY;

	// Token: 0x0400148D RID: 5261
	private int delta;

	// Token: 0x0400148E RID: 5262
	private int angle;

	// Token: 0x0400148F RID: 5263
	public int xZone;

	// Token: 0x04001490 RID: 5264
	public int yZone;

	// Token: 0x04001491 RID: 5265
	public int wZone;

	// Token: 0x04001492 RID: 5266
	public int hZone;

	// Token: 0x04001493 RID: 5267
	private bool isGamePad;

	// Token: 0x04001494 RID: 5268
	public bool isSmallGamePad;

	// Token: 0x04001495 RID: 5269
	public bool isMediumGamePad;

	// Token: 0x04001496 RID: 5270
	public bool isLargeGamePad;
}
