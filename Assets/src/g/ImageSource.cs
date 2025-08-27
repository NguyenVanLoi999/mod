using System;

namespace Assets.src.g
{
	// Token: 0x020000AD RID: 173
	internal class ImageSource
	{
		// Token: 0x060007D0 RID: 2000 RVA: 0x0000770E File Offset: 0x0000590E
		public ImageSource(string ID, sbyte version)
		{
			this.id = ID;
			this.version = version;
		}

		// Token: 0x060007D1 RID: 2001 RVA: 0x00071150 File Offset: 0x0006F350
		public static void checkRMS()
		{
			MyVector myVector = new MyVector();
			sbyte[] array = Rms.loadRMS("ImageSource");
			if (array == null)
			{
				Service.gI().imageSource(myVector);
				return;
			}
			ImageSource.vRms = new MyVector();
			DataInputStream dataInputStream = new DataInputStream(array);
			if (dataInputStream == null)
			{
				return;
			}
			try
			{
				short num = dataInputStream.readShort();
				string[] array2 = new string[(int)num];
				sbyte[] array3 = new sbyte[(int)num];
				for (int i = 0; i < (int)num; i++)
				{
					array2[i] = dataInputStream.readUTF();
					array3[i] = dataInputStream.readByte();
					ImageSource.vRms.addElement(new ImageSource(array2[i], array3[i]));
				}
				dataInputStream.close();
			}
			catch (Exception ex)
			{
				ex.StackTrace.ToString();
			}
			Res.outz(string.Concat(new object[]
			{
				"vS size= ",
				ImageSource.vSource.size(),
				" vRMS size= ",
				ImageSource.vRms.size()
			}));
			bool flag = false;
			if (flag)
			{
				for (int j = 0; j < ImageSource.vSource.size(); j++)
				{
					ImageSource imageSource = (ImageSource)ImageSource.vSource.elementAt(j);
					if (!ImageSource.isExistID(imageSource.id))
					{
						myVector.addElement(imageSource);
					}
				}
				for (int k = 0; k < ImageSource.vRms.size(); k++)
				{
					ImageSource imageSource2 = (ImageSource)ImageSource.vRms.elementAt(k);
					if ((int)ImageSource.getVersionRMSByID(imageSource2.id) != (int)ImageSource.getCurrVersionByID(imageSource2.id))
					{
						myVector.addElement(imageSource2);
					}
				}
			}
			Service.gI().imageSource(myVector);
		}

		// Token: 0x060007D2 RID: 2002 RVA: 0x00071320 File Offset: 0x0006F520
		public static sbyte getVersionRMSByID(string id)
		{
			for (int i = 0; i < ImageSource.vRms.size(); i++)
			{
				if (id.Equals(((ImageSource)ImageSource.vRms.elementAt(i)).id))
				{
					return ((ImageSource)ImageSource.vRms.elementAt(i)).version;
				}
			}
			return -1;
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x00071380 File Offset: 0x0006F580
		public static sbyte getCurrVersionByID(string id)
		{
			for (int i = 0; i < ImageSource.vSource.size(); i++)
			{
				if (id.Equals(((ImageSource)ImageSource.vSource.elementAt(i)).id))
				{
					return ((ImageSource)ImageSource.vSource.elementAt(i)).version;
				}
			}
			return -1;
		}

		// Token: 0x060007D4 RID: 2004 RVA: 0x000713E0 File Offset: 0x0006F5E0
		public static bool isExistID(string id)
		{
			for (int i = 0; i < ImageSource.vRms.size(); i++)
			{
				if (id.Equals(((ImageSource)ImageSource.vRms.elementAt(i)).id))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060007D5 RID: 2005 RVA: 0x0007142C File Offset: 0x0006F62C
		public static void saveRMS()
		{
			DataOutputStream dataOutputStream = new DataOutputStream();
			try
			{
				dataOutputStream.writeShort((short)ImageSource.vSource.size());
				for (int i = 0; i < ImageSource.vSource.size(); i++)
				{
					dataOutputStream.writeUTF(((ImageSource)ImageSource.vSource.elementAt(i)).id);
					dataOutputStream.writeByte(((ImageSource)ImageSource.vSource.elementAt(i)).version);
				}
				Rms.saveRMS("ImageSource", dataOutputStream.toByteArray());
				dataOutputStream.close();
			}
			catch (Exception ex)
			{
				ex.StackTrace.ToString();
			}
		}

		// Token: 0x04000EF8 RID: 3832
		public sbyte version;

		// Token: 0x04000EF9 RID: 3833
		public string id;

		// Token: 0x04000EFA RID: 3834
		public static MyVector vSource = new MyVector();

		// Token: 0x04000EFB RID: 3835
		public static MyVector vRms = new MyVector();
	}
}
