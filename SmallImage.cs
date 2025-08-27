using System;
using Assets.src.e;

// Token: 0x02000088 RID: 136
public class SmallImage
{
	// Token: 0x06000464 RID: 1124 RVA: 0x00006240 File Offset: 0x00004440
	public SmallImage()
	{
		this.readImage();
	}

	// Token: 0x06000465 RID: 1125 RVA: 0x0002935C File Offset: 0x0002755C
	public static void loadBigRMS()
	{
		if (SmallImage.imgbig == null)
		{
			SmallImage.imgbig = new Image[]
			{
				GameCanvas.loadImageRMS("/img/Big0.png"),
				GameCanvas.loadImageRMS("/img/Big1.png"),
				GameCanvas.loadImageRMS("/img/Big2.png"),
				GameCanvas.loadImageRMS("/img/Big3.png"),
				GameCanvas.loadImageRMS("/img/Big4.png")
			};
		}
	}

	// Token: 0x06000466 RID: 1126 RVA: 0x0000624E File Offset: 0x0000444E
	public static void freeBig()
	{
		SmallImage.imgbig = null;
		mSystem.gcc();
	}

	// Token: 0x06000467 RID: 1127 RVA: 0x0000625B File Offset: 0x0000445B
	public static void loadBigImage()
	{
		SmallImage.imgEmpty = Image.createRGBImage(new int[1], 1, 1, true);
	}

	// Token: 0x06000468 RID: 1128 RVA: 0x00006270 File Offset: 0x00004470
	public static void init()
	{
		SmallImage.instance = null;
		SmallImage.instance = new SmallImage();
	}

	// Token: 0x06000469 RID: 1129 RVA: 0x00004229 File Offset: 0x00002429
	public void readData(byte[] data)
	{
	}

	// Token: 0x0600046A RID: 1130 RVA: 0x000293C0 File Offset: 0x000275C0
	public void readImage()
	{
		int num = 0;
		try
		{
			DataInputStream dataInputStream = new DataInputStream(Rms.loadRMS("NR_image"));
			short num2 = dataInputStream.readShort();
			SmallImage.smallImg = new int[(int)num2][];
			for (int i = 0; i < SmallImage.smallImg.Length; i++)
			{
				SmallImage.smallImg[i] = new int[5];
			}
			for (int j = 0; j < (int)num2; j++)
			{
				num++;
				SmallImage.smallImg[j][0] = dataInputStream.readUnsignedByte();
				SmallImage.smallImg[j][1] = (int)dataInputStream.readShort();
				SmallImage.smallImg[j][2] = (int)dataInputStream.readShort();
				SmallImage.smallImg[j][3] = (int)dataInputStream.readShort();
				SmallImage.smallImg[j][4] = (int)dataInputStream.readShort();
			}
		}
		catch (Exception ex)
		{
			Cout.LogError3(string.Concat(new object[]
			{
				"Loi readImage: ",
				ex.ToString(),
				"i= ",
				num
			}));
		}
	}

	// Token: 0x0600046B RID: 1131 RVA: 0x00004229 File Offset: 0x00002429
	public static void clearHastable()
	{
	}

	// Token: 0x0600046C RID: 1132 RVA: 0x000294D0 File Offset: 0x000276D0
	public static void createImage(int id)
	{
		Res.outz(string.Concat(new object[]
		{
			"is request =",
			id,
			" zoom=",
			mGraphics.zoomLevel
		}));
		if (mGraphics.zoomLevel == 1)
		{
			Image image = GameCanvas.loadImage("/SmallImage/Small" + id + ".png");
			if (image != null)
			{
				SmallImage.imgNew[id] = new Small(image, id);
			}
			else
			{
				SmallImage.imgNew[id] = new Small(SmallImage.imgEmpty, id);
				if (GameCanvas.currentScreen == GameCanvas._SelectCharScr)
				{
					Service.gI().requestIcon(id);
				}
				else
				{
					SmallImage.vt_images_watingDowload.addElement(SmallImage.imgNew[id]);
				}
			}
		}
		else
		{
			Image image2 = GameCanvas.loadImage("/SmallImage/Small" + id + ".png");
			if (image2 != null)
			{
				SmallImage.imgNew[id] = new Small(image2, id);
			}
			else
			{
				bool flag = false;
				sbyte[] array = Rms.loadRMS(mGraphics.zoomLevel + "Small" + id);
				if (array != null)
				{
					if (SmallImage.newSmallVersion != null && array.Length % 127 != (int)SmallImage.newSmallVersion[id])
					{
						flag = true;
					}
					if (!flag)
					{
						Image image3 = Image.createImage(array, 0, array.Length);
						if (image3 != null)
						{
							SmallImage.imgNew[id] = new Small(image3, id);
						}
						else
						{
							flag = true;
						}
					}
				}
				else
				{
					flag = true;
				}
				if (flag)
				{
					SmallImage.imgNew[id] = new Small(SmallImage.imgEmpty, id);
					if (GameCanvas.currentScreen == GameCanvas._SelectCharScr)
					{
						Service.gI().requestIcon(id);
					}
					else
					{
						SmallImage.vt_images_watingDowload.addElement(SmallImage.imgNew[id]);
					}
				}
			}
		}
	}

