using System;
using System.Collections;

// Token: 0x02000011 RID: 17
public class MyVector
{
	// Token: 0x06000070 RID: 112 RVA: 0x0000408D File Offset: 0x0000228D
	public MyVector()
	{
		this.a = new ArrayList();
	}

	// Token: 0x06000071 RID: 113 RVA: 0x0000408D File Offset: 0x0000228D
	public MyVector(string s)
	{
		this.a = new ArrayList();
	}

	// Token: 0x06000072 RID: 114 RVA: 0x000040A0 File Offset: 0x000022A0
	public MyVector(ArrayList a)
	{
		this.a = a;
	}

	// Token: 0x06000073 RID: 115 RVA: 0x000040AF File Offset: 0x000022AF
	public void addElement(object o)
	{
		this.a.Add(o);
	}

	// Token: 0x06000074 RID: 116 RVA: 0x000040BE File Offset: 0x000022BE
	public bool contains(object o)
	{
		return this.a.Contains(o);
	}

	// Token: 0x06000075 RID: 117 RVA: 0x000040D4 File Offset: 0x000022D4
	public int size()
	{
		if (this.a == null)
		{
			return 0;
		}
		return this.a.Count;
	}

	// Token: 0x06000076 RID: 118 RVA: 0x000040EE File Offset: 0x000022EE
	public object elementAt(int index)
	{
		if (index > -1 && index < this.a.Count)
		{
			return this.a[index];
		}
		return null;
	}

	// Token: 0x06000077 RID: 119 RVA: 0x00004116 File Offset: 0x00002316
	public void set(int index, object obj)
	{
		if (index > -1 && index < this.a.Count)
		{
			this.a[index] = obj;
		}
	}

	// Token: 0x06000078 RID: 120 RVA: 0x0000413D File Offset: 0x0000233D
	public void setElementAt(object obj, int index)
	{
		if (index > -1 && index < this.a.Count)
		{
			this.a[index] = obj;
		}
	}

	// Token: 0x06000079 RID: 121 RVA: 0x00004164 File Offset: 0x00002364
	public int indexOf(object o)
	{
		return this.a.IndexOf(o);
	}

	// Token: 0x0600007A RID: 122 RVA: 0x00004172 File Offset: 0x00002372
	public void removeElementAt(int index)
	{
		if (index > -1 && index < this.a.Count)
		{
			this.a.RemoveAt(index);
		}
	}

	// Token: 0x0600007B RID: 123 RVA: 0x00004198 File Offset: 0x00002398
	public void removeElement(object o)
	{
		this.a.Remove(o);
	}

	// Token: 0x0600007C RID: 124 RVA: 0x000041A6 File Offset: 0x000023A6
	public void removeAllElements()
	{
		this.a.Clear();
	}

	// Token: 0x0600007D RID: 125 RVA: 0x000041B3 File Offset: 0x000023B3
	public void insertElementAt(object o, int i)
	{
		this.a.Insert(i, o);
	}

	// Token: 0x0600007E RID: 126 RVA: 0x000041C2 File Offset: 0x000023C2
	public object firstElement()
	{
		return this.a[0];
	}

	// Token: 0x0600007F RID: 127 RVA: 0x000041D0 File Offset: 0x000023D0
	public object lastElement()
	{
		return this.a[this.a.Count - 1];
	}

	// Token: 0x04000027 RID: 39
	private ArrayList a;
}
