using System;

// Token: 0x02000092 RID: 146
public class TaskOrder
{
	// Token: 0x060004B9 RID: 1209 RVA: 0x00006746 File Offset: 0x00004946
	public TaskOrder(sbyte taskId, short count, short maxCount, string name, string description, sbyte killId, sbyte mapId)
	{
		this.count = (int)count;
		this.maxCount = maxCount;
		this.taskId = (int)taskId;
		this.name = name;
		this.description = description;
		this.killId = (int)killId;
		this.mapId = (int)mapId;
	}

	// Token: 0x04000820 RID: 2080
	public const sbyte TASK_DAY = 0;

	// Token: 0x04000821 RID: 2081
	public const sbyte TASK_BOSS = 1;

	// Token: 0x04000822 RID: 2082
	public int taskId;

	// Token: 0x04000823 RID: 2083
	public int count;

	// Token: 0x04000824 RID: 2084
	public short maxCount;

	// Token: 0x04000825 RID: 2085
	public string name;

	// Token: 0x04000826 RID: 2086
	public string description;

	// Token: 0x04000827 RID: 2087
	public int killId;

	// Token: 0x04000828 RID: 2088
	public int mapId;
}