	// Token: 0x0600046D RID: 1133 RVA: 0x00029694 File Offset: 0x00027894
	public static void drawSmallImage(mGraphics g, int id, int x, int y, int transform, int anchor)
	{
		if (SmallImage.imgbig == null)
		{
			Small small = SmallImage.imgNew[id];
			if (small == null)
			{
				SmallImage.createImage(id);
			}
			else
			{
				g.drawRegion(small, 0, 0, mGraphics.getImageWidth(small.img), mGraphics.getImageHeight(small.img), transform, x, y, anchor);
			}
			return;
		}
		if (SmallImage.smallImg != null)
		{
			if (id >= SmallImage.smallImg.Length || SmallImage.smallImg[id][1] >= 256 || SmallImage.smallImg[id][3] >= 256 || SmallImage.smallImg[id][2] >= 256 || SmallImage.smallImg[id][4] >= 256)
			{
				Small small2 = SmallImage.imgNew[id];
				if (small2 == null)
				{
					SmallImage.createImage(id);
				}
				else
				{
					small2.paint(g, transform, x, y, anchor);
				}
			}
			else if (SmallImage.imgbig[SmallImage.smallImg[id][0]] != null)
			{
				g.drawRegion(SmallImage.imgbig[SmallImage.smallImg[id][0]], SmallImage.smallImg[id][1], SmallImage.smallImg[id][2], SmallImage.smallImg[id][3], SmallImage.smallImg[id][4], transform, x, y, anchor);
			}
		}
		else if (GameCanvas.currentScreen != GameScr.gI())
		{
			Small small3 = SmallImage.imgNew[id];
			if (small3 == null)
			{
				SmallImage.createImage(id);
			}
			else
			{
				small3.paint(g, transform, x, y, anchor);
			}
		}
	}

	// Token: 0x0600046E RID: 1134 RVA: 0x00029808 File Offset: 0x00027A08
	public static void drawSmallImage(mGraphics g, int id, int f, int x, int y, int w, int h, int transform, int anchor)
	{
		if (SmallImage.imgbig == null)
		{
			Small small = SmallImage.imgNew[id];
			if (small == null)
			{
				SmallImage.createImage(id);
			}
			else
			{
				g.drawRegion(small.img, 0, f * w, w, h, transform, x, y, anchor);
			}
			return;
		}
		if (SmallImage.smallImg != null)
		{
			if (id >= SmallImage.smallImg.Length || SmallImage.smallImg[id] == null || SmallImage.smallImg[id][1] >= 256 || SmallImage.smallImg[id][3] >= 256 || SmallImage.smallImg[id][2] >= 256 || SmallImage.smallImg[id][4] >= 256)
			{
				Small small2 = SmallImage.imgNew[id];
				if (small2 == null)
				{
					SmallImage.createImage(id);
				}
				else
				{
					small2.paint(g, transform, f, x, y, w, h, anchor);
				}
			}
			else if (SmallImage.smallImg[id][0] != 4 && SmallImage.imgbig[SmallImage.smallImg[id][0]] != null)
			{
				g.drawRegion(SmallImage.imgbig[SmallImage.smallImg[id][0]], 0, f * w, w, h, transform, x, y, anchor);
			}
			else
			{
				Small small3 = SmallImage.imgNew[id];
				if (small3 == null)
				{
					SmallImage.createImage(id);
				}
				else
				{
					small3.paint(g, transform, f, x, y, w, h, anchor);
				}
			}
		}
		else if (GameCanvas.currentScreen != GameScr.gI())
		{
			Small small4 = SmallImage.imgNew[id];
			if (small4 == null)
			{
				SmallImage.createImage(id);
			}
			else
			{
				small4.paint(g, transform, f, x, y, w, h, anchor);
			}
		}
	}

	// Token: 0x0600046F RID: 1135 RVA: 0x000299B0 File Offset: 0x00027BB0
	public static void update()
	{
		int num = 0;
		if (GameCanvas.gameTick % 1000 == 0)
		{
			for (int i = 0; i < SmallImage.imgNew.Length; i++)
			{
				if (SmallImage.imgNew[i] != null)
				{
					num++;
					SmallImage.imgNew[i].update();
					SmallImage.smallCount++;
				}
			}
			if (num > 200 && GameCanvas.lowGraphic)
			{
				SmallImage.imgNew = new Small[(int)SmallImage.maxSmall];
			}
		}
	}

	// Token: 0x040007D6 RID: 2006
	public static int[][] smallImg;

	// Token: 0x040007D7 RID: 2007
	public static SmallImage instance;

	// Token: 0x040007D8 RID: 2008
	public static Image[] imgbig;

	// Token: 0x040007D9 RID: 2009
	public static Small[] imgNew;

	// Token: 0x040007DA RID: 2010
	public static MyVector vKeys = new MyVector();

	// Token: 0x040007DB RID: 2011
	public static Image imgEmpty = null;

	// Token: 0x040007DC RID: 2012
	public static sbyte[] newSmallVersion;

	// Token: 0x040007DD RID: 2013
	public static MyVector vt_images_watingDowload = new MyVector();

	// Token: 0x040007DE RID: 2014
	public static int smallCount;

	// Token: 0x040007DF RID: 2015
	public static short maxSmall;
}
