using System;

namespace Assets.src.g
{
	// Token: 0x020000B6 RID: 182
	internal class Mabu : global::Char
	{
		// Token: 0x0600081E RID: 2078 RVA: 0x000079F5 File Offset: 0x00005BF5
		public Mabu()
		{
			this.getData1();
			this.getData2();
		}

		// Token: 0x0600081F RID: 2079 RVA: 0x00074954 File Offset: 0x00072B54
		public void eat(int id)
		{
			this.effEat = new Effect(105, this.cx, this.cy + 20, 2, 1, -1);
			EffecMn.addEff(this.effEat);
			if (id == global::Char.myCharz().charID)
			{
				this.focus = global::Char.myCharz();
			}
			else
			{
				this.focus = GameScr.findCharInMap(id);
			}
		}

		// Token: 0x06000820 RID: 2080 RVA: 0x000749B8 File Offset: 0x00072BB8
		public new void checkFrameTick(int[] array)
		{
			if ((int)this.skillID == 0)
			{
				if (this.tick == 11)
				{
					this.addFoot = true;
					Effect effect = new Effect(19, this.cx, this.cy + 20, 2, 1, -1);
					EffecMn.addEff(effect);
				}
				if (this.tick >= array.Length - 1)
				{
					this.skillID = 2;
					return;
				}
			}
			if ((int)this.skillID == 1 && this.tick == array.Length - 1)
			{
				this.skillID = 3;
				this.cy -= 15;
				return;
			}
			this.tick++;
			if (this.tick > array.Length - 1)
			{
				this.tick = 0;
			}
			this.frame = array[this.tick];
		}

