using System;

// Token: 0x02000091 RID: 145
public class Task
{
	// Token: 0x060004B8 RID: 1208 RVA: 0x0002E9E0 File Offset: 0x0002CBE0
	public Task(short taskId, sbyte index, string name, string detail, string[] subNames, short[] counts, short count, string[] contentInfo)
	{
		this.taskId = taskId;
		this.index = (int)index;
		this.names = mFont.tahoma_7b_green2.splitFontArray(name, Panel.WIDTH_PANEL - 20);
		this.details = mFont.tahoma_7.splitFontArray(detail, Panel.WIDTH_PANEL - 20);
		this.subNames = subNames;
		this.counts = counts;
		this.count = count;
		this.contentInfo = contentInfo;
	}

	// Token: 0x04000817 RID: 2071
	public int index;

	// Token: 0x04000818 RID: 2072
	public int max;

	// Token: 0x04000819 RID: 2073
	public short[] counts;

	// Token: 0x0400081A RID: 2074
	public short taskId;

	// Token: 0x0400081B RID: 2075
	public string[] names;

	// Token: 0x0400081C RID: 2076
	public string[] details;

	// Token: 0x0400081D RID: 2077
	public string[] subNames;

	// Token: 0x0400081E RID: 2078
	public string[] contentInfo;

	// Token: 0x0400081F RID: 2079
	public short count;
}
