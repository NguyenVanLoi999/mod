using System;

// Token: 0x020000D1 RID: 209
public class MotherCanvas
{
	// Token: 0x06000AD8 RID: 2776 RVA: 0x00008C12 File Offset: 0x00006E12
	public MotherCanvas()
	{
		this.checkZoomLevel(this.getWidth(), this.getHeight());
	}

	// Token: 0x06000AD9 RID: 2777 RVA: 0x000A632C File Offset: 0x000A452C
	public void checkZoomLevel(int w, int h)
	{
		if (Main.isWindowsPhone)
		{
			mGraphics.zoomLevel = 2;
			if (w * h >= 2073600)
			{
				mGraphics.zoomLevel = 4;
			}
			else if (w * h > 384000)
			{
				mGraphics.zoomLevel = 3;
			}
		}
		else if (!Main.isPC)
		{
			if (Main.isIpod)
			{
				mGraphics.zoomLevel = 2;
			}
			else if (w * h >= 2073600)
			{
				mGraphics.zoomLevel = 4;
			}
			else if (w * h >= 691200)
			{
				mGraphics.zoomLevel = 3;
			}
			else if (w * h > 153600)
			{
				mGraphics.zoomLevel = 2;
			}
		}
		else
		{
			mGraphics.zoomLevel = 2;
			if (w * h < 480000)
			{
				mGraphics.zoomLevel = 1;
			}
		}
	}

	// Token: 0x06000ADA RID: 2778 RVA: 0x0000885F File Offset: 0x00006A5F
	public int getWidth()
	{
		return (int)ScaleGUI.WIDTH;
	}

	// Token: 0x06000ADB RID: 2779 RVA: 0x00008867 File Offset: 0x00006A67
	public int getHeight()
	{
		return (int)ScaleGUI.HEIGHT;
	}

	// Token: 0x06000ADC RID: 2780 RVA: 0x00008C3B File Offset: 0x00006E3B
	public void setChildCanvas(GameCanvas tCanvas)
	{
		this.tCanvas = tCanvas;
	}

	// Token: 0x06000ADD RID: 2781 RVA: 0x00008C44 File Offset: 0x00006E44
	protected void paint(mGraphics g)
	{
		this.tCanvas.paint(g);
	}

	// Token: 0x06000ADE RID: 2782 RVA: 0x00008C52 File Offset: 0x00006E52
	protected void keyPressed(int keyCode)
	{
		this.tCanvas.keyPressedz(keyCode);
	}

	// Token: 0x06000ADF RID: 2783 RVA: 0x00008C60 File Offset: 0x00006E60
	protected void keyReleased(int keyCode)
	{
		this.tCanvas.keyReleasedz(keyCode);
	}

	// Token: 0x06000AE0 RID: 2784 RVA: 0x00008C6E File Offset: 0x00006E6E
	protected void pointerDragged(int x, int y)
	{
		x /= mGraphics.zoomLevel;
		y /= mGraphics.zoomLevel;
		this.tCanvas.pointerDragged(x, y);
	}

	// Token: 0x06000AE1 RID: 2785 RVA: 0x00008C8F File Offset: 0x00006E8F
	protected void pointerPressed(int x, int y)
	{
		x /= mGraphics.zoomLevel;
		y /= mGraphics.zoomLevel;
		this.tCanvas.pointerPressed(x, y);
	}

	// Token: 0x06000AE2 RID: 2786 RVA: 0x00008CB0 File Offset: 0x00006EB0
	protected void pointerReleased(int x, int y)
	{
		x /= mGraphics.zoomLevel;
		y /= mGraphics.zoomLevel;
		this.tCanvas.pointerReleased(x, y);
	}

	// Token: 0x06000AE3 RID: 2787 RVA: 0x000A63FC File Offset: 0x000A45FC
	public int getWidthz()
	{
		int width = this.getWidth();
		return width / mGraphics.zoomLevel + width % mGraphics.zoomLevel;
	}

	// Token: 0x06000AE4 RID: 2788 RVA: 0x000A6420 File Offset: 0x000A4620
	public int getHeightz()
	{
		int height = this.getHeight();
		return height / mGraphics.zoomLevel + height % mGraphics.zoomLevel;
	}

	// Token: 0x04001497 RID: 5271
	public static MotherCanvas instance;

	// Token: 0x04001498 RID: 5272
	public GameCanvas tCanvas;

	// Token: 0x04001499 RID: 5273
	public int zoomLevel = 1;

	// Token: 0x0400149A RID: 5274
	public Image imgCache;

	// Token: 0x0400149B RID: 5275
	private int[] imgRGBCache;

	// Token: 0x0400149C RID: 5276
	private int newWidth;

	// Token: 0x0400149D RID: 5277
	private int newHeight;

	// Token: 0x0400149E RID: 5278
	private int[] output;

	// Token: 0x0400149F RID: 5279
	private int OUTPUTSIZE = 20;
}
