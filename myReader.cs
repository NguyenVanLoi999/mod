using System;
using System.Text;
using UnityEngine;

// Token: 0x0200002E RID: 46
public class myReader
{
	// Token: 0x060001E8 RID: 488 RVA: 0x00003C34 File Offset: 0x00001E34
	public myReader()
	{
	}

	// Token: 0x060001E9 RID: 489 RVA: 0x00004E50 File Offset: 0x00003050
	public myReader(sbyte[] data)
	{
		this.buffer = data;
	}

	// Token: 0x060001EA RID: 490 RVA: 0x00012EC0 File Offset: 0x000110C0
	public myReader(string filename)
	{
		TextAsset textAsset = (TextAsset)Resources.Load(filename, typeof(TextAsset));
		this.buffer = mSystem.convertToSbyte(textAsset.bytes);
	}

	// Token: 0x060001EB RID: 491 RVA: 0x00012EFC File Offset: 0x000110FC
	public sbyte readSByte()
	{
		if (this.posRead < this.buffer.Length)
		{
			return this.buffer[this.posRead++];
		}
		this.posRead = this.buffer.Length;
		throw new Exception(" loi doc sbyte eof ");
	}

	// Token: 0x060001EC RID: 492 RVA: 0x00004E5F File Offset: 0x0000305F
	public sbyte readByte()
	{
		return this.readSByte();
	}

	// Token: 0x060001ED RID: 493 RVA: 0x00004E67 File Offset: 0x00003067
	public void mark(int readlimit)
	{
		this.posMark = this.posRead;
	}

	// Token: 0x060001EE RID: 494 RVA: 0x00004E75 File Offset: 0x00003075
	public void reset()
	{
		this.posRead = this.posMark;
	}

	// Token: 0x060001EF RID: 495 RVA: 0x00004E83 File Offset: 0x00003083
	public byte readUnsignedByte()
	{
		return myReader.convertSbyteToByte(this.readSByte());
	}

	// Token: 0x060001F0 RID: 496 RVA: 0x00012F50 File Offset: 0x00011150
	public short readShort()
	{
		short num = 0;
		for (int i = 0; i < 2; i++)
		{
			num = (short)(num << 8);
			num |= (short)(255 & (int)this.buffer[this.posRead++]);
		}
		return num;
	}

	// Token: 0x060001F1 RID: 497 RVA: 0x00012F9C File Offset: 0x0001119C
	public ushort readUnsignedShort()
	{
		ushort num = 0;
		for (int i = 0; i < 2; i++)
		{
			num = (ushort)(num << 8);
			num |= (ushort)(255 & (int)this.buffer[this.posRead++]);
		}
		return num;
	}

	// Token: 0x060001F2 RID: 498 RVA: 0x00012FE8 File Offset: 0x000111E8
	public int readInt()
	{
		int num = 0;
		for (int i = 0; i < 4; i++)
		{
			num <<= 8;
			num |= 255 & (int)this.buffer[this.posRead++];
		}
		return num;
	}

	// Token: 0x060001F3 RID: 499 RVA: 0x00013030 File Offset: 0x00011230
	public long readLong()
	{
		long num = 0L;
		for (int i = 0; i < 8; i++)
		{
			num <<= 8;
			num |= (long)(255 & (int)this.buffer[this.posRead++]);
		}
		return num;
	}

	// Token: 0x060001F4 RID: 500 RVA: 0x00004E90 File Offset: 0x00003090
	public bool readBool()
	{
		return (int)this.readSByte() > 0;
	}

	// Token: 0x060001F5 RID: 501 RVA: 0x00004E90 File Offset: 0x00003090
	public bool readBoolean()
	{
		return (int)this.readSByte() > 0;
	}

