using System;

// Token: 0x02000061 RID: 97
public class InfoPhuBan
{
	// Token: 0x0600037F RID: 895 RVA: 0x0002257C File Offset: 0x0002077C
	public InfoPhuBan(int type_PB, short idmapPaint, string nameTeam1, string nameTeam2, int maxPoint, short timeSecond)
	{
		this.type_PB = type_PB;
		this.idmapPaint = idmapPaint;
		this.nameTeam1 = nameTeam1;
		this.nameTeam2 = nameTeam2;
		this.timeSecond = timeSecond;
		this.timeStart = GameCanvas.timeNow;
		this.maxPoint = maxPoint;
		if (this.maxPoint <= 0)
		{
			this.maxPoint = 1;
		}
		this.pointTeam1 = 0;
		this.pointTeam2 = 0;
		this.owner = 0;
		this.color_1 = 4;
		this.color_2 = 6;
	}

	// Token: 0x06000380 RID: 896 RVA: 0x0000583D File Offset: 0x00003A3D
	public void updateTime(int type_PB, short timeSecond)
	{
		this.type_PB = type_PB;
		this.timeSecond = timeSecond;
		this.timeStart = GameCanvas.timeNow;
	}

	// Token: 0x06000381 RID: 897 RVA: 0x00005858 File Offset: 0x00003A58
	public void updatePoint(int type_PB, int pointTeam1, int pointTeam2)
	{
		this.type_PB = type_PB;
		this.pointTeam1 = pointTeam1;
		this.pointTeam2 = pointTeam2;
	}

	// Token: 0x06000382 RID: 898 RVA: 0x0000586F File Offset: 0x00003A6F
	public void updateLife(int type_PB, int lifeTeam1, int lifeTeam2)
	{
		this.type_PB = type_PB;
		this.lifeTeam1 = lifeTeam1;
		this.lifeTeam2 = lifeTeam2;
	}

	// Token: 0x04000597 RID: 1431
	public int type_PB;

	// Token: 0x04000598 RID: 1432
	public int maxPoint;

	// Token: 0x04000599 RID: 1433
	public int pointTeam1;

	// Token: 0x0400059A RID: 1434
	public int pointTeam2;

	// Token: 0x0400059B RID: 1435
	public int color_1;

	// Token: 0x0400059C RID: 1436
	public int color_2;

	// Token: 0x0400059D RID: 1437
	public int maxLife = 1;

	// Token: 0x0400059E RID: 1438
	public int lifeTeam1;

	// Token: 0x0400059F RID: 1439
	public int lifeTeam2;

	// Token: 0x040005A0 RID: 1440
	public string nameTeam1;

	// Token: 0x040005A1 RID: 1441
	public string nameTeam2;

	// Token: 0x040005A2 RID: 1442
	public short idmapPaint;

	// Token: 0x040005A3 RID: 1443
	public short timeSecond;

	// Token: 0x040005A4 RID: 1444
	public short timepaintSecond;

	// Token: 0x040005A5 RID: 1445
	public short maxtimeSecond = 1;

	// Token: 0x040005A6 RID: 1446
	public byte owner;

	// Token: 0x040005A7 RID: 1447
	public long timeStart;

	// Token: 0x040005A8 RID: 1448
	public MyVector vecInfo = new MyVector("vecInfo chientruong");
}