		// Token: 0x06000821 RID: 2081 RVA: 0x00074A84 File Offset: 0x00072C84
		public void getData1()
		{
			Mabu.data1 = null;
			Mabu.data1 = new EffectData();
			string text = string.Concat(new object[]
			{
				"/x",
				mGraphics.zoomLevel,
				"/effectdata/",
				102,
				"/data"
			});
			try
			{
				Mabu.data1.readData2(text);
				Mabu.data1.img = GameCanvas.loadImage("/effectdata/" + 102 + "/img.png");
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x00074B28 File Offset: 0x00072D28
		public void setSkill(sbyte id, short x, short y, global::Char[] charHit, long[] damageHit)
		{
			this.skillID = id;
			this.xTo = (int)x;
			this.yTo = (int)y;
			this.lastDir = this.cdir;
			this.cdir = ((this.xTo <= this.cx) ? (-1) : 1);
			this.charAttack = charHit;
			this.damageAttack = damageHit;
		}

		// Token: 0x06000823 RID: 2083 RVA: 0x00074B84 File Offset: 0x00072D84
		public void getData2()
		{
			Mabu.data2 = null;
			Mabu.data2 = new EffectData();
			string text = string.Concat(new object[]
			{
				"/x",
				mGraphics.zoomLevel,
				"/effectdata/",
				103,
				"/data"
			});
			try
			{
				Mabu.data2.readData2(text);
				Mabu.data2.img = GameCanvas.loadImage("/effectdata/" + 103 + "/img.png");
				Res.outz("read xong data");
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000824 RID: 2084 RVA: 0x00074C34 File Offset: 0x00072E34
		public override void update()
		{
			if (this.focus != null)
			{
				if (this.effEat.t >= 30)
				{
					this.effEat.x += (this.cx - this.effEat.x) / 4;
					this.effEat.y += (this.cy - this.effEat.y) / 4;
					this.focus.cx = this.effEat.x;
					this.focus.cy = this.effEat.y;
					this.focus.isMabuHold = true;
				}
				else
				{
					this.effEat.trans = ((this.effEat.x <= this.focus.cx) ? 0 : 1);
					this.effEat.x += (this.focus.cx - this.effEat.x) / 3;
					this.effEat.y += (this.focus.cy - this.effEat.y) / 3;
				}
			}
			if ((int)this.skillID != -1)
			{
				if ((int)this.skillID == 0 && this.addFoot && GameCanvas.gameTick % 2 == 0)
				{
					this.dx += ((this.xTo <= this.cx) ? (-30) : 30);
					EffecMn.addEff(new Effect(103, this.cx + this.dx, this.cy + 20, 2, 1, -1)
					{
						trans = ((this.xTo <= this.cx) ? 1 : 0)
					});
					if ((this.cdir == 1 && this.cx + this.dx >= this.xTo) || (this.cdir == -1 && this.cx + this.dx <= this.xTo))
					{
						this.addFoot = false;
						this.skillID = -1;
						this.dx = 0;
						this.tick = 0;
						this.cdir = this.lastDir;
						for (int i = 0; i < this.charAttack.Length; i++)
						{
							this.charAttack[i].doInjure(this.damageAttack[i], 0L, false, false);
						}
					}
				}
				if ((int)this.skillID == 3)
				{
					this.xTo = this.charAttack[this.pIndex].cx;
					this.yTo = this.charAttack[this.pIndex].cy;
					this.cx += (this.xTo - this.cx) / 3;
					this.cy += (this.yTo - this.cy) / 3;
					if (GameCanvas.gameTick % 5 == 0)
					{
						Effect effect = new Effect(19, this.cx, this.cy, 2, 1, -1);
						EffecMn.addEff(effect);
					}
					if (Res.abs(this.cx - this.xTo) <= 20 && Res.abs(this.cy - this.yTo) <= 20)
					{
						this.cx = this.xTo;
						this.cy = this.yTo;
						this.charAttack[this.pIndex].doInjure(this.damageAttack[this.pIndex], 0L, false, false);
						this.pIndex++;
						if (this.pIndex == this.charAttack.Length)
						{
							this.skillID = -1;
							this.pIndex = 0;
						}
					}
				}
				return;
			}
			base.update();
		}

		// Token: 0x06000825 RID: 2085 RVA: 0x00074FEC File Offset: 0x000731EC
		public override void paint(mGraphics g)
		{
			if ((int)this.skillID != -1)
			{
				base.paintShadow(g);
				g.translate(0, GameCanvas.transY);
				this.checkFrameTick(Mabu.skills[(int)this.skillID]);
				if ((int)this.skillID == 0 || (int)this.skillID == 1)
				{
					Mabu.data1.paintFrame(g, this.frame, this.cx, this.cy + this.fy, (this.cdir != 1) ? 1 : 0, 2);
				}
				else
				{
					Mabu.data2.paintFrame(g, this.frame, this.cx, this.cy + this.fy, (this.cdir != 1) ? 1 : 0, 2);
				}
				g.translate(0, -GameCanvas.transY);
			}
			else
			{
				base.paint(g);
			}
		}

		// Token: 0x04000F90 RID: 3984
		public static EffectData data1;

		// Token: 0x04000F91 RID: 3985
		public static EffectData data2;

		// Token: 0x04000F92 RID: 3986
		private new int tick;

		// Token: 0x04000F93 RID: 3987
		private int lastDir;

		// Token: 0x04000F94 RID: 3988
		private bool addFoot;

		// Token: 0x04000F95 RID: 3989
		private Effect effEat;

		// Token: 0x04000F96 RID: 3990
		private new global::Char focus;

		// Token: 0x04000F97 RID: 3991
		public int xTo;

		// Token: 0x04000F98 RID: 3992
		public int yTo;

		// Token: 0x04000F99 RID: 3993
		public bool haftBody;

		// Token: 0x04000F9A RID: 3994
		public bool change;

		// Token: 0x04000F9B RID: 3995
		private global::Char[] charAttack;

		// Token: 0x04000F9C RID: 3996
		private long[] damageAttack;

		// Token: 0x04000F9D RID: 3997
		private int dx;

		// Token: 0x04000F9E RID: 3998
		public static int[] skill1 = new int[]
		{
			0, 0, 1, 1, 2, 2, 3, 3, 4, 4,
			5, 5, 5, 5, 5, 5, 5, 5, 5, 5,
			5, 5, 5, 5, 5, 5, 5, 5, 5, 5
		};

		// Token: 0x04000F9F RID: 3999
		public static int[] skill2 = new int[]
		{
			0, 0, 6, 6, 7, 7, 8, 8, 9, 9,
			9, 9, 9, 10, 10
		};

		// Token: 0x04000FA0 RID: 4000
		public static int[] skill3 = new int[]
		{
			0, 0, 1, 1, 2, 2, 3, 3, 4, 4,
			5, 5, 6, 6, 7, 7, 8, 8, 9, 9,
			10, 10, 11, 11, 12, 12
		};

		// Token: 0x04000FA1 RID: 4001
		public static int[] skill4 = new int[] { 13, 13, 14, 14, 15, 15, 16, 16 };

		// Token: 0x04000FA2 RID: 4002
		public static int[][] skills = new int[][]
		{
			Mabu.skill1,
			Mabu.skill2,
			Mabu.skill3,
			Mabu.skill4
		};

		// Token: 0x04000FA3 RID: 4003
		public sbyte skillID = -1;

		// Token: 0x04000FA4 RID: 4004
		private int frame;

		// Token: 0x04000FA5 RID: 4005
		private int pIndex;
	}
}
