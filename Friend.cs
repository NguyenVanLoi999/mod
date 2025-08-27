using System;

// Token: 0x0200005C RID: 92
public class Friend
{
	// Token: 0x06000342 RID: 834 RVA: 0x00005727 File Offset: 0x00003927
	public Friend(string friendName, sbyte type)
	{
		this.friendName = friendName;
		this.type = type;
	}

	// Token: 0x06000343 RID: 835 RVA: 0x0000573D File Offset: 0x0000393D
	public Friend(string friendName)
	{
		this.friendName = friendName;
		this.type = 2;
	}

	// Token: 0x04000567 RID: 1383
	public string friendName;

	// Token: 0x04000568 RID: 1384
	public sbyte type;
}