	// Token: 0x060001F6 RID: 502 RVA: 0x0001307C File Offset: 0x0001127C
	public string readString()
	{
		short num = this.readShort();
		byte[] array = new byte[(int)num];
		for (int i = 0; i < (int)num; i++)
		{
			array[i] = myReader.convertSbyteToByte(this.readSByte());
		}
		UTF8Encoding utf8Encoding = new UTF8Encoding();
		return utf8Encoding.GetString(array);
	}

	// Token: 0x060001F7 RID: 503 RVA: 0x0001307C File Offset: 0x0001127C
	public string readStringUTF()
	{
		short num = this.readShort();
		byte[] array = new byte[(int)num];
		for (int i = 0; i < (int)num; i++)
		{
			array[i] = myReader.convertSbyteToByte(this.readSByte());
		}
		UTF8Encoding utf8Encoding = new UTF8Encoding();
		return utf8Encoding.GetString(array);
	}

	// Token: 0x060001F8 RID: 504 RVA: 0x00004EA6 File Offset: 0x000030A6
	public string readUTF()
	{
		return this.readStringUTF();
	}

	// Token: 0x060001F9 RID: 505 RVA: 0x00004EAE File Offset: 0x000030AE
	public int read()
	{
		if (this.posRead < this.buffer.Length)
		{
			return (int)this.readSByte();
		}
		return -1;
	}

	// Token: 0x060001FA RID: 506 RVA: 0x000130C4 File Offset: 0x000112C4
	public int read(ref sbyte[] data)
	{
		if (data == null)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < data.Length; i++)
		{
			data[i] = this.readSByte();
			if (this.posRead > this.buffer.Length)
			{
				return -1;
			}
			num++;
		}
		return num;
	}

	// Token: 0x060001FB RID: 507 RVA: 0x00013118 File Offset: 0x00011318
	public void readFully(ref sbyte[] data)
	{
		if (data == null || data.Length + this.posRead > this.buffer.Length)
		{
			return;
		}
		for (int i = 0; i < data.Length; i++)
		{
			data[i] = this.readSByte();
		}
	}

	// Token: 0x060001FC RID: 508 RVA: 0x00004ECC File Offset: 0x000030CC
	public int available()
	{
		return this.buffer.Length - this.posRead;
	}

	// Token: 0x060001FD RID: 509 RVA: 0x00003E95 File Offset: 0x00002095
	public static byte convertSbyteToByte(sbyte var)
	{
		if ((int)var > 0)
		{
			return (byte)var;
		}
		return (byte)((int)var + 256);
	}

	// Token: 0x060001FE RID: 510 RVA: 0x00009180 File Offset: 0x00007380
	public static byte[] convertSbyteToByte(sbyte[] var)
	{
		byte[] array = new byte[var.Length];
		for (int i = 0; i < var.Length; i++)
		{
			if ((int)var[i] > 0)
			{
				array[i] = (byte)var[i];
			}
			else
			{
				array[i] = (byte)((int)var[i] + 256);
			}
		}
		return array;
	}

	// Token: 0x060001FF RID: 511 RVA: 0x00004EDD File Offset: 0x000030DD
	public void Close()
	{
		this.buffer = null;
	}

	// Token: 0x06000200 RID: 512 RVA: 0x00004EDD File Offset: 0x000030DD
	public void close()
	{
		this.buffer = null;
	}

	// Token: 0x06000201 RID: 513 RVA: 0x00013164 File Offset: 0x00011364
	public void read(ref sbyte[] data, int arg1, int arg2)
	{
		if (data == null)
		{
			return;
		}
		for (int i = 0; i < arg2; i++)
		{
			data[i + arg1] = this.readSByte();
			if (this.posRead > this.buffer.Length)
			{
				return;
			}
		}
	}

	// Token: 0x040001E1 RID: 481
	public sbyte[] buffer;

	// Token: 0x040001E2 RID: 482
	private int posRead;

	// Token: 0x040001E3 RID: 483
	private int posMark;

	// Token: 0x040001E4 RID: 484
	private static string fileName;

	// Token: 0x040001E5 RID: 485
	private static int status;
}
