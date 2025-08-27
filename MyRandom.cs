using System;

// Token: 0x0200000F RID: 15
public class MyRandom
{
	// Token: 0x0600006A RID: 106 RVA: 0x00004050 File Offset: 0x00002250
	public MyRandom()
	{
		this.r = new Random();
	}

	// Token: 0x0600006B RID: 107 RVA: 0x00004063 File Offset: 0x00002263
	public int nextInt()
	{
		return this.r.Next();
	}

	// Token: 0x0600006C RID: 108 RVA: 0x00004070 File Offset: 0x00002270
	public int nextInt(int a)
	{
		return this.r.Next(a);
	}

	// Token: 0x0600006D RID: 109 RVA: 0x0000407E File Offset: 0x0000227E
	public int nextInt(int a, int b)
	{
		return this.r.Next(a, b);
	}

	// Token: 0x04000026 RID: 38
	public Random r;
}
