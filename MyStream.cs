using System;

// Token: 0x02000010 RID: 16
public class MyStream
{
	// Token: 0x0600006F RID: 111 RVA: 0x00009E60 File Offset: 0x00008060
	public static DataInputStream readFile(string path)
	{
		path = Main.res + path;
		DataInputStream dataInputStream;
		try
		{
			dataInputStream = DataInputStream.getResourceAsStream(path);
		}
		catch (Exception ex)
		{
			dataInputStream = null;
		}
		return dataInputStream;
	}
}
