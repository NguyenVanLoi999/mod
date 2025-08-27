using System;

// Token: 0x02000046 RID: 70
public class MainImage
{
	// Token: 0x060002AC RID: 684 RVA: 0x000053B0 File Offset: 0x000035B0
	public MainImage()
	{
	}

	// Token: 0x060002AD RID: 685 RVA: 0x000053D2 File Offset: 0x000035D2
	public MainImage(Image im, sbyte nFrame)
	{
		this.img = im;
		this.count = 0L;
		this.nFrame = nFrame;
	}

	// Token: 0x04000349 RID: 841
	public Image img;

	// Token: 0x0400034A RID: 842
	public long count = -1L;

	// Token: 0x0400034B RID: 843
	public int timeImageNull;

	// Token: 0x0400034C RID: 844
	public int idImage;

	// Token: 0x0400034D RID: 845
	public long timerequest;

	// Token: 0x0400034E RID: 846
	public sbyte nFrame = 1;

	// Token: 0x0400034F RID: 847
	public long timeUse = mSystem.currentTimeMillis();
}
