using System;

// Token: 0x0200000A RID: 10
public class InputStream : myReader
{
	// Token: 0x06000053 RID: 83 RVA: 0x00003F2A File Offset: 0x0000212A
	public InputStream()
	{
	}

	// Token: 0x06000054 RID: 84 RVA: 0x00003F32 File Offset: 0x00002132
	public InputStream(sbyte[] data)
	{
		this.buffer = data;
	}

	// Token: 0x06000055 RID: 85 RVA: 0x00003F41 File Offset: 0x00002141
	public InputStream(string filename)
		: base(filename)
	{
	}
}
