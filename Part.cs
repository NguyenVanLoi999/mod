using System;

// Token: 0x02000076 RID: 118
public class Part
{
	// Token: 0x0600040F RID: 1039 RVA: 0x000266FC File Offset: 0x000248FC
	public Part(int type)
	{
		this.type = type;
		if (type == 0)
		{
			this.pi = new PartImage[3];
		}
		if (type == 1)
		{
			this.pi = new PartImage[17];
		}
		if (type == 2)
		{
			this.pi = new PartImage[14];
		}
		if (type == 3)
		{
			this.pi = new PartImage[2];
		}
	}

	// Token: 0x040006F2 RID: 1778
	public int type;

	// Token: 0x040006F3 RID: 1779
	public PartImage[] pi;
}
