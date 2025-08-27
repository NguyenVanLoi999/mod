using System;

// Token: 0x02000024 RID: 36
public class Message
{
	// Token: 0x0600014D RID: 333 RVA: 0x00004920 File Offset: 0x00002B20
	public Message(int command)
	{
		this.command = (sbyte)command;
		this.dos = new myWriter();
	}

	// Token: 0x0600014E RID: 334 RVA: 0x0000493B File Offset: 0x00002B3B
	public Message()
	{
		this.dos = new myWriter();
	}

	// Token: 0x0600014F RID: 335 RVA: 0x0000494E File Offset: 0x00002B4E
	public Message(sbyte command)
	{
		this.command = command;
		this.dos = new myWriter();
	}

	// Token: 0x06000150 RID: 336 RVA: 0x00004968 File Offset: 0x00002B68
	public Message(sbyte command, sbyte[] data)
	{
		this.command = command;
		this.dis = new myReader(data);
	}

	// Token: 0x06000151 RID: 337 RVA: 0x00004983 File Offset: 0x00002B83
	public sbyte[] getData()
	{
		return this.dos.getData();
	}

	// Token: 0x06000152 RID: 338 RVA: 0x00004990 File Offset: 0x00002B90
	public myReader reader()
	{
		return this.dis;
	}

	// Token: 0x06000153 RID: 339 RVA: 0x00004998 File Offset: 0x00002B98
	public myWriter writer()
	{
		return this.dos;
	}

	// Token: 0x06000154 RID: 340 RVA: 0x000049A0 File Offset: 0x00002BA0
	public int readInt3Byte()
	{
		return this.dis.readInt();
	}

	// Token: 0x06000155 RID: 341 RVA: 0x00004229 File Offset: 0x00002429
	public void cleanup()
	{
	}

	// Token: 0x04000125 RID: 293
	public sbyte command;

	// Token: 0x04000126 RID: 294
	private myReader dis;

	// Token: 0x04000127 RID: 295
	private myWriter dos;
}
