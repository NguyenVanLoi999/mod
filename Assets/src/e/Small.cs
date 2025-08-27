using System;

namespace Assets.src.e
{
	// Token: 0x02000087 RID: 135
	public class Small
	{
		// Token: 0x0600045F RID: 1119 RVA: 0x0000621C File Offset: 0x0000441C
		public Small(Image img, int id)
		{
			this.img = img;
			this.id = id;
			this.timePaint = 0;
			this.timeUpdate = 0;
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x0002921C File Offset: 0x0002741C
		public void paint(mGraphics g, int transform, int x, int y, int anchor)
		{
			g.drawRegion(this.img, 0, 0, mGraphics.getImageWidth(this.img), mGraphics.getImageHeight(this.img), transform, x, y, anchor);
			if (GameCanvas.gameTick % 1000 == 0)
			{
				this.timePaint++;
				this.timeUpdate = this.timePaint;
			}
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x00029280 File Offset: 0x00027480
		public void paint(mGraphics g, int transform, int f, int x, int y, int w, int h, int anchor)
		{
			this.paint(g, transform, f, x, y, w, h, anchor, false);
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x000292A4 File Offset: 0x000274A4
		public void paint(mGraphics g, int transform, int f, int x, int y, int w, int h, int anchor, bool isClip)
		{
			if (mGraphics.getImageWidth(this.img) == 1)
			{
				return;
			}
			g.drawRegion(this.img, 0, f * w, w, h, transform, x, y, anchor, isClip);
			if (GameCanvas.gameTick % 1000 == 0)
			{
				this.timePaint++;
				this.timeUpdate = this.timePaint;
			}
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x0002930C File Offset: 0x0002750C
		public void update()
		{
			this.timeUpdate++;
			if (this.timeUpdate - this.timePaint > 1 && !global::Char.myCharz().isCharBodyImageID(this.id))
			{
				SmallImage.imgNew[this.id] = null;
			}
		}

		// Token: 0x040007D2 RID: 2002
		public Image img;

		// Token: 0x040007D3 RID: 2003
		public int id;

		// Token: 0x040007D4 RID: 2004
		public int timePaint;

		// Token: 0x040007D5 RID: 2005
		public int timeUpdate;
	}
}
